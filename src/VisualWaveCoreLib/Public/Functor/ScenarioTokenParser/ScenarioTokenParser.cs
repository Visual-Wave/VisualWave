using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using static VisualWaveCoreLib.ScenarioTokenParser.BackgroundCommand;
using static VisualWaveCoreLib.ScenarioTokenParser.BGMCommand;
using static VisualWaveCoreLib.ScenarioTokenParser.BranchBackgroundCommand;
using static VisualWaveCoreLib.ScenarioTokenParser.LineCommand;
using static VisualWaveCoreLib.ScenarioTokenParser.PropEffectCommand;


namespace VisualWaveCoreLib
{
    public static class ScenarioTokenParser
    {
        private static readonly char[] RemoveEmptyEntriesChar = new char[] { ' ' };
        private static readonly char[] RemoveUnderScoreEntriesChar = new char[] { '_' };
        private static readonly char[] RemoveTotalEntriesChar = new char[] { ' ', '_' };


        #region Background
        public static class BackgroundCommand
        {
            public struct BackgroundCommandDesc
            {
                public UInt64 BackgroundResourceID;
                public string Option;
            }


            public static bool TryParseCommand(in string line, out BackgroundCommandDesc desc)
            {
                if(ScenarioInterface.GetScenarioLineType(line) != ScenarioInterface.ScenarioLineType.Background)
                {
                    desc = default;
                    return false;
                }

                try
                {
                    string[] parts = line.Trim().Replace("?EF_Idle", string.Empty).Split(ScenarioTokenParser.RemoveEmptyEntriesChar, StringSplitOptions.RemoveEmptyEntries);

                    UInt64 id = (UInt64)int.Parse(parts[0].Split('_')[1]);
                    string option = parts.Length > 1 ? parts[1].Replace("?EF_", string.Empty) : string.Empty;

                    desc = new BackgroundCommandDesc()
                    {
                        BackgroundResourceID = id,
                        Option = option
                    };
                }
                catch
                {
                    desc = default;
                    return false;
                }

                return true;
            }
        }
        #endregion

        #region Character
        public static class CharacterCommand
        {
            public struct CharacterCommandDesc
            {
                public UInt64 CharacterResourceID;
                public UInt32 ExpressionID;

                public UInt32 SizePresetID;
                public UInt64 PosPresetID;
                public string Option;
            }


            public static bool TryParseCommand(in string line, out CharacterCommandDesc desc)
            {
                if (ScenarioInterface.GetScenarioLineType(line) != ScenarioInterface.ScenarioLineType.Character)
                {
                    desc = default;
                    return false;
                }

                try
                {
                    string[] parts = line.Trim().Replace("?EF_Idle", string.Empty).Split(ScenarioTokenParser.RemoveEmptyEntriesChar, StringSplitOptions.RemoveEmptyEntries);

                    string[] mainParts = parts[0].Split('_');
                    UInt64 characterID = UInt64.Parse(mainParts[1]);
                    UInt32 expressionID = 0;
                    if (mainParts.Length >= 3)
                    {
                        expressionID = UInt32.Parse(mainParts[2]);
                    }
                    else
                    {
                        expressionID = 0;
                    }

                    UInt32 sizePresetID = 1;
                    foreach (string part in parts)
                    {
                        if (part.StartsWith("?SZ_"))
                        {
                            sizePresetID = UInt32.Parse(part.Split('_')[1]);
                            break;
                        }
                    }

                    UInt64 posPresetID = 0;
                    foreach (string part in parts)
                    {
                        if (part.StartsWith("?PS_"))
                        {
                            posPresetID = UInt64.Parse(part.Split('_')[1]);
                            break;
                        }
                    }

                    string option = string.Empty;
                    foreach (string part in parts)
                    {
                        if (part.StartsWith("?EF_"))
                        {
                            option = part.Replace("?EF_", string.Empty);
                            break;
                        }
                    }

                    desc = new CharacterCommandDesc()
                    {
                        CharacterResourceID = characterID,
                        ExpressionID = expressionID,

                        SizePresetID = sizePresetID,
                        PosPresetID = posPresetID,
                        Option = option
                    };
                }
                catch
                {
                    desc = default;
                    return false;
                }

                return true;
            }
        }
        public static class DeleteCharacterCommand
        {
            public struct DeleteCharacterCommandDesc
            {
                public UInt64 CharacterResourceID;
                public string Option;
            }


