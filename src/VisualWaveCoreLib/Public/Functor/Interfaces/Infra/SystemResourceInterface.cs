using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace VisualWaveCoreLib
{
    public static class SystemResourceInterface
    {
        private enum SystemResourceFileType
        {
            None,

            GlobalVariable,
            LanguageIdentifier
        }


        private static string SystemResourceFilePath = string.Empty;
        private static int ProcessingLineIndex = 0;

        private static char[] RemoveEmptyEntriesChar = new char[] { ' ' };


        public static void ClearSystemResourceBuffer()
        {
            SystemResourceBuffer.Instance.ClearBuffer();
        }
        public static bool BIsSystemResourceLoaded()
        {
            return SystemResourceBuffer.Instance.BIsLoaded;
        }

        #region Extract System Resource Files
        public static void ExtractSystemResourceFiles(in string searchBasePath)
        {
            List<string> systemResourceFiles = FileExtractor.FindFileList(searchBasePath, ".vwsmr");
            if(systemResourceFiles.Count != 1)
            {
                throw VWParseExceptionHelper.PostFileSearchError(searchBasePath, ".vwsmr");
            }

            SystemResourceFilePath = systemResourceFiles[0];

            SystemResourceFileType curResourceType = SystemResourceFileType.None;
            string[] fileContent = File.ReadAllText(SystemResourceFilePath).Split(new char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
            for (int index = 0; index < fileContent.Length; index++)
            {
                ProcessingLineIndex = index + 1;

                string trimedLine = fileContent[index].Trim();
                if (string.IsNullOrEmpty(trimedLine) || (trimedLine.Length >= 2 && trimedLine.Substring(0, 2) == "//"))
                {
                    continue;
                }

                switch (trimedLine)
                {
                    case "#GlobalVariable":
                        curResourceType = SystemResourceFileType.GlobalVariable;
                        break;

                    case "#Language":
                        curResourceType = SystemResourceFileType.LanguageIdentifier;
                        break;

                    default:
                        switch (curResourceType)
                        {
                            case SystemResourceFileType.GlobalVariable:
                                try
                                {
                                    var globalVariableDesc = HandleGlobalVariableDesc(trimedLine);
                                    SystemResourceBuffer.Instance.AddGlobalVariable(globalVariableDesc);
                                }
                                catch
                                {
                                    throw VWParseExceptionHelper.PostLineParseError(trimedLine, SystemResourceFilePath, ProcessingLineIndex);
                                }
                                break;

                            case SystemResourceFileType.LanguageIdentifier:
                                try
                                {
                                    var languageIdentifierDesc = HandleLanguageIdentifierDesc(trimedLine);
                                    SystemResourceBuffer.Instance.AddLanguageIdentifier(languageIdentifierDesc);
                                }
                                catch
                                {
                                    throw VWParseExceptionHelper.PostLineParseError(trimedLine, SystemResourceFilePath, ProcessingLineIndex);
                                }
                                break;

                            default:
                                throw VWParseExceptionHelper.PostLineParseError(trimedLine, SystemResourceFilePath, ProcessingLineIndex);
                        }
                        break;
                }
            }

            SystemResourceFilePath = string.Empty;
            ProcessingLineIndex = 0;

            SystemResourceBuffer.Instance.BIsLoaded = true;
        }

        private static GlobalVariableDesc HandleGlobalVariableDesc(in string handleTarget)
        {
            string[] parts = handleTarget.Split(' ');

            string identifier = parts[0];

            GlobalVariableDesc.GlobalVariableType type = GlobalVariableDesc.GlobalVariableType.Integer;
            object initialValue = null;
            switch (parts[1])
            {
                case "!Type_Int":
                    type = GlobalVariableDesc.GlobalVariableType.Integer;
                    initialValue = int.Parse(parts[2].Replace("\"", ""));
                    break;

                case "!Type_RealNumber":
                    type = GlobalVariableDesc.GlobalVariableType.RealNumber;
                    initialValue = double.Parse(parts[2].Replace("\"", ""));
                    break;

                case "!Type_String":
                    type = GlobalVariableDesc.GlobalVariableType.String;
                    initialValue = parts[2].Replace("\"", "");
                    break;

                case "!Type_Bool":
                    type = GlobalVariableDesc.GlobalVariableType.Boolean;
                    initialValue = bool.Parse(parts[2].Replace("\"", ""));
                    break;

                default:
                    throw VWParseExceptionHelper.PostLineParseError(handleTarget, SystemResourceFilePath, ProcessingLineIndex);
            }

            return new GlobalVariableDesc()
            {
                Type = type,
                Identifier = identifier,
                Value = initialValue,
            };
        }
        private static LanguageIdentifierDesc HandleLanguageIdentifierDesc(in string handleTarget)
        {
            if(handleTarget.Substring(0, 2) != "LA")
            {
                throw VWParseExceptionHelper.PostLineParseError(handleTarget, SystemResourceFilePath, ProcessingLineIndex);
            }

            return new LanguageIdentifierDesc()
            {
                Identifier = handleTarget
            };
        }
        #endregion

        #region Get System Resource
        public static GlobalVariableDesc[] GetGlobalVariableDescs()
        {
            return SystemResourceBuffer.Instance.GlobalVariables;
        }
        public static LanguageIdentifierDesc[] GetLanguageIdentifierDescs()
        {
            return SystemResourceBuffer.Instance.Languages;
        }

        public static GlobalVariableDesc GetGlobalVariableDesc(in string identifier)
        {
            return SystemResourceBuffer.Instance.GetGlobalVariableDesc(identifier);
        }
        public static LanguageIdentifierDesc? GetLanguageIdentifierDesc(in string identifier)
        {
            return SystemResourceBuffer.Instance.GetLanguageIdentifierDesc(identifier);
        }
        #endregion

        #region Set System Resource
        public static void SetGlobalVariableValue(in string identifier, in string value)
        {
            SystemResourceBuffer.Instance.BSetGlobalVariableValue(identifier, value);
        }
        #endregion
    }
}