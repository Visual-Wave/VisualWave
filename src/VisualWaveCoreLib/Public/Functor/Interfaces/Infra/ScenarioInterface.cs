using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;


namespace VisualWaveCoreLib
{
    public static class ScenarioInterface
    {
        public enum ScenarioLineType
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

            GlobalVariableManipulate
        }


        private static int ProcessingLineIndex = 0;

        private static char[] RemoveEmptyEntriesChar = new char[] { ' ' };


        public static void ClearScenarioBuffer()
        {
            ScenarioBuffer.Instance.ClearBuffer();
        }
        public static bool BIsScenarioLoaded()
        {
            return ScenarioBuffer.Instance.BIsLoaded;
        }

        public static void ExtractScenarioScenarioFiles(in string searchBasePath)
        {
            List<string> scenarioFiles = FileExtractor.FindFileList(searchBasePath, ".vwso");
            for (int scenarioFileIndex = 0; scenarioFileIndex < scenarioFiles.Count; scenarioFileIndex++)
            {
                string[] fileContent = File.ReadAllText(scenarioFiles[scenarioFileIndex]).Split(new char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);

                string routeName = string.Empty;
                int id = -1;
                for (int index = 0; index < fileContent.Length; index++)
                {
                    ProcessingLineIndex = index + 1;

                    string trimedLine = fileContent[index].Trim();
                    if (string.IsNullOrEmpty(trimedLine) || (trimedLine.Length >= 2 && trimedLine.Substring(0, 2) == "//"))
                    {
                        continue;
                    }

                    if (GetScenarioLineType(trimedLine) == ScenarioLineType.SceneStart)
                    {
                        string[] parts = trimedLine.Replace("SS#", "").Split('_');
                        routeName = parts[0];
                        id = int.Parse(parts[1]);

                        // Each scene gets only its own lines, so line indexes count from its SS# line even when
                        // one file holds several scenes.
                        int end = index + 1;
                        while (end < fileContent.Length && GetScenarioLineType(fileContent[end]) != ScenarioLineType.SceneStart)
                        {
                            end++;
                        }
                        string[] sceneContent = new string[end - index];
                        Array.Copy(fileContent, index, sceneContent, 0, sceneContent.Length);

                        ScenarioBuffer.Instance.AddScene(new ScenarioScene()
                        {
                            ID = (UInt64)id,
                            RouteName = routeName,
                            Lines = sceneContent
                        });
                    }
                }
            }

            ScenarioBuffer.Instance.BIsLoaded = true;
        }
        public static List<string> ExamineFailedScenarioFiles(in string searchBasePath)
        {
            List<string> failedScenarioFiles = new List<string>();

            var sceneIDs = ScenarioBuffer.Instance.SceneIDs;

            throw new NotImplementedException();

            return failedScenarioFiles;
        }

        public static (string, UInt64)[] GetScenarioIDs()
        {
            return ScenarioBuffer.Instance.SceneIDs;
        }

        public static ScenarioLineType GetScenarioLineType(in string line)
        {
            try
            {
                string trimStr = line.Trim();

                if (trimStr.StartsWith("PostProcess"))
                {
                    return ScenarioLineType.PostProcessing;
                }
                else if (trimStr.StartsWith("DenialSkip"))
                {
                    return ScenarioLineType.DenialSkip;
                }
                else if (trimStr.StartsWith("CameraEF"))
                {
                    return ScenarioLineType.CameraEffect;
                }
                else if (trimStr.StartsWith("CustomEF"))
                {
                    return ScenarioLineType.CustomEffect;
                }
                else if (trimStr.StartsWith("LineBG"))
                {
                    return ScenarioLineType.LineBackground;
                }
                else if (trimStr.StartsWith("BCHBG"))
                {
                    return ScenarioLineType.BranchBackground;
                }
                else if (trimStr.StartsWith("DPPEF"))
                {
                    return ScenarioLineType.EndPropEffect;
                }
                else if (trimStr.StartsWith("Line"))
                {
                    return ScenarioLineType.Line;
                }
                else if (trimStr.StartsWith("PPEF"))
                {
                    return ScenarioLineType.PropEffect;
                }
                else if (trimStr.StartsWith("BCH"))
                {
                    return ScenarioLineType.Branch;
                }
                else if (trimStr.StartsWith("JMP"))
                {
                    return ScenarioLineType.Jump;
                }
                else if (trimStr.StartsWith("BGM"))
                {
                    return ScenarioLineType.BGM;
                }
                else if (trimStr.StartsWith("SFX"))
                {
                    return ScenarioLineType.SFX;
                }
                else if (trimStr.StartsWith("DCH"))
                {
                    return ScenarioLineType.DeleteCharacter;
                }
                else if (trimStr.StartsWith("!GV"))
                {
                    return ScenarioLineType.GlobalVariableManipulate;
                }
                else if (trimStr.StartsWith("SS"))
                {
                    return ScenarioLineType.SceneStart;
                }
                else if (trimStr.StartsWith("ES"))
                {
                    return ScenarioLineType.SceneEnd;
                }
                else if (trimStr.StartsWith("CG"))
                {
                    return ScenarioLineType.CGEffect;
                }
                else if (trimStr.StartsWith("CH"))
                {
                    return ScenarioLineType.Character;
                }
                else if (trimStr.StartsWith("BG"))
                {
                    return ScenarioLineType.Background;
                }
            }
            catch
            {
                return ScenarioLineType.None;
            }

            return ScenarioLineType.None;
        }

