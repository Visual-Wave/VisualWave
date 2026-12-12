using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;


namespace VisualWaveCoreLib
{
    /// <summary>
    /// The emphasis a scenario line (.vwso) can carry, turned into TextMeshPro rich text:
    ///
    ///   *text*           1.25 times the surrounding font size
    ///   &lt;#FF8800_text&gt;   colour (#RGB, #RGBA,        -> &lt;color=#FF8800&gt;text&lt;/color&gt;
    ///                    #RRGGBB or #RRGGBBAA)
    ///   &lt;32pt_text&gt;      font size (32, or 28.5)     -> &lt;size=32&gt;text&lt;/size&gt;
    ///
    /// They nest, as in &lt;#FF4040_*very* &lt;40pt_loud&gt;&gt;. A backslash keeps the next character as it
    /// is: \* \&lt; \&gt; \\. Anything else that only looks like one - a '&gt;' with nothing open, a '&lt;' that
    /// does not start one of the two forms above - stays as written, so ordinary text and the rich text
    /// tags already in use pass through untouched. Whatever is left open at the end of the line is
    /// closed there.
    ///
    /// Text Animator's tags pass through whole, also inside the forms above, for the dialogue boxes that
    /// animate their text (TextAnimator_TMP): behaviours &lt;wave&gt;..&lt;/wave&gt; (&lt;shake&gt;, &lt;wiggle&gt;,
    /// &lt;bounce&gt;, ...), appearances {fade}..{/fade}, and the typewriter's actions &lt;waitfor=0.5&gt; and
    /// &lt;speed=0.5&gt;..&lt;/speed&gt;. Texts shown anywhere else take them out with StripAnimatorTags.
    /// </summary>
    public static class LineMarkup
    {
        private const decimal EmphasisScale = 1.25m;

        // The effect and action IDs in Text Animator's default databases. A game with its own effects
        // gives its list to SetAnimatorTagIDs.
        private const string DefaultAnimatorTagIDs = "wave|shake|wiggle|bounce|dangle|pend|rainb|rot|incr|slideh|slidev|swing|fade|expand|speed|waitfor|waitinput";
        private static Regex s_animatorTag = BuildAnimatorTag(DefaultAnimatorTagIDs.Split('|'));


        private enum Span
        {
            Color,
            Size
        }


        /// <summary>
        /// Replaces the tags that are passed through as Text Animator's. With none, no tag is.
        /// </summary>
        public static void SetAnimatorTagIDs(params string[] ids)
        {
            s_animatorTag = BuildAnimatorTag(ids);
        }

