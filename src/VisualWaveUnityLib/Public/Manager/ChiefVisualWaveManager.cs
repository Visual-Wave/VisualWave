using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

using UnityEngine;
using UnityEngine.Events;

using CommonUtilLib.ThreadSafe;

using VisualWaveCoreLib;


namespace VisualWaveUnityLib
{
    public sealed class ChiefVisualWaveManager : SingleTonForGameObject<ChiefVisualWaveManager>
    {
        [Serializable] public struct JumpEvent
        {
            public UnityEvent OnJumpOccurred_From;
            public UnityEvent OnJumpOccurred_To;
        }
        [Serializable] public struct DenialSkipEvent
        {
            public UnityEvent OnDenialSkipOccurred;
        }


        [Header("Visual Wave Files Directory Path")]
        [SerializeField] private string m_visualWaveDirectoryPath = "VisualWaveScript";

        [Header(nameof(VisualWaveScreenControl))]
        private VisualWaveScreenControl m_screenControl;

        //[Header(nameof(RawDataPathTable))]
        //[SerializeField] private RawDataPathTable m_rawDataPathTable;

        [Header("Last Rendered Scenario Info")]
        private (string RouteName, UInt64 ID)? m_lastRenderedScenarioID = null;
        private int m_lastRenderedScenarioLineIndex = 0;

        [Header("Play State")]
        private (string, UInt64)[] m_sceneIDs = null;

        //private (string RouteName, UInt64 ID)? m_curSceneID = null;
        //private int m_curLineIndex = 0;

        [Header(nameof(JumpEvent))]
        [SerializeField] private JumpEvent m_jumpEvent;

        [Header(nameof(DenialSkipEvent))]
        [SerializeField] private DenialSkipEvent m_denialSkipEvent;

        [Header("Reach Scenario End Event")]
        [SerializeField] private UnityEvent m_onReachScenarioEnd;


        public void Awake()
        {
            SetInstance(this);

            m_screenControl = FindAnyObjectByType(typeof(VisualWaveScreenControl)) as VisualWaveScreenControl;

            //SaveDataInterface.SetRawDataPath(Path.Combine(Application.streamingAssetsPath, m_rawDataPathTable.SaveDataPath));
            //SettingDataInterface.SetRawDataPath(Path.Combine(Application.streamingAssetsPath, m_rawDataPathTable.SettingDataPath));
        }
        public void OnEnable()
        {
            ClearVisualWaveBuffers();
            ExtractVisualWaveScripts();

            m_sceneIDs = ScenarioInterface.GetScenarioIDs();
        }

        public (string RouteName, UInt64 ID)? LastRenderedScenarioID
        {
            get
            {
                return m_lastRenderedScenarioID;
            }
        }
        public int LastRenderedScenarioLineIndex
        {
            get
            {
                return m_lastRenderedScenarioLineIndex;
            }
        }

        public VisualWaveScreenControl ScreenControl
        {
            get
            {
                return m_screenControl;
            }
        }

        public JumpEvent OnJumpOccurred
        {
            get
            {
                return m_jumpEvent;
            }
        }
        public DenialSkipEvent OnDenialSkipOccurred
        {
            get
            {
                return m_denialSkipEvent;
            }
        }

        internal HandlerPrefabPathTable HandlerPathTable
        {
            get
            {
                return m_screenControl.HandlerPathTable;
            }
        }

        #region Extract & Examine Visual Wave Scripts
        public void ExtractVisualWaveScripts()
        {
            string visualWaveDirectoryPath = GetVisualWaveDirectoryPath();

            if (!SystemResourceInterface.BIsSystemResourceLoaded())
            {
                try
                {
                    SystemResourceInterface.ExtractSystemResourceFiles(visualWaveDirectoryPath);
                }
                catch (Exception ex)
                {
                    Debug.LogError(ex.Message);
                }
            }
            else
            {
                Debug.LogWarning("System resource buffer is already loaded");
            }

            if (!ScenarioResourceInterface.BIsScenarioResourceLoaded())
            {
                try
                {
                    ScenarioResourceInterface.ExtractScenarioResourceFiles(visualWaveDirectoryPath);
                }
                catch (Exception ex)
                {
                    Debug.LogError(ex.Message);
                }
            }
            else
            {
                Debug.LogWarning("Scenario resource buffer is already loaded");
            }

            if (!ScenarioInterface.BIsScenarioLoaded())
            {
                try
                {
                    ScenarioInterface.ExtractScenarioScenarioFiles(visualWaveDirectoryPath);
                }
                catch (Exception ex)
                {
                    Debug.LogError(ex.Message);
                }
            }
            else
            {
                Debug.LogWarning("Scenario buffer is already loaded");
            }
        }
        public void ClearVisualWaveBuffers()
        {
            SystemResourceInterface.ClearSystemResourceBuffer();
            ScenarioResourceInterface.ClearScenarioResourceBuffer();
            ScenarioInterface.ClearScenarioBuffer();
        }

