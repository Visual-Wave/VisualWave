using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace VisualWaveCoreLib
{
    public sealed class SettingData
    {
        [Serializable] public sealed class ScreenSettingData
        {
            public bool BIsFullScreen { get; internal set; }
            public (int Width, int Height) Resolution { get; internal set; }
            public int RefreshRate { get; internal set; }
            public int QualityLevel { get; internal set; }
            public bool BIsVSyncEnabled { get; internal set; }
        }
        [Serializable] public sealed class AudioSettingData
        {
            public bool BIsMute { get; internal set; }
            public float MasterVolume { get; internal set; }
            public float BGMVolume { get; internal set; }
            public float SFXVolume { get; internal set; }
            public float VoiceVolume { get; internal set; }
        }
        [Serializable] public sealed class ControlSettingData
        {
            public bool BIsAutoMode { get; internal set; }
            public string Language { get; internal set; }
        }


        public ScreenSettingData ScreenSetting { get; internal set; }
        public AudioSettingData AudioSetting { get; internal set; }
        public ControlSettingData ControlSetting { get; internal set; }

        public object AdditionalData { get; internal set; }
    }

    public static class ScreenSettingDataExtionsion
    {
        public static void SetBisFullScreen(this SettingData.ScreenSettingData settingData, in bool bIsFullScreen)
        {
            settingData.BIsFullScreen = bIsFullScreen;
        }
        public static void SetResolution(this SettingData.ScreenSettingData settingData, in (int, int) resolution)
        {
            settingData.Resolution = resolution;
        }
        public static void SetRefreshRate(this SettingData.ScreenSettingData settingData, in int refreshRate)
        {
            settingData.RefreshRate = refreshRate;
        }
        public static void SetQualityLevel(this SettingData.ScreenSettingData settingData, in int qualityLevel)
        {
            settingData.QualityLevel = qualityLevel;
        }
        public static void SetBIsVSyncEnabled(this SettingData.ScreenSettingData settingData, in bool bIsVSyncEnabled)
        {
            settingData.BIsVSyncEnabled = bIsVSyncEnabled;
        }
    }
    public static class AudioSettingDataExtionsion
    {
        public static void SetBIsMute(this SettingData.AudioSettingData settingData, in bool bIsMute)
        {
            settingData.BIsMute = bIsMute;
        }
        public static void SetMasterVolume(this SettingData.AudioSettingData settingData, in float masterVolume)
        {
            settingData.MasterVolume = masterVolume;
        }
        public static void SetBGMVolume(this SettingData.AudioSettingData settingData, in float BGMVolume)
        {
            settingData.BGMVolume = BGMVolume;
        }
        public static void SetSFXVolume(this SettingData.AudioSettingData settingData, in float SFXVolume)
        {
            settingData.SFXVolume = SFXVolume;
        }
        public static void SetVoiceVolume(this SettingData.AudioSettingData settingData, in float VoiceVolume)
        {
            settingData.VoiceVolume = VoiceVolume;
        }
    }
    public static class ControlSettingDataExtionsion
    {
        public static void SetBIsAUtoMode(this SettingData.ControlSettingData settingData, in bool bIsAUtoMode)
        {
            settingData.BIsAutoMode = bIsAUtoMode;
        }
        public static void SetLanguage(this SettingData.ControlSettingData settingData, in string language)
        {
            var languages = SystemResourceInterface.GetLanguageIdentifierDescs();
            foreach(var curLan in languages)
            {
                if(curLan.Identifier == language)
                {
                    settingData.Language = language;
                    return;
                }
            }
        }
    }
    public static class SettingDataExtension
    {
        public static void SetAdditionalData(this SettingData settingData, in object additionalData, in Type additionalDataType)
        {
            settingData.AdditionalData = Convert.ChangeType(additionalData, additionalDataType);
        }
    }
}