using System;
using System.Collections.Generic;
using System.Linq;

namespace VisualWaveServer.Syntax
{
    /// <summary>
    /// 시나리오 한 줄이 어떤 명령인지. VisualWaveCoreLib ScenarioInterface.ScenarioLineType과 같은 구분이다.
    /// </summary>
    public enum CommandKind
    {
        None,
        SceneStart,
        SceneEnd,
        Background,
        Character,
        DeleteCharacter,
        Line,
        LineBackground,
        Branch,
        BranchBackground,
        Jump,
        BGM,
        SFX,
        PropEffect,
        EndPropEffect,
        CGEffect,
        CameraEffect,
        CustomEffect,
        PostProcessing,
        DenialSkip,
        GlobalVariable
    }

    /// <summary>옵션(?...) 한 종류에 대한 설명.</summary>
    public sealed class OptionSpec
    {
        public OptionSpec(string name, string summary, string detail = "")
        {
            Name = name;
            Summary = summary;
            Detail = detail;
        }

        /// <summary>물음표를 뺀 이름. 값을 받는 옵션은 접두사까지만 (예: "PS_", "EF_Focus(").</summary>
        public string Name { get; }
        public string Summary { get; }
        public string Detail { get; }
    }

    /// <summary>명령 한 종류에 대한 설명과, 그 명령 뒤에 올 수 있는 옵션들.</summary>
    public sealed class CommandSpec
    {
        public CommandSpec(CommandKind kind, string keyword, string syntax, string summary, string detail,
            string snippet, IEnumerable<OptionSpec>? options = null)
        {
            Kind = kind;
            Keyword = keyword;
            Syntax = syntax;
            Summary = summary;
            Detail = detail;
            Snippet = snippet;
            Options = (options ?? Enumerable.Empty<OptionSpec>()).ToList();
        }

        public CommandKind Kind { get; }
        public string Keyword { get; }
        public string Syntax { get; }
        public string Summary { get; }
        public string Detail { get; }
        public string Snippet { get; }
        public IReadOnlyList<OptionSpec> Options { get; }

        public OptionSpec? FindOption(string optionWithoutMark)
        {
            foreach (OptionSpec option in Options)
            {
                if (option.Name.EndsWith("_") || option.Name.EndsWith("("))
                {
                    if (optionWithoutMark.StartsWith(option.Name, StringComparison.Ordinal))
                    {
                        return option;
                    }
                }
                else if (optionWithoutMark == option.Name)
                {
                    return option;
                }
            }
            return null;
        }
    }

    /// <summary>
    /// Visual Wave 문법. 코어(VisualWaveCoreLib)의 파서와 시작용 핸들러(Starter)가 처리하는 명령과 옵션만 담는다.
    /// 게임마다 추가한 옵션은 스크립트 폴더의 visualwave.project.json에 선언한다 (ProjectOptions).
    /// </summary>
    public static class VisualWaveSpec
    {
        // 흔들림은 배경, 캐릭터, CG가 함께 쓴다 (VisualWaveUnityLib ShakeMotion).
        private static readonly OptionSpec Shiver = new OptionSpec("EF_Shiver", "대각선으로 짧게 부르르 떨기 (0.4초)",
            "같은 리소스를 다시 부르면서 붙이면 다시 그리지 않고 흔들기만 합니다.");
        private static readonly OptionSpec Sway = new OptionSpec("EF_Sway", "좌우로 천천히 흔들기",
            "같은 리소스를 다시 부르면서 붙이면 다시 그리지 않고 흔들기만 합니다.");
        private static readonly OptionSpec Hop = new OptionSpec("EF_Hop", "위로 튀었다가 작게 두어 번 튕기기",
            "같은 리소스를 다시 부르면서 붙이면 다시 그리지 않고 흔들기만 합니다.");