        public bool ExamineVisualWaveScripts()
        {
            try
            {
                var failedScenarioFiles = ScenarioInterface.ExamineFailedScenarioFiles(m_visualWaveDirectoryPath);
                if (failedScenarioFiles.Count != 0)
                {
                    foreach (var failedScenarioFile in failedScenarioFiles)
                    {
                        Debug.LogError($"Failed {failedScenarioFile}");
                    }
                    return false;
                }
            }
            catch (Exception ex)
            {
                Debug.LogError(ex.Message);
                return false;
            }

            return true;
        }
        #endregion

        #region Manage Play State
        public void JumpPlayState(in (string RouteName, UInt64 ID) sceneID, in int lineIndex, in bool bisResetScreen = false)
        {
            if (!m_sceneIDs.Contains(sceneID)
                || ScenarioInterface.GetSceneLength(sceneID) == -1)
            {
                VWRuntimeExceptionHelper.PostJumpError(sceneID, lineIndex);
            }

            m_lastRenderedScenarioID = sceneID;
            m_lastRenderedScenarioLineIndex = lineIndex;

            RenderVisualWaveScenarioLine(m_lastRenderedScenarioID.Value, m_lastRenderedScenarioLineIndex, bisResetScreen);
        }
        #endregion

        #region Render *.veso Line
        public void RenderVisualWaveScenarioLine(in bool bisResetScreen = false)
        {
            RenderVisualWaveScenarioLine(m_lastRenderedScenarioID.Value, m_lastRenderedScenarioLineIndex + 1, bisResetScreen);
        }
        public void RenderVisualWaveScenarioLine(in (string RouteName, UInt64 ID) sceneID, int lineIndex, in bool bisResetScreen = false)
        {
            if (bisResetScreen)
            {
                m_screenControl.ResetScreen();
            }

            SaveDataInterface.TryAddPassedScene(sceneID);

            List<string> lines = new List<string>();
            while (true)
            {
                string curLine = null;
                if (ScenarioInterface.GetLine(sceneID, lineIndex, out curLine))
                {
                    lines.Add(curLine);

                    var lineType = ScenarioInterface.GetScenarioLineType(curLine);
                    if (lineType == ScenarioInterface.ScenarioLineType.Line
                        || lineType == ScenarioInterface.ScenarioLineType.Branch
                        || lineType == ScenarioInterface.ScenarioLineType.SceneEnd)
                    {
                        break;
                    }

                    lineIndex++;
                }
                else
                {
                    if (lines.Count == 0)
                    {
                        m_onReachScenarioEnd.Invoke();

                        Debug.Log("Reach Scenario End");
                        return;
                    }
                }
            }

            foreach (string line in lines)
            {
                var lineType = ScenarioInterface.GetScenarioLineType(line);
                switch (lineType)
                {
                    case ScenarioInterface.ScenarioLineType.Background:
                        m_screenControl.BackgroundHandler.ExecuteScenarioLine(line);
                        m_screenControl.CGEffectHandler.ResetElements();
                        break;

                    case ScenarioInterface.ScenarioLineType.Character:
                    case ScenarioInterface.ScenarioLineType.DeleteCharacter:
                        m_screenControl.CharacterHandler.ExecuteScenarioLine(line);
                        break;

                    case ScenarioInterface.ScenarioLineType.Line:
                        m_screenControl.LineHandler.ExecuteScenarioLine(line);
                        m_screenControl.BranchHandler.ResetElements();
                        break;

                    case ScenarioInterface.ScenarioLineType.LineBackground:
                        m_screenControl.LineHandler.ExecuteScenarioLine(line);
                        break;

                    case ScenarioInterface.ScenarioLineType.Branch:
                    case ScenarioInterface.ScenarioLineType.BranchBackground:
                        m_screenControl.BranchHandler.ExecuteScenarioLine(line);

                        while (true)
                        {

                            string nextLine = string.Empty;
                            if (ScenarioInterface.GetLine(sceneID, lineIndex + 1, out nextLine))
                            {
                                if (ScenarioInterface.GetScenarioLineType(nextLine) == ScenarioInterface.ScenarioLineType.Branch)
                                {
                                    lineIndex++;
                                    m_screenControl.BranchHandler.ExecuteScenarioLine(nextLine);
                                }
                                else
                                {
                                    break;
                                }
                            }
                            else
                            {
                                break;
                            }
                        }
                        break;

                    case ScenarioInterface.ScenarioLineType.Jump:
                        {
                            ScenarioTokenParser.JumpCommand.JumpCommandDesc desc = default;
                            if(ScenarioTokenParser.JumpCommand.TryPaeseCommand(line, out desc))
                            {
                                JumpPlayState(desc.JumpTarget, 0);
                                return;
                            }
                            else
                            {
                                VWRuntimeExceptionHelper.PostScenarioError(LastRenderedScenarioID.Value, LastRenderedScenarioLineIndex);
                            }
                        }
                        break;

                    case ScenarioInterface.ScenarioLineType.BGM:
                    case ScenarioInterface.ScenarioLineType.SFX:
                        m_screenControl.AudioHanlder.ExecuteScenarioLine(line);
                        break;

                    case ScenarioInterface.ScenarioLineType.PropEffect:
                    case ScenarioInterface.ScenarioLineType.EndPropEffect:
                        m_screenControl.PropEffectHandler.ExecuteScenarioLine(line);
                        break;

                    case ScenarioInterface.ScenarioLineType.CGEffect:
                        {
                            ScenarioTokenParser.CGEffectCommand.CGEffectCommandDesc desc = default;
                            if (ScenarioTokenParser.CGEffectCommand.TryParseCommand(line, out desc))
                            {
                                if (desc.Option == "OnlyCG")
                                {
                                    m_screenControl.CharacterHandler.ResetElements();
                                    m_screenControl.LineHandler.ResetElements();
                                }

                                m_screenControl.CGEffectHandler.ExecuteScenarioLine(line);
                                m_screenControl.BackgroundHandler.ResetElements();
                            }
                            else
                            {
                                VWRuntimeExceptionHelper.PostScenarioError(LastRenderedScenarioID.Value, LastRenderedScenarioLineIndex);
                            }
                        }
                        break;

                    case ScenarioInterface.ScenarioLineType.CameraEffect:
                        m_screenControl.CameraEffectHandler.ExecuteScenarioLine(line);
                        break;

                    case ScenarioInterface.ScenarioLineType.CustomEffect:
                        m_screenControl.CustomEffectHandler.ExecuteScenarioLine(line);
                        break;

                    case ScenarioInterface.ScenarioLineType.PostProcessing:
                        m_screenControl.PostProcessHandler.ExecuteScenarioLine(line);
                        break;

                    case ScenarioInterface.ScenarioLineType.DenialSkip:
                        throw new NotImplementedException();
                        break;

                    case ScenarioInterface.ScenarioLineType.GlobalVariableManipulate:
                        //throw new NotImplementedException();
                        break;
                }
            }

            m_lastRenderedScenarioID = sceneID;
            m_lastRenderedScenarioLineIndex = lineIndex;

            //return ((sceneID.RouteName, sceneID.ID), lineIndex + 1);
        }