        private static Regex BuildAnimatorTag(string[] ids)
        {
            if (ids == null || ids.Length == 0)
            {
                return new Regex("(?!)");
            }

            string[] escaped = new string[ids.Length];
            for (int index = 0; index < ids.Length; index++)
            {
                escaped[index] = Regex.Escape(ids[index]);
            }
            string any = string.Join("|", escaped);
            return new Regex(
                "<\\/?(?:" + any + ")(?:[= ][^<>]*)?>|\\{[/#]?(?:" + any + ")(?:[= ][^{}]*)?\\}",
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        }

        public static string ToRichText(string line)
        {
            if (string.IsNullOrEmpty(line) || (line.IndexOf('*') < 0 && line.IndexOf('<') < 0 && line.IndexOf('\\') < 0))
            {
                return line;
            }

            StringBuilder result = new StringBuilder(line.Length + 32);
            // Everything open, in the order it was opened, so what is left at the end closes innermost first.
            List<Span> open = new List<Span>();
            Stack<string> sizes = new Stack<string>();
            bool emphasized = false;

            for (int index = 0; index < line.Length; index++)
            {
                char current = line[index];

                if (current == '\\' && index + 1 < line.Length && "*<>\\".IndexOf(line[index + 1]) >= 0)
                {
                    index++;
                    AppendLiteral(result, line[index]);
                    continue;
                }

                if (current == '*')
                {
                    emphasized = !emphasized;
                    result.Append(emphasized ? SizeTag(sizes, true) : "</size>");
                    continue;
                }

                if (current == '<' || current == '{')
                {
                    // A Text Animator tag goes through as it is; its '>' does not close anything.
                    Match animatorTag = s_animatorTag.Match(line, index);
                    if (animatorTag.Success && animatorTag.Index == index)
                    {
                        result.Append(animatorTag.Value);
                        index += animatorTag.Length - 1;
                        continue;
                    }
                }

                if (current == '<')
                {
                    int consumed;
                    string tag;
                    Span span;
                    if (TryReadOpening(line, index, out consumed, out tag, out span))
                    {
                        if (span == Span.Size)
                        {
                            if (emphasized) result.Append("</size>");
                            sizes.Push(tag);
                            result.Append(SizeTag(sizes, false));
                            if (emphasized) result.Append(SizeTag(sizes, true));
                        }
                        else
                        {
                            result.Append(tag);
                        }
                        open.Add(span);
                        index += consumed - 1;
                        continue;
                    }
                }

                if (current == '>' && open.Count > 0)
                {
                    int last = open.Count - 1;
                    if (open[last] == Span.Size)
                    {
                        if (emphasized) result.Append("</size>");
                        sizes.Pop();
                        result.Append("</size>");
                        if (emphasized) result.Append(SizeTag(sizes, true));
                    }
                    else
                    {
                        result.Append("</color>");
                    }
                    open.RemoveAt(last);
                    continue;
                }

                result.Append(current);
            }

            if (emphasized) result.Append("</size>");
            for (int index = open.Count - 1; index >= 0; index--)
            {
                result.Append(open[index] == Span.Color ? "</color>" : "</size>");
            }

            return result.ToString();
        }

        /// <summary>
        /// The text without Text Animator's tags, for a text that does not animate (a choice, the backlog,
        /// a quote in a popup), where they would show as written.
        /// </summary>
        public static string StripAnimatorTags(string text)
        {
            if (string.IsNullOrEmpty(text) || (text.IndexOf('<') < 0 && text.IndexOf('{') < 0))
            {
                return text;
            }

            return s_animatorTag.Replace(text, string.Empty);
        }

        /// <summary>
        /// "&lt;#hex_" or "&lt;number pt_" at this point, with how many characters it takes up and the rich
        /// text tag it opens.
        /// </summary>
        private static bool TryReadOpening(string line, int start, out int consumed, out string tag, out Span span)
        {
            consumed = 0;
            tag = null;
            span = Span.Color;

            int underscore = line.IndexOf('_', start + 1);
            // Short heads only: "#RRGGBBAA" or "123.5pt".
            if (underscore < 0 || underscore - start > 10)
            {
                return false;
            }

            string head = line.Substring(start + 1, underscore - start - 1);
            if (head.Length > 1 && head[0] == '#' && BIsHex(head, 1) && (head.Length == 4 || head.Length == 5 || head.Length == 7 || head.Length == 9))
            {
                tag = "<color=" + head + ">";
                span = Span.Color;
                consumed = underscore - start + 1;
                return true;
            }

            if (head.Length > 2 && head.EndsWith("pt") && BIsNumber(head.Substring(0, head.Length - 2)))
            {
                tag = head.Substring(0, head.Length - 2);
                span = Span.Size;
                consumed = underscore - start + 1;
                return true;
            }

            return false;
        }

        private static bool BIsHex(string text, int from)
        {
            for (int index = from; index < text.Length; index++)
            {
                char c = text[index];
                bool bisHex = (c >= '0' && c <= '9') || (c >= 'a' && c <= 'f') || (c >= 'A' && c <= 'F');
                if (!bisHex)
                {
                    return false;
                }
            }

            return true;
        }

        private static bool BIsNumber(string text)
        {
            if (text.Length == 0)
            {
                return false;
            }

            bool bisDotSeen = false;
            for (int index = 0; index < text.Length; index++)
            {
                char c = text[index];
                if (c == '.' && !bisDotSeen && index > 0 && index < text.Length - 1)
                {
                    bisDotSeen = true;
                    continue;
                }
                if (c < '0' || c > '9')
                {
                    return false;
                }
            }

            return true;
        }

        private static string SizeTag(Stack<string> sizes, bool emphasized)
        {
            // TMP percentages refer to the text component's base size, even inside another size tag.
            if (sizes.Count == 0)
            {
                return "<size=" + (100 * EmphasisScale).ToString("0.##", CultureInfo.InvariantCulture) + "%>";
            }
            string size = sizes.Peek();
            if (emphasized)
            {
                decimal points = decimal.Parse(size, CultureInfo.InvariantCulture) * EmphasisScale;
                size = points.ToString("0.##########", CultureInfo.InvariantCulture);
            }
            return "<size=" + size + ">";
        }

        /// <summary>
        /// An escaped character as itself. A '&lt;' is kept from being read as the start of a tag.
        /// </summary>
        private static void AppendLiteral(StringBuilder result, char character)
        {
            if (character == '<')
            {
                result.Append("<noparse><</noparse>");
            }
            else
            {
                result.Append(character);
            }
        }
    }
}