        public static readonly OptionSpec PositionPreset = new OptionSpec("PS_", "위치 프리셋",
            ".vwsor의 #PRESET에 적은 번호. 예: ?PS_13");
        public static readonly OptionSpec SizePreset = new OptionSpec("SZ_", "크기 프리셋",
            ".vwsor의 ##CH_DETAIL에 적은 CHSet 번호. 생략하면 CHSet_1. 예: ?SZ_2");
        public static readonly OptionSpec JumpOption = new OptionSpec("JMP_", "고르면 이동할 장면",
            "SS#에 적은 장면 이름과 번호. 예: ?JMP_Chapter1-B_00");
        public static readonly OptionSpec ConditionOption = new OptionSpec("CD_", "선택지를 보일 조건",
            "?CD_[왼쪽 연산자 오른쪽]. 연산자는 == != < > <= >= 중 하나이고, 적어도 한쪽은 !GV_<변수>여야 합니다. " +
            "조건이 맞지 않으면 그 선택지는 비활성화됩니다.\n\n예: `?CD_[!GV_HasKey == \"True\"]`");
        public static readonly IReadOnlyList<CommandSpec> Commands = new List<CommandSpec>
        {
            new CommandSpec(CommandKind.SceneStart, "SS#", "SS#<장면 이름>_<번호>",
                "장면 시작",
                "장면 이름에는 밑줄(_)을 쓸 수 없습니다. 폴더 구분은 #로 적습니다.\n\n예: `SS#Chapter1#Intro_00`",
                "SS#${1:장면이름}_${2:00}"),
            new CommandSpec(CommandKind.SceneEnd, "ES", "ES", "장면 끝", "SS#로 시작한 장면을 닫습니다.", "ES"),
            new CommandSpec(CommandKind.Background, "BG_", "BG_<배경 번호> [?EF_전환]",
                "배경 바꾸기",
                "시작용 핸들러는 옵션이 없으면 디졸브로 바꿉니다.",
                "BG_${1:00}",
                new[]
                {
                    new OptionSpec("EF_Dissolve", "디졸브 (옵션 없이 쓴 것과 같음)"),
                    new OptionSpec("EF_Cut", "전환 없이 즉시 바꾸기"),
                    Shiver, Sway, Hop
                }),
            new CommandSpec(CommandKind.Character, "CH_", "CH_<캐릭터>_<표정> ?PS_<위치> [?SZ_<크기>] [?EF_...]",
                "캐릭터 등장 또는 표정 바꾸기",
                "처음이면 등장하고, 이미 있으면 표정과 위치만 바뀝니다.",
                "CH_${1:00}_${2:00} ?PS_${3:00}",
                new[]
                {
                    PositionPreset, SizePreset,
                    Shiver, Sway, Hop
                }),
            new CommandSpec(CommandKind.DeleteCharacter, "DCH_", "DCH_<캐릭터>",
                "캐릭터 퇴장", "그 캐릭터를 화면에서 내립니다.",
                "DCH_${1:00}"),
            new CommandSpec(CommandKind.Line, "Line_", "Line_<캐릭터>[_<표정>] ?EF_Typing !LA_KO \"대사\" !LA_EN \"...\"",
                "대사",
                "표정 번호를 붙이면 화면에 있는 그 캐릭터의 표정이 대사에 맞춰 바뀝니다.\n\n" +
                "여러 줄로 쓸 때는 `Line:` 다음 줄부터 들여쓰기해서 번호, ?옵션, !LA_를 한 줄씩 적습니다.",
                "Line_${1:06} ?EF_Typing !LA_KO \"$2\"",
                new[]
                {
                    new OptionSpec("EF_Typing", "한 글자씩 타자 치듯 출력", "출력 중에 클릭하면 전체 문장이 바로 나옵니다.")
                }),
            new CommandSpec(CommandKind.LineBackground, "LineBG_", "LineBG_<대사창 번호> [입력값]",
                "대사창 바꾸기",
                ".vwsor #LineBG의 번호. 시작용 프로젝트에는 00 기본 대사창이 있습니다.",
                "LineBG_${1:00}"),
            new CommandSpec(CommandKind.Branch, "BCH", "BCH ?LineBackground_False ?JMP_<장면>_<번호> !LA_KO \"선택지\"",
                "선택지 하나",
                "연달아 적은 BCH가 한 번에 나옵니다. 여러 줄로 쓸 때는 `BCH:` 다음 줄부터 들여쓰기해서 옵션과 !LA_를 한 줄씩 적습니다.",
                "BCH ?LineBackground_False ?JMP_${1:장면}_${2:00} !LA_KO \"$3\"",
                new[]
                {
                    JumpOption,
                    new OptionSpec("LineBackground_False", "선택지가 나오는 동안 대사창 숨기기"),
                    new OptionSpec("LineBackground_True", "선택지가 나오는 동안 대사창 보이기 (기본)"),
                    ConditionOption
                }),
            new CommandSpec(CommandKind.BranchBackground, "BCHBG_", "BCHBG_<선택지 창 번호>",
                "선택지 창 바꾸기", ".vwsor #BranchBG의 번호. 시작용 핸들러는 처리하지 않으므로 필요한 게임에서 핸들러를 고쳐 씁니다.",
                "BCHBG_${1:00}"),
            new CommandSpec(CommandKind.Jump, "JMP_", "JMP_<장면 이름>_<번호>",
                "다른 장면으로 이동", "예: `JMP_Chapter1-After_00`",
                "JMP_${1:장면}_${2:00}"),
            new CommandSpec(CommandKind.BGM, "BGM_", "BGM_<번호>", "배경음 바꾸기", ".vwsor #BGM의 번호.", "BGM_${1:00}"),
            new CommandSpec(CommandKind.SFX, "SFX_", "SFX_<번호>", "효과음 재생", ".vwsor #SFX의 번호.", "SFX_${1:00}"),
            new CommandSpec(CommandKind.PropEffect, "PPEF_", "PPEF_<배경 번호>_<아이템 번호>",
                "프롭 연출 보이기", ".vwsor #PPEFBG와 #PPEFITEM의 번호.", "PPEF_${1:00}_${2:00}"),
            new CommandSpec(CommandKind.EndPropEffect, "DPPEF", "DPPEF", "프롭 연출 끝내기", "", "DPPEF"),
            new CommandSpec(CommandKind.CGEffect, "CG_", "CG_<번호> [?EF_OnlyCG] [?EF_...]",
                "CG 보이기",
                "배경 위에 CG를 화면 가득 보여줍니다. 다음 BG_에서 걷힙니다.",
                "CG_${1:00} ?EF_OnlyCG",
                new[]
                {
                    new OptionSpec("EF_OnlyCG", "캐릭터와 대사창을 치우고 CG만 보이기",
                        "코어가 첫 번째 옵션만 읽으므로 반드시 CG 번호 바로 뒤에 적어야 합니다."),
                    Shiver, Sway, Hop
                }),
            new CommandSpec(CommandKind.CameraEffect, "CameraEF_", "CameraEF_<번호>", "카메라 연출", ".vwsor #CAMERAEF의 번호.", "CameraEF_${1:00}"),
            new CommandSpec(CommandKind.CustomEffect, "CustomEF_", "CustomEF_<번호>",
                "장면 전환 연출",
                "시작용 핸들러는 #CUSTOMEF의 프리팹으로 화면을 덮은 뒤 서서히 걷습니다. 00은 검은 화면, 01은 흰 화면입니다.",
                "CustomEF_${1:00}"),
            new CommandSpec(CommandKind.PostProcessing, "PostProcess", "PostProcess...", "후처리", ".vwsor #POSTPROCESSING.", "PostProcess"),
            new CommandSpec(CommandKind.DenialSkip, "DenialSkip", "DenialSkip", "스킵 막기",
                "현재 런타임(ChiefVisualWaveManager)에 구현되어 있지 않아 실행하면 예외가 납니다.", "DenialSkip"),
            new CommandSpec(CommandKind.GlobalVariable, "!GV_", "!GV_<변수>_<Plus|Minus|Set>_\"값\"",
                "전역 변수 바꾸기",
                "선택지(BCH) 안에서 고를 때 적용됩니다. 단독 줄로 쓴 !GV_는 현재 런타임이 건너뜁니다.",
                "!GV_${1:변수}_${2|Plus,Minus,Set|}_\"${3:1}\"")
        };

