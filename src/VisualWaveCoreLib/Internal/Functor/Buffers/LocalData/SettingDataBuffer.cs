using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

using CommonUtilLib.ThreadSafe;

using Newtonsoft.Json;


namespace VisualWaveCoreLib
{
    internal sealed class SettingDataBuffer : SingleTon<SettingDataBuffer>
    {
        private string m_rawDataPath = string.Empty;

        private SettingData m_settingData = null;

        private Type m_additionalDataType = null;


        internal SettingData Data
        {
            get
            {
                return m_settingData;
            }
        }

        #region Load/Save
        internal void SetRawDataPath(in string path)
        {
            m_rawDataPath = path;
        }

        internal void SetAdditionalDataType(in Type additionalDataType)
        {
            m_additionalDataType = additionalDataType;
        }

        internal bool TryLoadData()
        {
            if (m_rawDataPath == string.Empty)
            {
                return false;
            }
            else if (!File.Exists(m_rawDataPath))
            {
                m_settingData = new SettingData()
                {
                    ScreenSetting = new SettingData.ScreenSettingData()
                    {
                        BIsFullScreen = true,
                        Resolution = (1920, 1080),
                        RefreshRate = 60,
                        QualityLevel = 0,
                        BIsVSyncEnabled = false
                    },
                    AudioSetting = new SettingData.AudioSettingData()
                    {
                        BIsMute = false,
                        MasterVolume = 0.8f,
                        BGMVolume = 1.0f,
                        SFXVolume = 1.0f,
                        VoiceVolume = 1.0f
                    },
                    ControlSetting = new SettingData.ControlSettingData()
                    {
                        BIsAutoMode = false,
                        Language = "LA_KO"
                    },
                    AdditionalData = Activator.CreateInstance(m_additionalDataType)
                };

                return TrySaveData();
            }

            try
            {
                string json = File.ReadAllText(m_rawDataPath);
                m_settingData = JsonConvert.DeserializeObject<SettingData>(json);
            }
            catch
            {
                return false;
            }

            return true;
        }
        internal bool TrySaveData()
        {
            if(m_rawDataPath == string.Empty)
            {
                return false;
            }

            try
            {
                string directory = Path.GetDirectoryName(m_rawDataPath);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                string json = JsonConvert.SerializeObject(m_settingData);
                File.WriteAllText(m_rawDataPath, json);
            }
            catch
            {
                return false;
            }

            return true;
        }
        #endregion

        protected override void Dispose(bool bisDisposing)
        {
            m_rawDataPath = string.Empty;
            m_settingData = null;
        }
    }
}