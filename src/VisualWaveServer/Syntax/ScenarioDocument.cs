using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace VisualWaveServer.Syntax
{
    public enum TokenKind
    {
        /// <summary>줄 맨 앞의 명령 (BG_1, Line_00_00, Line:, BCH ...).</summary>
        Head,
        /// <summary>?로 시작하는 옵션.</summary>
        Option,
        /// <summary>!LA_KO 같은 언어 표시.</summary>
        LanguageTag,
        /// <summary>언어 표시 뒤의 "대사".</summary>
        Text,
        /// <summary>!GV_변수_Set_"값".</summary>
        GlobalVariable,
        /// <summary>Line: 블록 안에서 캐릭터/표정 번호를 적는 줄.</summary>
        Number,
        /// <summary>LineBG 뒤의 입력값.</summary>
        CustomInput,
        Unknown
    }

    public sealed class Token
    {
        public Token(TokenKind kind, int line, int start, string value, bool bisQuoteClosed)
        {
            Kind = kind;
            Line = line;
            Start = start;
            Value = value;
            BIsQuoteClosed = bisQuoteClosed;
        }

        public TokenKind Kind { get; set; }
        public int Line { get; }
        public int Start { get; }
        public string Value { get; }
        public int Length => Value.Length;
        public int End => Start + Value.Length;
        public bool BIsQuoteClosed { get; }

        public bool Contains(int line, int character) => line == Line && character >= Start && character <= End;
    }

    /// <summary>대사 한 언어분: !LA_KO와 그 뒤의 "텍스트".</summary>
    public sealed class SpeakText
    {
        public SpeakText(Token languageTag, Token? text)
        {
            LanguageTag = languageTag;
            Text = text;
        }

        public Token LanguageTag { get; }
        public Token? Text { get; }
        public string Language => LanguageTag.Value.Length > 1 ? LanguageTag.Value.Substring(1) : string.Empty;

        /// <summary>따옴표를 뗀 대사.</summary>
        public string Content => Text == null ? string.Empty : Text.Value.Trim('"');
    }

    public readonly struct SceneKey : IEquatable<SceneKey>
    {
        public SceneKey(string route, ulong id)
        {
            Route = route;
            Id = id;
        }

        public string Route { get; }
        public ulong Id { get; }

        public bool Equals(SceneKey other) => Route == other.Route && Id == other.Id;
        public override bool Equals(object? obj) => obj is SceneKey other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(Route, Id);
        public override string ToString() => $"{Route}_{Id:00}";

        /// <summary>
        /// "경로_번호"를 읽는다. 코어와 같이 밑줄로 나눈 첫 조각이 경로, 두 번째가 번호다.
        /// </summary>
        public static bool TryParse(string text, out SceneKey key, out string error)
        {
            key = default;
            error = string.Empty;
            string[] parts = text.Split('_', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2)
            {
                error = "장면 번호가 없습니다. `이름_번호` 꼴로 적어야 합니다.";
                return false;
            }
            if (parts.Length > 2)
            {
                error = "장면 이름에 밑줄(_)이 있습니다. 코어는 첫 밑줄 앞을 이름, 그 뒤를 번호로 읽으므로 이름에는 밑줄을 쓸 수 없습니다.";
                return false;
            }
            if (!ulong.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out ulong id))
            {
                error = $"장면 번호 '{parts[1]}'가 숫자가 아닙니다.";
                return false;
            }
            key = new SceneKey(parts[0], id);
            return true;
        }
    }

    /// <summary>
    /// 실행 단위 하나. 보통 한 줄이지만, Line:와 BCH: 블록은 들여쓴 다음 줄들까지 묶는다.
    /// </summary>
    public sealed class ScenarioCommand
    {
        public ScenarioCommand(CommandKind kind, Token head, bool bisBlock)
        {
            Kind = kind;
            Head = head;
            BIsBlock = bisBlock;
            Tokens.Add(head);
        }

        public CommandKind Kind { get; }
        public Token Head { get; }
        public bool BIsBlock { get; }
        public List<Token> Tokens { get; } = new List<Token>();
        public List<SpeakText> Texts { get; } = new List<SpeakText>();

        public int FirstLine => Head.Line;
        public int LastLine => Tokens.Max(token => token.Line);

        public IEnumerable<Token> Options => Tokens.Where(token => token.Kind == TokenKind.Option);

        public bool HasOption(string optionWithoutMark) => Options.Any(option => option.Value == "?" + optionWithoutMark);

        /// <summary>
        /// 명령 이름 뒤의 번호들. BG_5 → [5], CH_00_01 → [0, 1], Line: 블록은 들여쓴 번호 줄들.
        /// 숫자가 아닌 조각이 있으면 null.
        /// </summary>
        public List<ulong>? GetHeadNumbers()
        {
            List<string> parts = new List<string>();
            if (BIsBlock)
            {
                parts.AddRange(Tokens.Where(token => token.Kind == TokenKind.Number).Select(token => token.Value));
            }
            else
            {
                string[] split = Head.Value.Split('_');
                parts.AddRange(split.Skip(1));
            }

            List<ulong> numbers = new List<ulong>();
            foreach (string part in parts)
            {
                if (!ulong.TryParse(part, NumberStyles.None, CultureInfo.InvariantCulture, out ulong number))
                {
                    return null;
                }
                numbers.Add(number);
            }
            return numbers;
        }

        /// <summary>SS#이름_번호나 JMP_이름_번호의 장면 부분.</summary>
        public string SceneText
        {
            get
            {
                if (Kind == CommandKind.SceneStart)
                {
                    return Head.Value.StartsWith("SS#", StringComparison.Ordinal) ? Head.Value.Substring(3) : Head.Value.Substring(2);
                }
                if (Kind == CommandKind.Jump)
                {
                    return Head.Value.StartsWith("JMP_", StringComparison.Ordinal) ? Head.Value.Substring(4) : Head.Value.Substring(3);
                }
                return string.Empty;
            }
        }

        /// <summary>LineBG 뒤의 입력값 (전화 상대 캐릭터 번호 등).</summary>
        public string CustomInput => string.Join(" ", Tokens.Where(token => token.Kind == TokenKind.CustomInput).Select(token => token.Value));
    }

    /// <summary>주석도 명령도 아니어서 실행되지 않는 줄.</summary>
    public sealed class StrayLine
    {
        public StrayLine(int line, int start, string text)
        {
            Line = line;
            Start = start;
            Text = text;
        }

        public int Line { get; }
        public int Start { get; }
        public string Text { get; }
    }

    /// <summary>.vwso 한 파일을 읽은 결과.</summary>
    public sealed class ScenarioDocument
    {
        public List<ScenarioCommand> Commands { get; } = new List<ScenarioCommand>();
        public List<StrayLine> StrayLines { get; } = new List<StrayLine>();
        public string[] Lines { get; private set; } = Array.Empty<string>();

        public IEnumerable<ScenarioCommand> Scenes => Commands.Where(command => command.Kind == CommandKind.SceneStart);

        public static ScenarioDocument Parse(string text)
        {
            ScenarioDocument document = new ScenarioDocument();
            document.Lines = SplitLines(text);
            string[] lines = document.Lines;

            int index = 0;
            while (index < lines.Length)
            {
                string raw = lines[index];
                string trimmed = raw.Trim();
                if (trimmed.Length == 0 || trimmed.StartsWith("//", StringComparison.Ordinal))
                {
                    index++;
                    continue;
                }

                CommandKind kind = VisualWaveSpec.Classify(trimmed);
                if (kind == CommandKind.None)
                {
                    document.StrayLines.Add(new StrayLine(index, raw.Length - raw.TrimStart().Length, trimmed));
                    index++;
                    continue;
                }

                List<Token> rawTokens = SplitTokens(raw, index);
                bool bisBlock = (kind == CommandKind.Line && trimmed.StartsWith("Line:", StringComparison.Ordinal))
                    || (kind == CommandKind.Branch && trimmed.StartsWith("BCH:", StringComparison.Ordinal));

                Token head = rawTokens[0];
                head.Kind = TokenKind.Head;
                ScenarioCommand command = new ScenarioCommand(kind, head, bisBlock);
                AddTokens(command, rawTokens.Skip(1));
                index++;

                if (bisBlock)
                {
                    // 들여쓴 줄 중 번호, ?옵션, !텍스트로 시작하는 줄까지가 블록이다. 빈 줄에서 끝난다.
                    while (index < lines.Length)
                    {
                        string next = lines[index];
                        string nextTrimmed = next.Trim();
                        if (nextTrimmed.Length == 0 || next.Length == nextTrimmed.Length || nextTrimmed.StartsWith("//", StringComparison.Ordinal))
                        {
                            break;
                        }
                        char first = nextTrimmed[0];
                        if (first != '?' && first != '!' && !char.IsDigit(first))
                        {
                            break;
                        }
                        AddTokens(command, SplitTokens(next, index));
                        index++;
                    }
                }

                document.Commands.Add(command);
            }

            return document;
        }

        public static string[] SplitLines(string text)
        {
            string[] lines = text.Split('\n');
            for (int index = 0; index < lines.Length; index++)
            {
                if (lines[index].EndsWith("\r", StringComparison.Ordinal))
                {
                    lines[index] = lines[index].Substring(0, lines[index].Length - 1);
                }
            }
            return lines;
        }

        private static void AddTokens(ScenarioCommand command, IEnumerable<Token> tokens)
        {
            Token? pendingLanguage = null;
            foreach (Token token in tokens)
            {
                if (pendingLanguage != null)
                {
                    if (token.Value.StartsWith("\"", StringComparison.Ordinal))
                    {
                        token.Kind = TokenKind.Text;
                        command.Tokens.Add(token);
                        command.Texts.Add(new SpeakText(pendingLanguage, token));
                        pendingLanguage = null;
                        continue;
                    }
                    command.Texts.Add(new SpeakText(pendingLanguage, null));
                    pendingLanguage = null;
                }

                if (token.Value.StartsWith("?", StringComparison.Ordinal))
                {
                    token.Kind = TokenKind.Option;
                }
                else if (token.Value.StartsWith("!LA_", StringComparison.Ordinal))
                {
                    token.Kind = TokenKind.LanguageTag;
                    pendingLanguage = token;
                }
                else if (token.Value.StartsWith("!GV_", StringComparison.Ordinal))
                {
                    token.Kind = TokenKind.GlobalVariable;
                }
                else if (command.BIsBlock && command.Kind == CommandKind.Line && token.Value.All(char.IsDigit))
                {
                    token.Kind = TokenKind.Number;
                }
                else if (command.Kind == CommandKind.LineBackground && !token.Value.StartsWith("\"", StringComparison.Ordinal))
                {
                    token.Kind = TokenKind.CustomInput;
                }
                else
                {
                    token.Kind = TokenKind.Unknown;
                }
                command.Tokens.Add(token);
            }

            if (pendingLanguage != null)
            {
                command.Texts.Add(new SpeakText(pendingLanguage, null));
            }
        }

        /// <summary>
        /// 공백으로 나누되, 따옴표 안의 공백과 ?CD_[...] 안의 공백은 나누지 않는다.
        /// </summary>
        public static List<Token> SplitTokens(string line, int lineNumber)
        {
            List<Token> tokens = new List<Token>();
            int index = 0;
            while (index < line.Length)
            {
                while (index < line.Length && (line[index] == ' ' || line[index] == '\t'))
                {
                    index++;
                }
                if (index >= line.Length)
                {
                    break;
                }

                int start = index;
                bool bisInQuote = false;
                bool bisCondition = string.CompareOrdinal(line, start, "?CD_", 0, 4) == 0;
                bool bisConditionClosed = false;
                while (index < line.Length)
                {
                    char c = line[index];
                    if (c == '"')
                    {
                        bisInQuote = !bisInQuote;
                    }
                    else if (!bisInQuote && c == ']' && bisCondition)
                    {
                        bisConditionClosed = true;
                    }
                    else if (!bisInQuote && (c == ' ' || c == '\t') && !(bisCondition && !bisConditionClosed))
                    {
                        break;
                    }
                    index++;
                }

                tokens.Add(new Token(TokenKind.Unknown, lineNumber, start, line.Substring(start, index - start), !bisInQuote));
            }
            return tokens;
        }

        /// <summary>그 위치를 덮는 명령과 토큰.</summary>
        public (ScenarioCommand? Command, Token? Token) FindAt(int line, int character)
        {
            foreach (ScenarioCommand command in Commands)
            {
                if (line < command.FirstLine || line > command.LastLine)
                {
                    continue;
                }
                foreach (Token token in command.Tokens)
                {
                    if (token.Contains(line, character))
                    {
                        return (command, token);
                    }
                }
                return (command, null);
            }
            return (null, null);
        }

        /// <summary>그 줄이 속한 명령 (블록의 들여쓴 줄 포함).</summary>
        public ScenarioCommand? FindCommandOnLine(int line)
        {
            return Commands.FirstOrDefault(command => line >= command.FirstLine && line <= command.LastLine);
        }
    }
}