        public string GetVisualWaveScenarioLine(in (string RouteName, UInt64 ID) sceneID, int lineIndex)
        {
            while (true)
            {
                string curLine = null;
                if (ScenarioInterface.GetLine(sceneID, lineIndex, out curLine))
                {
                    var lineType = ScenarioInterface.GetScenarioLineType(curLine);
                    if (lineType == ScenarioInterface.ScenarioLineType.Line
                        || lineType == ScenarioInterface.ScenarioLineType.Branch
                        || lineType == ScenarioInterface.ScenarioLineType.SceneEnd)
                    {
                        return curLine;
                    }

                    lineIndex++;
                }
                else
                {
                    return string.Empty;
                }
            }
        }

        public bool BIsCommonStepaable()
        {
            try
            {
                string lastLine = string.Empty;
                if (ScenarioInterface.GetLine(LastRenderedScenarioID.Value, LastRenderedScenarioLineIndex, out lastLine))
                {
                    var lastLineType = ScenarioInterface.GetScenarioLineType(lastLine);
                    if (lastLineType != ScenarioInterface.ScenarioLineType.Branch)
                    {
                        return true;
                    }
                }
            }
            catch
            {
                return false;
            }

            return false;
        }
        #endregion

        protected override void Dispose(bool bisDisposing)
        {
            if(bisDisposing)
            {
                m_screenControl.Dispose();
            }
        }

        private string GetVisualWaveDirectoryPath()
        {
            return Path.Combine(Application.streamingAssetsPath, m_visualWaveDirectoryPath);
        }
    }
}