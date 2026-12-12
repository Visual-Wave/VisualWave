using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace VisualWaveCoreLib
{
    public static class ScenarioResourceInterface
    {
        private enum ScenarioResourceFileType
        {
            None,

            BG,
            CH,
            LineBG,
            BranchBG,

            BGM,
            SFX,

            PPEFBG,
            PPEFITEM,

            CGEF,
            CAMERAEF,
            CUSTOMEF,

            PRESET,

            POSTPROCESSING
        }

        private enum CharacterResourceSectionType
        {
            None,
            Basic,
            Name,
            Detail
        }


        private static string ScenarioResourceFilePath = string.Empty;
        private static int ProcessingLineIndex = 0;

        #region Support Extiontions
        public static readonly string[] SupportImageFileExtentions = new string[] { ".astc", ".dds", ".ktx", ".pvr", ".bmp", ".exr", ".gif", ".hdr", ".iff", ".jpeg", ".jpg", ".pct", ".pic", ".pict", ".png", ".psd", ".tga", ".tif", ".tiff", ".svg" };
        public static readonly string[] SupportVideoFileExtentions = new string[] { ".mov", ".wav", ".mp4" };
        public static readonly string[] SupportAudioFileExtentions = new string[] { ".aif", ".aiff", ".flac", ".it", ".mod", ".mp3", ".ogg", ".s3m", ".wav", ".xm", ".asf", ".avi", ".dv", ".m4v", ".mov", ".mp4", ".mpg", ".mpeg", ".ogv", ".vp8", ".webm", ".wmv" };
        public static readonly string[] SupportPrefabFileExtentions = new string[] { ".prefab" };
        #endregion

        private static readonly char[] RemoveEmptyEntriesChar = new char[] { ' ' };


        public static void ClearScenarioResourceBuffer()
        {
            ScenarioResourceBuffer.Instance.ClearBuffer();
        }
        public static bool BIsScenarioResourceLoaded()
        {
            return ScenarioResourceBuffer.Instance.BIsLoaded;
        }

        #region Extract Scenario Resource Files 
        public static void ExtractScenarioResourceFiles(in string searchBasePath)
        {
            List<string> systemResourceFiles = FileExtractor.FindFileList(searchBasePath, ".vwsor");
            if (systemResourceFiles.Count != 1)
            {
                throw VWParseExceptionHelper.PostFileSearchError(searchBasePath, ".vwsor");
            }

            ScenarioResourceFilePath = systemResourceFiles[0];

            ScenarioResourceFileType curResourceType = ScenarioResourceFileType.None;
            CharacterResourceSectionType curCharacterSectionType = CharacterResourceSectionType.None;

            string[] fileContent = File.ReadAllText(ScenarioResourceFilePath).Split(new char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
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
                    case "#BG":
                        curResourceType = ScenarioResourceFileType.BG;
                        break;

                    case "#CH":
                        curResourceType = ScenarioResourceFileType.CH;
                        break;

                    case "#LineBG":
                        curResourceType = ScenarioResourceFileType.LineBG;
                        break;

                    case "#BranchBG":
                        curResourceType = ScenarioResourceFileType.BranchBG;
                        break;

                    case "#BGM":
                        curResourceType = ScenarioResourceFileType.BGM;
                        break;

                    case "#SFX":
                        curResourceType = ScenarioResourceFileType.SFX;
                        break;

                    case "#PPEFBG":
                        curResourceType = ScenarioResourceFileType.PPEFBG;
                        break;

                    case "#PPEFITEM":
                        curResourceType = ScenarioResourceFileType.PPEFITEM;
                        break;

                    case "#CGEF":
                        curResourceType = ScenarioResourceFileType.CGEF;
                        break;

                    case "#CAMERAEF":
                        curResourceType = ScenarioResourceFileType.CAMERAEF;
                        break;

                    case "#CUSTOMEF":
                        curResourceType = ScenarioResourceFileType.CUSTOMEF;
                        break;

                    case "#PRESET":
                        curResourceType = ScenarioResourceFileType.PRESET;
                        break;

                    case "#POSTPROCESSING":
                        curResourceType = ScenarioResourceFileType.POSTPROCESSING;
                        break;

                    default:
                        switch (curResourceType)
                        {
                            case ScenarioResourceFileType.BG:
                                try
                                {
                                    var backgroundResourceDesc = HandleBackgroundResourceDesc(trimedLine);
                                    ScenarioResourceBuffer.Instance.AddBackgroundResource(backgroundResourceDesc);
                                }
                                catch
                                {
                                    throw VWParseExceptionHelper.PostLineParseError(trimedLine, ScenarioResourceFilePath, ProcessingLineIndex);
                                }
                                break;

                            case ScenarioResourceFileType.CH:
                                switch(trimedLine)
                                {
                                    case "##CH_BASIC":
                                        curCharacterSectionType = CharacterResourceSectionType.Basic;
                                        break;

                                    case "##CH_NAME":
                                        curCharacterSectionType = CharacterResourceSectionType.Name;
                                        break;

                                    case "##CH_DETAIL":
                                        curCharacterSectionType = CharacterResourceSectionType.Detail;
                                        break;

                                    default:
                                        switch(curCharacterSectionType)
                                        {
                                            case CharacterResourceSectionType.Basic:
                                                try
                                                {
                                                    var characterBasicResourceDesc = HandleCharacter_BasicResourceDesc(trimedLine);
                                                    ScenarioResourceBuffer.Instance.AddCharacterBasicResource(characterBasicResourceDesc);
                                                }
                                                catch
                                                {
                                                    throw VWParseExceptionHelper.PostLineParseError(trimedLine, ScenarioResourceFilePath, ProcessingLineIndex);
                                                }
                                                break;

                                            case CharacterResourceSectionType.Name:
                                                try
                                                {
                                                    var characterNameResourceDesc = HandleCharacter_NameResourceDesc(trimedLine);
                                                    ScenarioResourceBuffer.Instance.AddCharacterNameResource(characterNameResourceDesc);
                                                }
                                                catch
                                                {
                                                    throw VWParseExceptionHelper.PostLineParseError(trimedLine, ScenarioResourceFilePath, ProcessingLineIndex);
                                                }
                                                break;

                                            case CharacterResourceSectionType.Detail:
                                                try
                                                {
                                                    var characterDetailResourceDesc = HandleCharacter_DetailResourceDesc(trimedLine);
                                                    ScenarioResourceBuffer.Instance.AddCharacterDetailResource(characterDetailResourceDesc);
                                                }
                                                catch
                                                {
                                                    throw VWParseExceptionHelper.PostLineParseError(trimedLine, ScenarioResourceFilePath, ProcessingLineIndex);
                                                }
                                                break;

                                            default:
                                                throw VWParseExceptionHelper.PostLineParseError(trimedLine, ScenarioResourceFilePath, ProcessingLineIndex);
                                        }
                                        break;
                                }
                                break;

                            case ScenarioResourceFileType.LineBG:
                                try
                                {
                                    var lineBackgroundResourceDesc = HandleLineBackgroundResourceDesc(trimedLine);
                                    ScenarioResourceBuffer.Instance.AddLineBackgroundResource(lineBackgroundResourceDesc);
                                }
                                catch
                                {
                                    throw VWParseExceptionHelper.PostLineParseError(trimedLine, ScenarioResourceFilePath, ProcessingLineIndex);
                                }
                                break;

                            case ScenarioResourceFileType.BranchBG:
                                try
                                {
                                    var branchBackgroundResourceDesc = HandleBranchBackgroundResourceDesc(trimedLine);
                                    ScenarioResourceBuffer.Instance.AddBranchBackgroundResource(branchBackgroundResourceDesc);
                                }
                                catch
                                {
                                    throw VWParseExceptionHelper.PostLineParseError(trimedLine, ScenarioResourceFilePath, ProcessingLineIndex);
                                }
                                break;

                            case ScenarioResourceFileType.BGM:
                                try
                                {
                                    var bgmResourceDesc = HandleBGMResourceDesc(trimedLine);
                                    ScenarioResourceBuffer.Instance.AddBGMResource(bgmResourceDesc);
                                }
                                catch
                                {
                                    throw VWParseExceptionHelper.PostLineParseError(trimedLine, ScenarioResourceFilePath, ProcessingLineIndex);
                                }
                                break;

                            case ScenarioResourceFileType.SFX:
                                try
                                {
                                    var sFXResourceDesc = HandleSFXResourceDesc(trimedLine);
                                    ScenarioResourceBuffer.Instance.AddSFXResource(sFXResourceDesc);
                                }
                                catch
                                {
                                    throw VWParseExceptionHelper.PostLineParseError(trimedLine, ScenarioResourceFilePath, ProcessingLineIndex);
                                }
                                break;

                            case ScenarioResourceFileType.PPEFBG:
                                try
                                {
                                    var propBackgroundEffectResourceDesc = HandlePropBackgroundEffectResourceDesc(trimedLine);
                                    ScenarioResourceBuffer.Instance.AddPropBackgroundEffectResource(propBackgroundEffectResourceDesc);
                                }
                                catch
                                {
                                    throw VWParseExceptionHelper.PostLineParseError(trimedLine, ScenarioResourceFilePath, ProcessingLineIndex);
                                }
                                break;

                            case ScenarioResourceFileType.PPEFITEM:
                                try
                                {
                                    var propItemEffectResourceDesc = HandlePropItemEffectResourceDesc(trimedLine);
                                    ScenarioResourceBuffer.Instance.AddPropItemEffectResource(propItemEffectResourceDesc);
                                }
                                catch
                                {
                                    throw VWParseExceptionHelper.PostLineParseError(trimedLine, ScenarioResourceFilePath, ProcessingLineIndex);
                                }
                                break;

                            case ScenarioResourceFileType.CGEF:
                                try
                                {
                                    var cgEffectResourceDesc = HandleCGEffectResourceDesc(trimedLine);
                                    ScenarioResourceBuffer.Instance.AddCGEffectResource(cgEffectResourceDesc);
                                }
                                catch
                                {
                                    throw VWParseExceptionHelper.PostLineParseError(trimedLine, ScenarioResourceFilePath, ProcessingLineIndex);
                                }
                                break;

                            case ScenarioResourceFileType.CAMERAEF:
                                try
                                {
                                    var cameraEffectResourceDesc = HandleCameraEffectResourceDesc(trimedLine);
                                    ScenarioResourceBuffer.Instance.AddCameraEffectResource(cameraEffectResourceDesc);
                                }
                                catch
                                {
                                    throw VWParseExceptionHelper.PostLineParseError(trimedLine, ScenarioResourceFilePath, ProcessingLineIndex);
                                }
                                break;

                            case ScenarioResourceFileType.CUSTOMEF:
                                try
                                {
                                    var customEffectResourceDesc = HandleCustomEffectResourceDesc(trimedLine);
                                    ScenarioResourceBuffer.Instance.AddCustomEffectResource(customEffectResourceDesc);
                                }
                                catch
                                {
                                    throw VWParseExceptionHelper.PostLineParseError(trimedLine, ScenarioResourceFilePath, ProcessingLineIndex);
                                }
                                break;

                            case ScenarioResourceFileType.PRESET:
                                try
                                {
                                    var presetPointResourceDesc = HandlePresetPointResourceDesc(trimedLine);
                                    ScenarioResourceBuffer.Instance.AddPresetPointResource(presetPointResourceDesc);
                                }
                                catch
                                {
                                    throw VWParseExceptionHelper.PostLineParseError(trimedLine, ScenarioResourceFilePath, ProcessingLineIndex);
                                }
                                break;

                            case ScenarioResourceFileType.POSTPROCESSING:
                                try
                                {
                                    var postProcessingResourceDesc = HandlePostProcessingResourceDesc(trimedLine);
                                    ScenarioResourceBuffer.Instance.AddPostProcessingResource(postProcessingResourceDesc);
                                }
                                catch
                                {
                                    throw VWParseExceptionHelper.PostLineParseError(trimedLine, ScenarioResourceFilePath, ProcessingLineIndex);
                                }
                                break;

                            default:
                                throw VWParseExceptionHelper.PostLineParseError(trimedLine, ScenarioResourceFilePath, ProcessingLineIndex);
                        }
                        break;
                }
            }

            ScenarioResourceFilePath = string.Empty;
            ProcessingLineIndex = 0;

            ScenarioResourceBuffer.Instance.BIsLoaded = true;
        }

        private static BackgroundResourceDesc HandleBackgroundResourceDesc(in string handleTarget)
        {
            string[] parts = handleTarget.Split(RemoveEmptyEntriesChar, StringSplitOptions.RemoveEmptyEntries);

            int id = -1;
            if (!int.TryParse(parts[0], out id))
            {
                throw VWParseExceptionHelper.PostLineParseError(handleTarget, ScenarioResourceFilePath, ProcessingLineIndex);
            }

            string path = string.Empty;
            if (PathValidator.BIsValidFilePathFormat(parts[1], SupportImageFileExtentions)
                || PathValidator.BIsValidFilePathFormat(parts[1], SupportVideoFileExtentions))
            {
                path = parts[1];
            }
            else
            {
                throw VWParseExceptionHelper.PostLineParseError(handleTarget, ScenarioResourceFilePath, ProcessingLineIndex);
            }

            string alias = string.Empty;
            for (int index = 2; index < parts.Length; index++)
            {
                alias += parts[index];

                if (index != parts.Length - 1)
                {
                    alias += " ";
                }
            }

            return new BackgroundResourceDesc()
            {
                ID = (ulong)id,
                Path = path,
                Alias = alias
            };
        }
        private static CharacterBasicResourceDesc HandleCharacter_BasicResourceDesc(in string handleTarget)
        {
            string[] parts = handleTarget.Split(RemoveEmptyEntriesChar, StringSplitOptions.RemoveEmptyEntries);

            UInt64 id = (UInt64)int.Parse(parts[0]);
            UInt32 expression = (UInt32)int.Parse(parts[1]);

            string path = string.Empty;
            if (PathValidator.BIsValidFilePathFormat(parts[2], SupportImageFileExtentions)
                || PathValidator.BIsValidFilePathFormat(parts[2], SupportPrefabFileExtentions)
                || parts[2] == "None")
            {
                path = parts[2];
            }
            else
            {
                throw VWParseExceptionHelper.PostLineParseError(handleTarget, ScenarioResourceFilePath, ProcessingLineIndex);
            }

            string alias = string.Empty;
            for(int index = 3; index < parts.Length; index++)
            {
                alias += parts[index];

                if(index != parts.Length - 1)
                {
                    alias += " ";
                }
            }

            return new CharacterBasicResourceDesc()
            {
                ID= id,
                Expression = expression,
                Path = path,
                Alias = alias
            };
        }
        private static CharacterNameResourceDesc HandleCharacter_NameResourceDesc(in string handleTarget)
        {
            string[] parts = handleTarget.Split(RemoveEmptyEntriesChar, StringSplitOptions.RemoveEmptyEntries);

            UInt32 id = (UInt32)int.Parse(parts[0].Split('_')[1]);

            Dictionary<string, string> nameTable = new Dictionary<string, string>();
            for(int index = 1; index < parts.Length;)
            {
                if (parts[index].Substring(0, 3) == "!LA")
                {
                    string languageGV = parts[index].Substring(1);
                    string languageName = string.Empty;
                    for (int nameIndex = index + 1; nameIndex < parts.Length; nameIndex++)
                    {
                        languageName += parts[nameIndex];
                        if (nameIndex != parts.Length - 1)
                        {
                            languageName += " ";
                        }
                    }
                    languageName = languageName.Replace("\"", "");

                    if (!nameTable.ContainsKey(languageGV))
                    {
                        nameTable.Add(languageGV, languageName);
                    }
                    else
                    {
                        throw VWParseExceptionHelper.PostLineParseError(handleTarget, ScenarioResourceFilePath, ProcessingLineIndex);
                    }
                }

                index += 2;
            }

            if(nameTable.Count == 0)
            {
                throw VWParseExceptionHelper.PostLineParseError(handleTarget, ScenarioResourceFilePath, ProcessingLineIndex);
            }

            return new CharacterNameResourceDesc()
            {
                ID = id,

                NameTable = nameTable
            };
        }
        private static CharacterDetailResourceDesc HandleCharacter_DetailResourceDesc(in string handleTarget)
        {
            string[] parts = handleTarget.Split(RemoveEmptyEntriesChar, StringSplitOptions.RemoveEmptyEntries);

            string imageSizes = parts[1].Replace("(", "");
            imageSizes = imageSizes.Replace(")", "");

            string[] imageSizeParts = imageSizes.Split('/');

            return new CharacterDetailResourceDesc()
            {
                PresetIndex = (UInt32)int.Parse(parts[0].Split('_')[1]),

                ImageSize_X = double.Parse(imageSizeParts[0]),
                ImageSize_Y = double.Parse(imageSizeParts[1]),
            };
        }
        private static LineBackgroundResourceDesc HandleLineBackgroundResourceDesc(in string handleTarget)
        {
            string[] parts = handleTarget.Split(RemoveEmptyEntriesChar, StringSplitOptions.RemoveEmptyEntries);

            int id = -1;
            if (!int.TryParse(parts[0], out id))
            {
                throw VWParseExceptionHelper.PostLineParseError(handleTarget, ScenarioResourceFilePath, ProcessingLineIndex);
            }

            string path = string.Empty;
            if (PathValidator.BIsValidFilePathFormat(parts[1], SupportPrefabFileExtentions))
            {
                path = parts[1];
            }
            else
            {
                throw VWParseExceptionHelper.PostLineParseError(handleTarget, ScenarioResourceFilePath, ProcessingLineIndex);
            }

            string alias = string.Empty;
            for (int index = 2; index < parts.Length; index++)
            {
                alias += parts[index];

                if (index != parts.Length - 1)
                {
                    alias += " ";
                }
            }

            return new LineBackgroundResourceDesc()
            {
                ID = (ulong)id,
                Path = path,
                Alias = alias
            };
        }
        private static BranchBackgroundResourceDesc HandleBranchBackgroundResourceDesc(in string handleTarget)
        {
            string[] parts = handleTarget.Split(RemoveEmptyEntriesChar, StringSplitOptions.RemoveEmptyEntries);

            int id = -1;
            if (!int.TryParse(parts[0], out id))
            {
                throw VWParseExceptionHelper.PostLineParseError(handleTarget, ScenarioResourceFilePath, ProcessingLineIndex);
            }

            string path = string.Empty;
            if (PathValidator.BIsValidFilePathFormat(parts[1], SupportPrefabFileExtentions))
            {
                path = parts[1];
            }
            else
            {
                throw VWParseExceptionHelper.PostLineParseError(handleTarget, ScenarioResourceFilePath, ProcessingLineIndex);
            }

            string alias = string.Empty;
            for (int index = 2; index < parts.Length; index++)
            {
                alias += parts[index];

                if (index != parts.Length - 1)
                {
                    alias += " ";
                }
            }

            return new BranchBackgroundResourceDesc()
            {
                ID = (ulong)id,
                Path = path,
                Alias = alias
            };
        }

        private static BGMResourceDesc HandleBGMResourceDesc(in string handleTarget)
        {
            string[] parts = handleTarget.Split(RemoveEmptyEntriesChar, StringSplitOptions.RemoveEmptyEntries);

            int id = -1;
            if (!int.TryParse(parts[0], out id))
            {
                throw VWParseExceptionHelper.PostLineParseError(handleTarget, ScenarioResourceFilePath, ProcessingLineIndex);
            }

            string path = string.Empty;
            if (PathValidator.BIsValidFilePathFormat(parts[1], SupportAudioFileExtentions))
            {
                path = parts[1];
            }
            else
            {
                throw VWParseExceptionHelper.PostLineParseError(handleTarget, ScenarioResourceFilePath, ProcessingLineIndex);
            }

            string alias = string.Empty;
            for (int index = 2; index < parts.Length; index++)
            {
                alias += parts[index];

                if (index != parts.Length - 1)
                {
                    alias += " ";
                }
            }

            return new BGMResourceDesc()
            {
                ID = (ulong)id,
                Path = path,
                Alias = alias
            };
        }
        private static SFXResourceDesc HandleSFXResourceDesc(in string handleTarget)
        {
            string[] parts = handleTarget.Split(RemoveEmptyEntriesChar, StringSplitOptions.RemoveEmptyEntries);

            int id = -1;
            if (!int.TryParse(parts[0], out id))
            {
                throw VWParseExceptionHelper.PostLineParseError(handleTarget, ScenarioResourceFilePath, ProcessingLineIndex);
            }

            string path = string.Empty;
            if (PathValidator.BIsValidFilePathFormat(parts[1], SupportAudioFileExtentions))
            {
                path = parts[1];
            }
            else
            {
                throw VWParseExceptionHelper.PostLineParseError(handleTarget, ScenarioResourceFilePath, ProcessingLineIndex);
            }

            string alias = string.Empty;
            for (int index = 2; index < parts.Length; index++)
            {
                alias += parts[index];

                if (index != parts.Length - 1)
                {
                    alias += " ";
                }
            }

            return new SFXResourceDesc()
            {
                ID = (ulong)id,
                Path = path,
                Alias = alias
            };
        }

        private static PropBackgroundEffectResourceDesc HandlePropBackgroundEffectResourceDesc(in string handleTarget)
        {
            string[] parts = handleTarget.Split(RemoveEmptyEntriesChar, StringSplitOptions.RemoveEmptyEntries);

            int id = -1;
            if (!int.TryParse(parts[0], out id))
            {
                throw VWParseExceptionHelper.PostLineParseError(handleTarget, ScenarioResourceFilePath, ProcessingLineIndex);
            }

            string path = string.Empty;
            if (PathValidator.BIsValidFilePathFormat(parts[1], SupportImageFileExtentions))
            {
                path = parts[1];
            }
            else
            {
                throw VWParseExceptionHelper.PostLineParseError(handleTarget, ScenarioResourceFilePath, ProcessingLineIndex);
            }

            string alias = string.Empty;
            for (int index = 2; index < parts.Length; index++)
            {
                alias += parts[index];

                if (index != parts.Length - 1)
                {
                    alias += " ";
                }
            }

            return new PropBackgroundEffectResourceDesc()
            {
                ID = (ulong)id,
                Path = path,
                Alias = alias
            };
        }
        private static PropItemEffectResourceDesc HandlePropItemEffectResourceDesc(in string handleTarget)
        {
            string[] parts = handleTarget.Split(RemoveEmptyEntriesChar, StringSplitOptions.RemoveEmptyEntries);

            int id = -1;
            if (!int.TryParse(parts[0], out id))
            {
                throw VWParseExceptionHelper.PostLineParseError(handleTarget, ScenarioResourceFilePath, ProcessingLineIndex);
            }

            string path = string.Empty;
            if (PathValidator.BIsValidFilePathFormat(parts[1], SupportImageFileExtentions))
            {
                path = parts[1];
            }
            else
            {
                throw VWParseExceptionHelper.PostLineParseError(handleTarget, ScenarioResourceFilePath, ProcessingLineIndex);
            }

            string alias = string.Empty;
            for (int index = 2; index < parts.Length; index++)
            {
                alias += parts[index];

                if (index != parts.Length - 1)
                {
                    alias += " ";
                }
            }

            return new PropItemEffectResourceDesc()
            {
                ID = (ulong)id,
                Path = path,
                Alias = alias
            };
        }

        private static CGEffectResourceDesc HandleCGEffectResourceDesc(in string handleTarget)
        {
            string[] parts = handleTarget.Split(RemoveEmptyEntriesChar, StringSplitOptions.RemoveEmptyEntries);

            int id = -1;
            if (!int.TryParse(parts[0], out id))
            {
                throw VWParseExceptionHelper.PostLineParseError(handleTarget, ScenarioResourceFilePath, ProcessingLineIndex);
            }

            string path = string.Empty;
            if (PathValidator.BIsValidFilePathFormat(parts[1], SupportImageFileExtentions)
                || PathValidator.BIsValidFilePathFormat(parts[1], SupportVideoFileExtentions))
            {
                path = parts[1];
            }
            else
            {
                throw VWParseExceptionHelper.PostLineParseError(handleTarget, ScenarioResourceFilePath, ProcessingLineIndex);
            }

            string alias = string.Empty;
            for (int index = 2; index < parts.Length; index++)
            {
                alias += parts[index];

                if (index != parts.Length - 1)
                {
                    alias += " ";
                }
            }

            return new CGEffectResourceDesc()
            {
                ID = (ulong)id,
                Path = path,
                Alias = alias
            };
        }
        private static CameraEffectResourceDesc HandleCameraEffectResourceDesc(in string handleTarget)
        {
            string[] parts = handleTarget.Split(RemoveEmptyEntriesChar, StringSplitOptions.RemoveEmptyEntries);

            int id = -1;
            if (!int.TryParse(parts[0], out id))
            {
                throw VWParseExceptionHelper.PostLineParseError(handleTarget, ScenarioResourceFilePath, ProcessingLineIndex);
            }

            string path = string.Empty;
            if (PathValidator.BIsValidFilePathFormat(parts[1], SupportPrefabFileExtentions))
            {
                path = parts[1];
            }
            else
            {
                throw VWParseExceptionHelper.PostLineParseError(handleTarget, ScenarioResourceFilePath, ProcessingLineIndex);
            }

            string alias = string.Empty;
            for (int index = 2; index < parts.Length; index++)
            {
                alias += parts[index];

                if (index != parts.Length - 1)
                {
                    alias += " ";
                }
            }

            return new CameraEffectResourceDesc()
            {
                ID = (ulong)id,
                Path = path,
                Alias = alias
            };
        }
        private static CustomEffectResourceDesc HandleCustomEffectResourceDesc(in string handleTarget)
        {
            string[] parts = handleTarget.Split(RemoveEmptyEntriesChar, StringSplitOptions.RemoveEmptyEntries);

            int id = -1;
            if (!int.TryParse(parts[0], out id))
            {
                throw VWParseExceptionHelper.PostLineParseError(handleTarget, ScenarioResourceFilePath, ProcessingLineIndex);
            }

            string path = string.Empty;
            if (PathValidator.BIsValidFilePathFormat(parts[1], SupportPrefabFileExtentions))
            {
                path = parts[1];
            }
            else
            {
                throw VWParseExceptionHelper.PostLineParseError(handleTarget, ScenarioResourceFilePath, ProcessingLineIndex);
            }

            string alias = string.Empty;
            for (int index = 2; index < parts.Length; index++)
            {
                alias += parts[index];

                if (index != parts.Length - 1)
                {
                    alias += " ";
                }
            }

            return new CustomEffectResourceDesc()
            {
                ID = (ulong)id,
                Path = path,
                Alias = alias
            };
        }

        private static PresetPointResourceDesc HandlePresetPointResourceDesc(in string handleTarget)
        {
            string[] parts = handleTarget.Split(RemoveEmptyEntriesChar, StringSplitOptions.RemoveEmptyEntries);

            int id = -1;
            if (!int.TryParse(parts[0], out id))
            {
                throw VWParseExceptionHelper.PostLineParseError(handleTarget, ScenarioResourceFilePath, ProcessingLineIndex);
            }

            string presetPoses = parts[1].Replace("(", "");
            presetPoses = presetPoses.Replace(")", "");

            string[] presetPosParts = presetPoses.Split('/');

            return new PresetPointResourceDesc()
            {
                ID = (UInt64)id,

                PresetPos_X = double.Parse(presetPosParts[0]),
                PresetPos_Y = double.Parse(presetPosParts[1]),
                PresetPos_Z = double.Parse(presetPosParts[2])
            };
        }

        private static PostProcessingResourceDesc HandlePostProcessingResourceDesc(in string handleTarget)
        {
            string[] parts = handleTarget.Split(RemoveEmptyEntriesChar, StringSplitOptions.RemoveEmptyEntries);

            int id = -1;
            if (!int.TryParse(parts[0], out id))
            {
                throw VWParseExceptionHelper.PostLineParseError(handleTarget, ScenarioResourceFilePath, ProcessingLineIndex);
            }

            string path = string.Empty;
            if (PathValidator.BIsValidFilePathFormat(parts[1], SupportPrefabFileExtentions))
            {
                path = parts[1];
            }
            else
            {
                throw VWParseExceptionHelper.PostLineParseError(handleTarget, ScenarioResourceFilePath, ProcessingLineIndex);
            }

            string alias = string.Empty;
            for (int index = 2; index < parts.Length; index++)
            {
                alias += parts[index];

                if (index != parts.Length - 1)
                {
                    alias += " ";
                }
            }

            return new PostProcessingResourceDesc()
            {
                ID = (ulong)id,
                Path = path,
                Alias = alias
            };
        }
        #endregion

        #region Get Resource Desc
        public static BackgroundResourceDesc GetBackgroundResourceDesc(in UInt64 id)
        {
            return ScenarioResourceBuffer.Instance.GetBackgroundResourceDesc(id);
        }

        public static CharacterBasicResourceDesc GetCharacterBasicResourceDesc(in (UInt64 CharacteerID, UInt32 Expression) id)
        {
            return ScenarioResourceBuffer.Instance.GetCharacterBasicResourceDesc(id);
        }
        public static CharacterNameResourceDesc GetCharacterNameResourceDesc(in UInt64 id)
        {
            return ScenarioResourceBuffer.Instance.GetCharacterNameResourceDesc(id);
        }
        public static CharacterDetailResourceDesc GetCharacterDetailResourceDesc(in UInt32 id)
        {
            return ScenarioResourceBuffer.Instance.GetCharacterDetailResourceDesc(id);
        }

        public static LineBackgroundResourceDesc GetLineBackgroundResourceDesc(in UInt64 id)
        {
            return ScenarioResourceBuffer.Instance.GetLineBackgroundResourceDesc(id);
        }
        public static BranchBackgroundResourceDesc GetBranchBackgroundResourceDesc(in UInt64 id)
        {
            return ScenarioResourceBuffer.Instance.GetBranchBackgroundResourceDesc(id);
        }

        public static BGMResourceDesc GetBGMResourceDesc(in UInt64 id)
        {
            return ScenarioResourceBuffer.Instance.GetBGMResourceDesc(id);
        }
        public static SFXResourceDesc GetSFXResourceDesc(in UInt64 id)
        {
            return ScenarioResourceBuffer.Instance.GetSFXResourceDesc(id);
        }

        public static PropBackgroundEffectResourceDesc GetPropBackgroundEffectResourceDesc(in UInt64 id)
        {
            return ScenarioResourceBuffer.Instance.GetPropBackgroundEffectResourceDesc(id);
        }
        public static PropItemEffectResourceDesc GetPropItemEffectResourceDesc(in UInt64 id)
        {
            return ScenarioResourceBuffer.Instance.GetPropItemEffectResourceDesc(id);
        }
        public static CGEffectResourceDesc GetCGEffectResourceDesc(in UInt64 id)
        {
            return ScenarioResourceBuffer.Instance.GetCGEffectResourceDesc(id);
        }
        public static CameraEffectResourceDesc GetCameraEffectResourceDesc(in UInt64 id)
        {
            return ScenarioResourceBuffer.Instance.GetCameraEffectResourceDesc(id);
        }
        public static CustomEffectResourceDesc GetCustomEffectResourceDesc(in UInt64 id)
        {
            return ScenarioResourceBuffer.Instance.GetCustomEffectResourceDesc(id);
        }

        public static PresetPointResourceDesc GetPresetPointResourceDesc(in UInt64 id)
        {
            return ScenarioResourceBuffer.Instance.GetPresetPointResourceDesc(id);
        }

        public static PostProcessingResourceDesc GetPostProcessingResourceDesc(in UInt64 id)
        {
            return ScenarioResourceBuffer.Instance.GetPostProcessingResourceDesc(id);
        }
        #endregion
    }
}