        /// <summary>코어 GetScenarioLineType과 같은 순서로 줄의 종류를 정한다 (앞부분 일치, 먼저 걸리는 쪽).</summary>
        public static CommandKind Classify(string line)
        {
            string trimmed = line.Trim();
            if (trimmed.StartsWith("PostProcess", StringComparison.Ordinal)) return CommandKind.PostProcessing;
            if (trimmed.StartsWith("DenialSkip", StringComparison.Ordinal)) return CommandKind.DenialSkip;
            if (trimmed.StartsWith("CameraEF", StringComparison.Ordinal)) return CommandKind.CameraEffect;
            if (trimmed.StartsWith("CustomEF", StringComparison.Ordinal)) return CommandKind.CustomEffect;
            if (trimmed.StartsWith("LineBG", StringComparison.Ordinal)) return CommandKind.LineBackground;
            if (trimmed.StartsWith("BCHBG", StringComparison.Ordinal)) return CommandKind.BranchBackground;
            if (trimmed.StartsWith("DPPEF", StringComparison.Ordinal)) return CommandKind.EndPropEffect;
            if (trimmed.StartsWith("Line", StringComparison.Ordinal)) return CommandKind.Line;
            if (trimmed.StartsWith("PPEF", StringComparison.Ordinal)) return CommandKind.PropEffect;
            if (trimmed.StartsWith("BCH", StringComparison.Ordinal)) return CommandKind.Branch;
            if (trimmed.StartsWith("JMP", StringComparison.Ordinal)) return CommandKind.Jump;
            if (trimmed.StartsWith("BGM", StringComparison.Ordinal)) return CommandKind.BGM;
            if (trimmed.StartsWith("SFX", StringComparison.Ordinal)) return CommandKind.SFX;
            if (trimmed.StartsWith("DCH", StringComparison.Ordinal)) return CommandKind.DeleteCharacter;
            if (trimmed.StartsWith("!GV", StringComparison.Ordinal)) return CommandKind.GlobalVariable;
            if (trimmed.StartsWith("SS", StringComparison.Ordinal)) return CommandKind.SceneStart;
            if (trimmed.StartsWith("ES", StringComparison.Ordinal)) return CommandKind.SceneEnd;
            if (trimmed.StartsWith("CG", StringComparison.Ordinal)) return CommandKind.CGEffect;
            if (trimmed.StartsWith("CH", StringComparison.Ordinal)) return CommandKind.Character;
            if (trimmed.StartsWith("BG", StringComparison.Ordinal)) return CommandKind.Background;
            return CommandKind.None;
        }