            public static bool TryParseCommand(in string line, out DeleteCharacterCommandDesc desc)
            {
                if (ScenarioInterface.GetScenarioLineType(line) != ScenarioInterface.ScenarioLineType.DeleteCharacter)
                {
                    desc = default;
                    return false;
                }

                try
                {
                    string[] parts = line.Trim().Replace("?EF_Idle", string.Empty).Split(ScenarioTokenParser.RemoveEmptyEntriesChar, StringSplitOptions.RemoveEmptyEntries);

                    UInt64 id = (UInt64)int.Parse(parts[0].Split('_')[1]);
                    string option = parts.Length > 1 ? parts[1].Replace("?EF_", string.Empty) : string.Empty;

                    desc = new DeleteCharacterCommandDesc()
                    {
                        CharacterResourceID = id,
                        Option = option
                    };
                }
                catch
                {
                    desc = default;
                    return false;
                }

                return true;
            }
        }
        #endregion

        #region Line
        public static class LineCommand
        {
            public struct LineCommandDesc
            {
                public UInt64 CharacterResourceID;
                public (string Language, string Content)[] SpeakTexts;
                public string Option;
            }


            public static bool TryParseCommand(in string line, out LineCommandDesc desc)
            {
                if (ScenarioInterface.GetScenarioLineType(line) != ScenarioInterface.ScenarioLineType.Line)
                {
                    desc = default;
                    return false;
                }

                try
                {
                    string[] parts = line.Trim().Replace("?EF_Idle", string.Empty).Split(ScenarioTokenParser.RemoveEmptyEntriesChar, StringSplitOptions.RemoveEmptyEntries);

                    UInt64 characterID = UInt64.Parse(parts[0].Split('_')[1]);

                    List<(string Language, string Content)> speakTexts = new List<(string Language, string Content)>();
                    for(int index = 0; index < parts.Length; index++)
                    {
                        if(parts[index].StartsWith("!LA_"))
                        {
                            string language = parts[index].Split('_')[1];

                            int speakIndex = index + 1;
                            string speakText = parts[speakIndex].Replace("\"", "");

                            speakIndex++;
                            for (; speakIndex < parts.Length; speakIndex++)
                            {
                                if (parts[speakIndex].StartsWith("!LA_"))
                                {
                                    break;
                                }

                                speakText += $" {parts[speakIndex].Replace("\"", "")}";

                                if (parts[speakIndex].Contains("\""))
                                {
                                    break;
                                }
                            }

                            speakTexts.Add((language, speakText));
                        }
                    }

                    string option = string.Empty;
                    foreach (string part in parts)
                    {
                        if (part.StartsWith("?EF_"))
                        {
                            option = part.Replace("?EF_", string.Empty);
                            break;
                        }
                    }

                    desc = new LineCommandDesc()
                    {
                        CharacterResourceID = characterID,
                        SpeakTexts = speakTexts.ToArray(),
                        Option = option
                    };
                }
                catch
                {
                    desc = default;
                    return false;
                }

