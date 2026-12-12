using System;
using System.Collections.Generic;


namespace VisualWaveCoreLib
{
    /// <summary>
    /// One option of a scenario line, written ?EF_Name or ?EF_Name(argument).
    /// </summary>
    public struct ScenarioOption
    {
        public string Name;

        /// <summary>What stands between the brackets; null when there are none.</summary>
        public string Argument;

        /// <summary>False when a bracket is not closed, or something follows the option without a space.</summary>
        public bool BIsWellFormed;
    }

    /// <summary>
    /// Reads every ?EF_ option of a scenario line. The command parsers keep only the first one, in their
    /// Option field; what each option means is up to the game.
    ///
    /// Options are written before a line's first text, so nothing from the first !LA_ or !GV_ on is read:
    /// what is said may hold anything.
    /// </summary>
    public static class ScenarioOptionReader
    {
        public const string Prefix = "?EF_";


        public static ScenarioOption[] ReadAll(string line)
        {
            List<ScenarioOption> options = new List<ScenarioOption>();
            if (string.IsNullOrEmpty(line))
            {
                return options.ToArray();
            }

            int end = OptionsEnd(line);
            int at = line.IndexOf(Prefix, StringComparison.Ordinal);
            while (at >= 0 && at < end)
            {
                int next = at + Prefix.Length;
                if (at == 0 || char.IsWhiteSpace(line[at - 1]))
                {
                    ScenarioOption option;
                    if (TryReadAt(line, end, ref next, out option))
                    {
                        options.Add(option);
                    }
                }

                at = next < end ? line.IndexOf(Prefix, next, StringComparison.Ordinal) : -1;
            }

            return options.ToArray();
        }

        /// <param name="name">The option's name without ?EF_.</param>
        public static bool TryRead(string line, string name, out ScenarioOption option)
        {
            // Most lines carry no option at all, and this is asked for every one of them.
            if (!string.IsNullOrEmpty(line) && line.IndexOf(Prefix, StringComparison.Ordinal) >= 0)
            {
                foreach (ScenarioOption read in ReadAll(line))
                {
                    if (string.Equals(read.Name, name, StringComparison.Ordinal))
                    {
                        option = read;
                        return true;
                    }
                }
            }

            option = default(ScenarioOption);
            return false;
        }

        /// <param name="name">The option's name without ?EF_.</param>
        public static bool Has(string line, string name)
        {
            ScenarioOption option;
            return TryRead(line, name, out option);
        }

        private static int OptionsEnd(string line)
        {
            int end = line.Length;
            foreach (string mark in new string[] { "!LA_", "!GV_" })
            {
                int at = line.IndexOf(mark, StringComparison.Ordinal);
                if (at >= 0 && at < end)
                {
                    end = at;
                }
            }

            return end;
        }

        private static bool TryReadAt(string line, int end, ref int next, out ScenarioOption option)
        {
            option = default(ScenarioOption);

            int start = next;
            while (next < end && (char.IsLetterOrDigit(line[next]) || line[next] == '_'))
            {
                next++;
            }
            if (next == start)
            {
                return false;
            }

            option.Name = line.Substring(start, next - start);
            option.BIsWellFormed = true;

            if (next < end && line[next] == '(')
            {
                int close = line.IndexOf(')', next + 1);
                if (close < 0 || close >= end)
                {
                    option.Argument = line.Substring(next + 1, end - next - 1).Trim();
                    option.BIsWellFormed = false;
                    next = end;
                    return true;
                }

                option.Argument = line.Substring(next + 1, close - next - 1);
                next = close + 1;
            }

            if (next < line.Length && !char.IsWhiteSpace(line[next]))
            {
                option.BIsWellFormed = false;
            }

            return true;
        }
    }
}
