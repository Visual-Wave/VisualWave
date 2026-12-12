using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace VisualWaveCoreLib
{
    #region Background Resource
    public struct BackgroundResourceDesc
    {
        public UInt64 ID { get; internal set; }
        public string Path { get; internal set; }
        public string Alias { get; internal set; }
    }
    #endregion

    #region Character Resource
    public struct CharacterBasicResourceDesc
    {
        public UInt64 ID { get; internal set; }
        public UInt32 Expression { get; internal set; }

        public string Path { get; internal set; }
        public string Alias { get; internal set; }
    }
    public struct CharacterNameResourceDesc
    {
        public UInt64 ID { get; internal set; }

        public Dictionary<string, string> NameTable { get; internal set; }
    }
    public struct CharacterDetailResourceDesc
    {
        public UInt32 PresetIndex { get; internal set; }

        public double ImageSize_X { get; internal set; }
        public double ImageSize_Y { get; internal set; }
    }
    #endregion

    #region Line Background Resource
    public struct LineBackgroundResourceDesc
    {
        public UInt64 ID { get; internal set; }
        public string Path { get; internal set; }
        public string Alias { get; internal set; }
    }
    #endregion

    #region Branch Background Resource
    public struct BranchBackgroundResourceDesc
    {
        public UInt64 ID { get; internal set; }
        public string Path { get; internal set; }
        public string Alias { get; internal set; }
    }
    #endregion

    #region BGM Resource
    public struct BGMResourceDesc
    {
        public UInt64 ID { get; internal set; }
        public string Path { get; internal set; }
        public string Alias { get; internal set; }
    }
    #endregion

    #region SFX Resource
    public struct SFXResourceDesc
    {
        public UInt64 ID { get; internal set; }
        public string Path { get; internal set; }
        public string Alias { get; internal set; }
    }
    #endregion

    #region Effect Resource
    public struct PropBackgroundEffectResourceDesc
    {
        public UInt64 ID { get; internal set; }
        public string Path { get; internal set; }
        public string Alias { get; internal set; }
    }
    public struct PropItemEffectResourceDesc
    {
        public UInt64 ID { get; internal set; }
        public string Path { get; internal set; }
        public string Alias { get; internal set; }
    }

    public struct CGEffectResourceDesc
    {
        public UInt64 ID { get; internal set; }
        public string Path { get; internal set; }
        public string Alias { get; internal set; }
    }
    public struct CameraEffectResourceDesc
    {
        public UInt64 ID { get; internal set; }
        public string Path { get; internal set; }
        public string Alias { get; internal set; }
    }
    public struct CustomEffectResourceDesc
    {
        public UInt64 ID { get; internal set; }
        public string Path { get; internal set; }
        public string Alias { get; internal set; }
    }
    #endregion

    #region Preset Point Resource
    public struct PresetPointResourceDesc
    {
        public UInt64 ID { get; internal set; }

        public double PresetPos_X { get; internal set; }
        public double PresetPos_Y { get; internal set; }
        public double PresetPos_Z { get; internal set; }
    }
    #endregion

    #region Post Processing
    public struct PostProcessingResourceDesc
    {
        public UInt64 ID { get; internal set; }
        public string Path { get; internal set; }
        public string Alias { get; internal set; }
    }
    #endregion
}