        public static bool GetLine(in (string, UInt64) sceneID, in int lineIndex, out string line)
        {
            try
            {
                var scene = ScenarioBuffer.Instance[sceneID];

                int rawIndex = 0;
                int curLineIndex = 0;
                for (rawIndex = 0; rawIndex < scene.Lines.Length; rawIndex++)
                {
                    if (lineIndex == curLineIndex)
                    {
                        while (true)
                        {
                            ScenarioLineType curLineType = GetScenarioLineType(scene.Lines[rawIndex]);
                            if (curLineType != ScenarioLineType.None
                                && !char.IsWhiteSpace(scene.Lines[rawIndex][0]))
                            {
                                break;
                            }

                            rawIndex++;
                        }

                        break;
                    }

                    switch (GetScenarioLineType(scene.Lines[rawIndex]))
                    {
                        case ScenarioLineType.None: break;

                        default:
                            if (!char.IsWhiteSpace(scene.Lines[rawIndex][0]))
                            {
                                curLineIndex++;
                            }
                            break;
                    }
                }

                switch (GetScenarioLineType(scene.Lines[rawIndex]))
                {
                    case ScenarioLineType.Line:
                        {
                            if (scene.Lines[rawIndex].Contains("Line:"))
                            {
                                string header = "Line";
                                List<string> option = new List<string>();
                                List<string> indivisualLines = new List<string>();
                                while (true)
                                {
                                    rawIndex++;
                                    if (GetScenarioLineType(scene.Lines[rawIndex]) != ScenarioLineType.None)
                                    {
                                        break;
                                    }

                                    try
                                    {
                                        string trimStr = scene.Lines[rawIndex].Trim();
                                        if (trimStr[0] == '?')
                                        {
                                            option.Add(trimStr);
                                        }
                                        else if (trimStr[0] == '!')
                                        {
                                            indivisualLines.Add(trimStr);
                                        }
                                        else
                                        {
                                            header += $"_{int.Parse(trimStr)}";
                                        }
                                    }
                                    catch
                                    {
                                        break;
                                    }
                                }

                                string result = header;
                                for (int index = 0; index < option.Count; index++)
                                {
                                    result += $" {option[index]}";
                                }
                                for (int index = 0; index < indivisualLines.Count; index++)
                                {
                                    result += $" {indivisualLines[index]}";
                                }

                                line = result;
                            }
                            else
                            {
                                line = scene.Lines[rawIndex];
                            }
                        }
                        break;

                    case ScenarioLineType.Branch:
                        {
                            if (scene.Lines[rawIndex].Contains("BCH:"))
                            {
                                string header = "BCH";
                                List<string> option = new List<string>();
                                List<string> indivisualLines = new List<string>();
                                while (true)
                                {
                                    rawIndex++;
                                    var curLineType = GetScenarioLineType(scene.Lines[rawIndex]);
                                    if (curLineType != ScenarioLineType.None
                                        && !(curLineType == ScenarioLineType.GlobalVariableManipulate && char.IsWhiteSpace(scene.Lines[rawIndex][0])))
                                    {
                                        break;
                                    }

                                    try
                                    {
                                        string trimStr = scene.Lines[rawIndex].Trim();
                                        if (trimStr[0] == '?')
                                        {
                                            option.Add(trimStr);
                                        }
                                        else if (trimStr[0] == '!')
                                        {
                                            indivisualLines.Add(trimStr);
                                        }
                                    }
                                    catch
                                    {
                                        break;
                                    }
                                }

                                string result = header;
                                for (int index = 0; index < option.Count; index++)
                                {
                                    result += $" {option[index]}";
                                }
                                for (int index = 0; index < indivisualLines.Count; index++)
                                {
                                    result += $" {indivisualLines[index]}";
                                }

                                line = result;
                            }
                            else
                            {
                                line = scene.Lines[rawIndex];
                            }
                        }
                        break;

                    default:
                        line = scene.Lines[rawIndex];
                        break;
                }
            }
            catch
            {
                line = string.Empty;
                return false;
            }

            return true;
        }
        public static int GetSceneLength(in (string, UInt64) sceneID)
        {
            try
            {
                return ScenarioBuffer.Instance[sceneID].Lines.Length;
            }
            catch
            {
                return -1;
            }
        }
    }
}