        public static CommandSpec? Get(CommandKind kind) => Commands.FirstOrDefault(command => command.Kind == kind);

        /// <summary>대사 텍스트 안에서 쓰는 강조 문법 (VisualWaveCoreLib LineMarkup).</summary>
        public static readonly IReadOnlyList<(string Label, string Snippet, string Doc)> TextMarkups = new List<(string, string, string)>
        {
            ("<#RRGGBB_텍스트>", "<#${1:FFD27A}_${2:텍스트}>", "글자색. #RGB, #RGBA, #RRGGBB, #RRGGBBAA를 쓸 수 있습니다. 예: `<#FF9EB5_분홍>`"),
            ("<32pt_텍스트>", "<${1:37.5}pt_${2:텍스트}>", "글자 크기 (보통 30pt). 소수도 됩니다. 예: `<37.5pt_강조>`"),
            ("*텍스트*", "*${1:텍스트}*", "주변 글자의 1.25배 크기"),
            ("[Player]", "[Player]", "주인공 이름 (전역 변수 MainCharacterName)으로 바뀝니다. 시작용 핸들러가 바꿉니다."),
            ("<shake>…</shake>", "<shake>${1:텍스트}</shake>", "Text Animator(별도 패키지): 덜덜 떨기"),
            ("<wave>…</wave>", "<wave>${1:텍스트}</wave>", "Text Animator(별도 패키지): 물결"),
            ("<wiggle>…</wiggle>", "<wiggle>${1:텍스트}</wiggle>", "Text Animator(별도 패키지): 꿈틀거리기"),
            ("<bounce>…</bounce>", "<bounce>${1:텍스트}</bounce>", "Text Animator(별도 패키지): 통통 튀기"),
            ("<dangle>…</dangle>", "<dangle>${1:텍스트}</dangle>", "Text Animator(별도 패키지): 매달려 흔들리기"),
            ("<pend>…</pend>", "<pend>${1:텍스트}</pend>", "Text Animator(별도 패키지): 진자 운동"),
            ("<rainb>…</rainb>", "<rainb>${1:텍스트}</rainb>", "Text Animator(별도 패키지): 무지개색"),
            ("<rot>…</rot>", "<rot>${1:텍스트}</rot>", "Text Animator(별도 패키지): 회전"),
            ("<incr>…</incr>", "<incr>${1:텍스트}</incr>", "Text Animator(별도 패키지): 커졌다 작아지기"),
            ("<slideh>…</slideh>", "<slideh>${1:텍스트}</slideh>", "Text Animator(별도 패키지): 가로로 미끄러지기"),
            ("<slidev>…</slidev>", "<slidev>${1:텍스트}</slidev>", "Text Animator(별도 패키지): 세로로 미끄러지기"),
            ("<swing>…</swing>", "<swing>${1:텍스트}</swing>", "Text Animator(별도 패키지): 그네처럼 흔들기"),
            ("{fade}…{/fade}", "{fade}${1:텍스트}{/fade}", "Text Animator 등장 효과: 서서히 나타나기"),
            ("{expand}…{/expand}", "{expand}${1:텍스트}{/expand}", "Text Animator 등장 효과: 펼쳐지며 나타나기"),
            ("<speed=0.5>…</speed>", "<speed=${1:0.5}>${2:텍스트}</speed>", "Text Animator(별도 패키지): 타자 속도 배율"),
            ("<waitfor=0.5>", "<waitfor=${1:0.5}>", "Text Animator(별도 패키지): 타자 중간에 잠깐 멈추기 (초)"),
            ("<waitinput>", "<waitinput>", "Text Animator(별도 패키지): 클릭할 때까지 타자 멈추기")
        };

        public static readonly string[] AnimatorTagIds =
        {
            "wave", "shake", "wiggle", "bounce", "dangle", "pend", "rainb", "rot", "incr", "slideh", "slidev",
            "swing", "fade", "expand", "speed", "waitfor", "waitinput"
        };

        public static readonly string[] ImageExtensions = { ".astc", ".dds", ".ktx", ".pvr", ".bmp", ".exr", ".gif", ".hdr", ".iff", ".jpeg", ".jpg", ".pct", ".pic", ".pict", ".png", ".psd", ".tga", ".tif", ".tiff", ".svg" };
        public static readonly string[] VideoExtensions = { ".mov", ".wav", ".mp4" };
        public static readonly string[] AudioExtensions = { ".aif", ".aiff", ".flac", ".it", ".mod", ".mp3", ".ogg", ".s3m", ".wav", ".xm", ".asf", ".avi", ".dv", ".m4v", ".mov", ".mp4", ".mpg", ".mpeg", ".ogv", ".vp8", ".webm", ".wmv" };
        public static readonly string[] PrefabExtensions = { ".prefab" };
    }
}