                return true;
            }
        }
        public static class LineBackgroundCommand
        {
            public struct LineBackgroundCommandDesc
            {
                public UInt64 LineBackgroundResourceID;
                public string Option;
                public string CustomInput;
            }


            public static bool TryParseCommand(in string line, out LineBackgroundCommandDesc desc)
            {
                if (ScenarioInterface.GetScenarioLineType(line) != ScenarioInterface.ScenarioLineType.LineBackground)
                {
                    desc = default;
                    return false;
                }

                try
                {
                    string[] parts = line.Trim().Replace("?EF_Idle", string.Empty).Split(ScenarioTokenParser.RemoveEmptyEntriesChar, StringSplitOptions.RemoveEmptyEntries);

                    UInt64 id = (UInt64)int.Parse(parts[0].Split('_')[1]);
                    string option = string.Empty;
                    if(parts.Length > 1 && parts[1].StartsWith("?EF_"))
                    {
                        option = parts[1].Replace("?EF_", string.Empty);
                    }

                    string customInput = string.Empty;
                    for(int index = (option == string.Empty ? 1 : 2); index < parts.Length; index++)
                    {
                        customInput += parts[index];

                        if(index + 1 < parts.Length)
                        {
                            customInput += " ";
                        }
                    }

                    desc = new LineBackgroundCommandDesc()
                    {
                        LineBackgroundResourceID = id,
                        Option = option,
                        CustomInput = customInput
                    };
                }
                catch
                {
                    desc = default;
                    return false;
                }

                return true;
            }
        }
        #endregion

        #region Branch
        public static class BranchCommand
        {
            public enum ConditionType
            { 
                Equal,
                NotEqual,

                /// <summary>
                /// <
                /// </summary>
                LeftIsLessThenRight,

                /// <summary>
                /// >
                /// </summary>
                LeftIsGreaterThenRight,

                /// <summary>
                /// <=
                /// </summary>
                LeftIsLessOrEqualThenRight,

                /// <summary>
                /// >=
                /// </summary>
                LeftIsGreaterOrEqualThenRight
            }

            public struct BranchCommandDesc
            {
                public (string Param_0, ConditionType Operator, string Param_1)[] Conditions;
                public (string Language, string Content)[] SpeakTexts;
                public (string GlobalVariableName, GlobalVariableManipulateCommand.GlobalVariableManipulateType ManipulateType, string Value)[] GlobalVariableManipulates;
                public bool BIsLineBackgroundVisiable;
                public (string RouteName, UInt64 ID)? JumpTarget;
            }


            public static bool TryParseCommand(in string line, out BranchCommandDesc desc)
            {
                if (ScenarioInterface.GetScenarioLineType(line) != ScenarioInterface.ScenarioLineType.Branch)
                {
                    desc = default;
                    return false;
                }

                try
                {
                    string[] rawParts = line.Trim().Replace("?EF_Idle", string.Empty).Split(ScenarioTokenParser.RemoveEmptyEntriesChar, StringSplitOptions.RemoveEmptyEntries);

                    List<string> parts = new List<string>();
                    for (int index = 0; index < rawParts.Length; index++)
                    {
                        if (rawParts[index].StartsWith("BCH"))
                        {
                            parts.Add(rawParts[index]);
                        }
                        else if (rawParts[index].StartsWith("?CD_"))
                        {
                            string cdPart = string.Empty;
                            while (true)
                            {
                                cdPart += rawParts[index] + " ";
                                if (rawParts[index].Trim().EndsWith("]"))
                                {
                                    break;
                                }

                                index++;
                            }

                            parts.Add(cdPart.Trim());
                        }
                        else if (rawParts[index].StartsWith("?LineBackground_"))
                        {
                            parts.Add(rawParts[index]);
                        }
                        else if (rawParts[index].StartsWith("?JMP_"))
                        {
                            parts.Add(rawParts[index]);
                        }
                        else if (rawParts[index].StartsWith("!LA_"))
                        {
                            string laPart = string.Empty;
                            while (true)
                            {
                                if(index >= rawParts.Length)
                                {
                                    break;
                                }

                                laPart += rawParts[index] + " ";
                                if (rawParts[index].Trim().EndsWith("\""))
                                {
                                    break;
                                }

                                index++;
                            }

                            parts.Add(laPart.Trim());
                        }
                        else if (rawParts[index].StartsWith("!GV_"))
                        {
                            string gvPart = string.Empty;
                            while (true)
                            {
                                gvPart += rawParts[index] + " ";
                                if (rawParts[index].Trim().EndsWith("\""))
                                {
                                    break;
                                }

                                index++;
                            }

                            parts.Add(gvPart.Trim());
                        }
                        else
                        {
                            desc = default;
                            return false;
                        }
                    }

                    List<(string Param_0, ConditionType, string Param_1)> conditions = new List<(string Param_0, ConditionType, string Param_1)>();
                    List<(string Language, string Content)> speakTexts = new List<(string Language, string Content)>();
                    List<(string GlobalVariableName, GlobalVariableManipulateCommand.GlobalVariableManipulateType, string Value)> gvManipulates = new List<(string GlobalVariableName, GlobalVariableManipulateCommand.GlobalVariableManipulateType, string Value)>();
                    bool bisLineBackgroundVisiable = true;
                    (string RouteName, UInt64 ID)? jumpTarget = null;
                    foreach (string part in parts)
                    {
                        if (part.StartsWith("?CD_"))
                        {
                            string[] conditionParts = part.Replace("?CD_", string.Empty).Replace("[", string.Empty).Replace("]", string.Empty).Split(RemoveEmptyEntriesChar, StringSplitOptions.RemoveEmptyEntries);

                            string param_0 = conditionParts[0];
                            ConditionType conditionType = default;
                            string param_1 = conditionParts[2];

                            switch (conditionParts[1])
                            {
                                case "==":
                                    conditionType = ConditionType.Equal;
                                    break;

                                case "!=":
                                    conditionType = ConditionType.NotEqual;
                                    break;

                                case ">":
                                    conditionType = ConditionType.LeftIsGreaterThenRight;
                                    break;

                                case "<":
                                    conditionType = ConditionType.LeftIsLessThenRight;
                                    break;

                                case ">=":
                                    conditionType = ConditionType.LeftIsGreaterOrEqualThenRight;
                                    break;

                                case "<=":
                                    conditionType = ConditionType.LeftIsLessOrEqualThenRight;
                                    break;

                                default:
                                    desc = default;
                                    return false;
                            }

                            conditions.Add((param_0, conditionType, param_1));
                        }
                        else if (part.StartsWith("?LineBackground_"))
                        {
                            bisLineBackgroundVisiable = bool.Parse(part.Replace("?LineBackground_", string.Empty));
                        }
                        else if (part.StartsWith("?JMP_"))
                        {
                            var jumpTargetParts = part.Replace("?JMP_", string.Empty).Split(RemoveUnderScoreEntriesChar, StringSplitOptions.RemoveEmptyEntries);
                            jumpTarget = (jumpTargetParts[0], UInt64.Parse(jumpTargetParts[1]));
                        }
                        else if (part.StartsWith("!LA_"))
                        {
                            var speakTextParts = part.Replace("!LA_", string.Empty).Split(RemoveEmptyEntriesChar, StringSplitOptions.RemoveEmptyEntries);

                            string language = speakTextParts[0];
                            string speakText = string.Empty;
                            for (int index = 1; index < speakTextParts.Length; index++)
                            {
                                speakText += $"{speakTextParts[index]} ";
                            }
                            speakText = speakText.Replace("\"", string.Empty);

                            speakTexts.Add((language, speakText));
                        }
                        else if (part.StartsWith("!GV_"))
                        {
                            var gvManipulateParts = part.Replace("!GV_", string.Empty).Split(RemoveTotalEntriesChar, StringSplitOptions.RemoveEmptyEntries);

                            string globalVariableName = gvManipulateParts[0];
                            GlobalVariableManipulateCommand.GlobalVariableManipulateType gvManipulateType = default;
                            string value = gvManipulateParts[2].Replace("\"", string.Empty);

                            switch (gvManipulateParts[1].ToLower())
                            {
                                case "plus":
                                    gvManipulateType = GlobalVariableManipulateCommand.GlobalVariableManipulateType.Plus;
                                    break;

                                case "minus":
                                    gvManipulateType = GlobalVariableManipulateCommand.GlobalVariableManipulateType.Minus;
                                    break;

                                case "set":
                                    gvManipulateType = GlobalVariableManipulateCommand.GlobalVariableManipulateType.Set;
                                    break;

                                default:
                                    desc = default;
                                    return false;
                            }

                            gvManipulates.Add((globalVariableName, gvManipulateType, value));
                        }
                    }

                    desc = new BranchCommandDesc()
                    {
                        Conditions = conditions.ToArray(),
                        SpeakTexts = speakTexts.ToArray(),
                        GlobalVariableManipulates = gvManipulates.ToArray(),
                        BIsLineBackgroundVisiable = bisLineBackgroundVisiable,
                        JumpTarget = jumpTarget
                    };
                }
                catch(Exception e)
                {
                    desc = default;
                    return false;
                }

                return true;
            }
        }
        public static class BranchBackgroundCommand
        {
            public struct BranchBackgroundCommandDesc
            {
                public UInt64 BranchBackgroundResourceID;
                public string Option;
            }


            public static bool TryParseCommand(in string line, out BranchBackgroundCommandDesc desc)
            {
                if (ScenarioInterface.GetScenarioLineType(line) != ScenarioInterface.ScenarioLineType.BranchBackground)
                {
                    desc = default;
                    return false;
                }

                try
                {
                    string[] parts = line.Trim().Replace("?EF_Idle", string.Empty).Split(ScenarioTokenParser.RemoveEmptyEntriesChar, StringSplitOptions.RemoveEmptyEntries);

                    UInt64 id = (UInt64)int.Parse(parts[0].Split('_')[1]);
                    string option = parts.Length > 1 ? parts[1].Replace("?EF_", string.Empty) : string.Empty;

                    desc = new BranchBackgroundCommandDesc()
                    {
                        BranchBackgroundResourceID = id,
                        Option = option
                    };
                }
                catch
                {
                    desc = default;
                    return false;
                }

                return true;
            }
        }
        #endregion

        #region Jump
        public static class JumpCommand
        {
            public struct JumpCommandDesc
            {
                public (string RouteName, UInt64 ID) JumpTarget;
            }


            public static bool TryPaeseCommand(in string line, out JumpCommandDesc desc)
            {
                if (ScenarioInterface.GetScenarioLineType(line) != ScenarioInterface.ScenarioLineType.Jump)
                {
                    desc = default;
                    return false;
                }

                try
                {
                    var jumpTargetParts = line.Trim().Replace("JMP_", string.Empty).Split(RemoveUnderScoreEntriesChar, StringSplitOptions.RemoveEmptyEntries);
                    (string RouteName, UInt64 ID) jumpTarget = (jumpTargetParts[0], UInt64.Parse(jumpTargetParts[1]));

                    desc = new JumpCommandDesc()
                    {
                        JumpTarget = jumpTarget
                    };
                }
                catch
                {
                    desc = default;
                    return false;
                }

                return true;
            }
        }
        #endregion

        #region Audio
        public static class BGMCommand
        {
            public struct BGMCommandDesc
            {
                public UInt64 BGMResourceID;
                public string Option;
            }


            public static bool TryParseCommand(in string line, out BGMCommandDesc desc)
            {
                if (ScenarioInterface.GetScenarioLineType(line) != ScenarioInterface.ScenarioLineType.BGM)
                {
                    desc = default;
                    return false;
                }

                try
                {
                    string[] parts = line.Trim().Replace("?EF_Idle", string.Empty).Split(ScenarioTokenParser.RemoveEmptyEntriesChar, StringSplitOptions.RemoveEmptyEntries);

                    UInt64 id = (UInt64)int.Parse(parts[0].Split('_')[1]);
                    string option = parts.Length > 1 ? parts[1].Replace("?EF_", string.Empty) : string.Empty;

                    desc = new BGMCommandDesc()
                    {
                        BGMResourceID = id,
                        Option = option
                    };
                }
                catch
                {
                    desc = default;
                    return false;
                }

                return true;
            }
        }
        public static class SFXommand
        {
            public struct SFXCommandDesc
            {
                public UInt64 SFXResourceID;
                public string Option;
            }


            public static bool TryParseCommand(in string line, out SFXCommandDesc desc)
            {
                if (ScenarioInterface.GetScenarioLineType(line) != ScenarioInterface.ScenarioLineType.SFX)
                {
                    desc = default;
                    return false;
                }

                try
                {
                    string[] parts = line.Trim().Replace("?EF_Idle", string.Empty).Split(ScenarioTokenParser.RemoveEmptyEntriesChar, StringSplitOptions.RemoveEmptyEntries);

                    UInt64 id = (UInt64)int.Parse(parts[0].Split('_')[1]);
                    string option = parts.Length > 1 ? parts[1].Replace("?EF_", string.Empty) : string.Empty;

                    desc = new SFXCommandDesc()
                    {
                        SFXResourceID = id,
                        Option = option
                    };
                }
                catch
                {
                    desc = default;
                    return false;
                }

                return true;
            }
        }
        #endregion

        #region Prop Effect
        public static class PropEffectCommand
        {
            public struct PropEffectCommandDesc
            {
                public UInt64 PropBackgroundResourceID;
                public UInt64 PropItemResourceID;
                public string Option;
            }


            public static bool TryParseCommand(in string line, out PropEffectCommandDesc desc)
            {
                if (ScenarioInterface.GetScenarioLineType(line) != ScenarioInterface.ScenarioLineType.PropEffect)
                {
                    desc = default;
                    return false;
                }

                try
                {
                    string[] parts = line.Trim().Replace("?EF_Idle", string.Empty).Split(ScenarioTokenParser.RemoveEmptyEntriesChar, StringSplitOptions.RemoveEmptyEntries);

                    string[] idParts = parts[0].Split('_');
                    UInt64 backgroundId = (UInt64)int.Parse(idParts[1]);
                    UInt64 itemID = (UInt64)int.Parse(idParts[2]);
                    string option = parts.Length > 1 ? parts[1].Replace("?EF_", string.Empty) : string.Empty;

                    desc = new PropEffectCommandDesc()
                    {
                        PropBackgroundResourceID = backgroundId,
                        PropItemResourceID = itemID,
                        Option = option,
                    };
                }
                catch
                {
                    desc = default;
                    return false;
                }

                return true;
            }
        }
        public static class EndPropEffectCommand
        {
            public struct EndPropEffectCommandDesc
            {
                public string Option;
            }


            public static bool TryParseCommand(in string line, out EndPropEffectCommandDesc desc)
            {
                if (ScenarioInterface.GetScenarioLineType(line) != ScenarioInterface.ScenarioLineType.EndPropEffect)
                {
                    desc = default;
                    return false;
                }

                try
                {
                    string[] parts = line.Trim().Replace("?EF_Idle", string.Empty).Split(ScenarioTokenParser.RemoveEmptyEntriesChar, StringSplitOptions.RemoveEmptyEntries);

                    string option = parts.Length > 1 ? parts[1].Replace("?EF_", string.Empty) : string.Empty;

                    desc = new EndPropEffectCommandDesc()
                    {
                        Option = option,
                    };
                }
                catch
                {
                    desc = default;
                    return false;
                }

                return true;
            }
        }
        #endregion

        #region CG Effect
        public static class CGEffectCommand
        {
            public struct CGEffectCommandDesc
            {
                public UInt64 CGResourceID;
                public string Option;
            }


            public static bool TryParseCommand(in string line, out CGEffectCommandDesc desc)
            {
                if (ScenarioInterface.GetScenarioLineType(line) != ScenarioInterface.ScenarioLineType.CGEffect)
                {
                    desc = default;
                    return false;
                }

                try
                {
                    string[] parts = line.Trim().Replace("?EF_Idle", string.Empty).Split(ScenarioTokenParser.RemoveEmptyEntriesChar, StringSplitOptions.RemoveEmptyEntries);

                    UInt64 id = (UInt64)int.Parse(parts[0].Split('_')[1]);
                    string option = parts.Length > 1 ? parts[1].Replace("?EF_", string.Empty) : string.Empty;

                    desc = new CGEffectCommandDesc()
                    {
                        CGResourceID = id,
                        Option = option
                    };
                }
                catch
                {
                    desc = default;
                    return false;
                }

                return true;
            }
        }
        #endregion

        #region Camera Effect
        public static class CameraEffectCommand
        {
            public struct CameraEffectCommandDesc
            {

            }


            public static bool TryParseCommand(in string line, out CameraEffectCommandDesc desc)
            {
                throw new NotImplementedException();
            }
        }
        #endregion

        #region Custom Effect
        public static class CustomEffectCommand
        {
            public struct CustomEffectCommandDesc
            {
                public UInt64 CustomEffectResourceID;
                public ScenarioOption[] Options;
            }


            public static bool TryParseCommand(in string line, out CustomEffectCommandDesc desc)
            {
                if (ScenarioInterface.GetScenarioLineType(line) != ScenarioInterface.ScenarioLineType.CustomEffect)
                {
                    desc = default;
                    return false;
                }

                // CustomEF_[number], with any options after it
                string[] parts = line.Trim().Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                int separator = parts[0].IndexOf('_');
                UInt64 id;
                if (separator < 0 || !UInt64.TryParse(parts[0].Substring(separator + 1), out id))
                {
                    desc = default;
                    return false;
                }

                desc = new CustomEffectCommandDesc()
                {
                    CustomEffectResourceID = id,
                    Options = ScenarioOptionReader.ReadAll(line)
                };

                return true;
            }
        }
        #endregion

        #region Post Processing
        public static class PostProcessingCommand
        {
            public struct PostProcessingCommandDesc
            {

            }


            public static bool TryPaeseCommand(in string line, out PostProcessingCommandDesc desc)
            {
                throw new NotImplementedException();
            }
        }
        #endregion

        #region Global Variable Manipulate
        public static class GlobalVariableManipulateCommand
        {
            public enum GlobalVariableManipulateType
            {
                Plus,
                Minus,
                Set
            }
        }
        #endregion
    }
}