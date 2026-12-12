using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CommonUtilLib.ThreadSafe;


namespace VisualWaveCoreLib
{
    /// <summary>
    /// *.vwsor에서 지정하는 NN에 해당하는 ID
    /// </summary>
    using ScenarioResourceID = UInt64;


    internal sealed class ScenarioResourceBuffer : SingleTon<ScenarioResourceBuffer>
    {
        private Dictionary<ScenarioResourceID, BackgroundResourceDesc> m_backgroundDescTable = new Dictionary<ScenarioResourceID, BackgroundResourceDesc>();

        private Dictionary<(ScenarioResourceID CharacteerID, UInt32 Expression), CharacterBasicResourceDesc> m_characterBasicDescTable = new Dictionary<(ScenarioResourceID, UInt32), CharacterBasicResourceDesc>();
        private Dictionary<ScenarioResourceID, CharacterNameResourceDesc> m_characterNameDescTable = new Dictionary<ScenarioResourceID, CharacterNameResourceDesc>();
        private Dictionary<UInt32, CharacterDetailResourceDesc> m_characterDetailDescTable = new Dictionary<UInt32, CharacterDetailResourceDesc>();

        private Dictionary<ScenarioResourceID, LineBackgroundResourceDesc> m_lineBackgroundDescTable = new Dictionary<ScenarioResourceID, LineBackgroundResourceDesc>();
        private Dictionary<ScenarioResourceID, BranchBackgroundResourceDesc> m_branchBackgroundDescTable = new Dictionary<ScenarioResourceID, BranchBackgroundResourceDesc>();

        private Dictionary<ScenarioResourceID, BGMResourceDesc> m_bgmDescTable = new Dictionary<ScenarioResourceID, BGMResourceDesc>();
        private Dictionary<ScenarioResourceID, SFXResourceDesc> m_sfxDescTable = new Dictionary<ScenarioResourceID, SFXResourceDesc>();

        private Dictionary<ScenarioResourceID, PropBackgroundEffectResourceDesc> m_propBackgroundEffectDescTable = new Dictionary<ScenarioResourceID, PropBackgroundEffectResourceDesc>();
        private Dictionary<ScenarioResourceID, PropItemEffectResourceDesc> m_propItemEffectDescTable = new Dictionary<ScenarioResourceID, PropItemEffectResourceDesc>();
        private Dictionary<ScenarioResourceID, CGEffectResourceDesc> m_cgEffectDescTable = new Dictionary<ScenarioResourceID, CGEffectResourceDesc>();
        private Dictionary<ScenarioResourceID, CameraEffectResourceDesc> m_cameraEffectDescTable = new Dictionary<ScenarioResourceID, CameraEffectResourceDesc>();
        private Dictionary<ScenarioResourceID, CustomEffectResourceDesc> m_customEffectDescTable = new Dictionary<ScenarioResourceID, CustomEffectResourceDesc>();

        private Dictionary<ScenarioResourceID, PresetPointResourceDesc> m_presetPointDescTable = new Dictionary<ScenarioResourceID, PresetPointResourceDesc>();

        private Dictionary<ScenarioResourceID, PostProcessingResourceDesc> m_postProcessingDeceTable = new Dictionary<ScenarioResourceID, PostProcessingResourceDesc>();

        private bool m_bisLoaded = false;


        public ScenarioResourceBuffer()
        {

        }

        internal bool BIsLoaded
        {
            get
            { 
                return m_bisLoaded;
            }
            set
            {
                m_bisLoaded = value;
            }
        }

        internal void ClearBuffer()
        {
            m_backgroundDescTable.Clear();

            m_characterBasicDescTable.Clear();
            m_characterNameDescTable.Clear();
            m_characterDetailDescTable.Clear();

            m_lineBackgroundDescTable.Clear();
            m_branchBackgroundDescTable.Clear();

            m_bgmDescTable.Clear();

            m_sfxDescTable.Clear();

            m_propBackgroundEffectDescTable.Clear();
            m_propItemEffectDescTable.Clear();
            m_cgEffectDescTable.Clear();
            m_cameraEffectDescTable.Clear();
            m_customEffectDescTable.Clear();

            m_presetPointDescTable.Clear();

            m_postProcessingDeceTable.Clear();

            m_bisLoaded = false;
        }

        #region
        internal void AddBackgroundResource(in BackgroundResourceDesc desc)
        {
            m_backgroundDescTable.Add(desc.ID, desc);
        }
        internal void AddCharacterBasicResource(in CharacterBasicResourceDesc desc)
        {
            m_characterBasicDescTable.Add((desc.ID, desc.Expression), desc);
        }
        internal void AddCharacterNameResource(in CharacterNameResourceDesc desc)
        {
            m_characterNameDescTable.Add(desc.ID, desc);
        }
        internal void AddCharacterDetailResource(in CharacterDetailResourceDesc desc)
        {
            m_characterDetailDescTable.Add(desc.PresetIndex, desc);
        }
        internal void AddLineBackgroundResource(in LineBackgroundResourceDesc desc)
        {
            m_lineBackgroundDescTable.Add(desc.ID, desc);
        }
        internal void AddBranchBackgroundResource(in BranchBackgroundResourceDesc desc)
        {
            m_branchBackgroundDescTable.Add(desc.ID, desc);
        }
        internal void AddBGMResource(in BGMResourceDesc desc)
        {
            m_bgmDescTable.Add(desc.ID, desc);
        }
        internal void AddSFXResource(in SFXResourceDesc desc)
        {
            m_sfxDescTable.Add(desc.ID, desc);
        }
        internal void AddPropBackgroundEffectResource(in PropBackgroundEffectResourceDesc desc)
        {
            m_propBackgroundEffectDescTable.Add(desc.ID, desc);
        }
        internal void AddPropItemEffectResource(in PropItemEffectResourceDesc desc)
        {
            m_propItemEffectDescTable.Add(desc.ID, desc);
        }
        internal void AddCGEffectResource(in CGEffectResourceDesc desc)
        {
            m_cgEffectDescTable.Add(desc.ID, desc);
        }
        internal void AddCameraEffectResource(in CameraEffectResourceDesc desc)
        {
            m_cameraEffectDescTable.Add(desc.ID, desc);
        }
        internal void AddCustomEffectResource(in CustomEffectResourceDesc desc)
        {
            m_customEffectDescTable.Add(desc.ID, desc);
        }
        internal void AddPresetPointResource(in PresetPointResourceDesc desc)
        {
            m_presetPointDescTable.Add(desc.ID, desc);
        }
        internal void AddPostProcessingResource(in PostProcessingResourceDesc desc)
        {
            m_postProcessingDeceTable.Add(desc.ID, desc);
        }
        #endregion

        #region
        internal BackgroundResourceDesc GetBackgroundResourceDesc(in ScenarioResourceID id)
        {
            return m_backgroundDescTable[id];
        }

        internal CharacterBasicResourceDesc GetCharacterBasicResourceDesc(in (ScenarioResourceID CharacteerID, UInt32 Expression) id)
        {
            return m_characterBasicDescTable[id];
        }
        internal CharacterNameResourceDesc GetCharacterNameResourceDesc(in ScenarioResourceID id)
        {
            return m_characterNameDescTable[id];
        }
        internal CharacterDetailResourceDesc GetCharacterDetailResourceDesc(in UInt32 id)
        {
            return m_characterDetailDescTable[id];
        }

        internal LineBackgroundResourceDesc GetLineBackgroundResourceDesc(in ScenarioResourceID id)
        {
            return m_lineBackgroundDescTable[id];
        }
        internal BranchBackgroundResourceDesc GetBranchBackgroundResourceDesc(in ScenarioResourceID id)
        {
            return m_branchBackgroundDescTable[id];
        }

        internal BGMResourceDesc GetBGMResourceDesc(in ScenarioResourceID id)
        {
            return m_bgmDescTable[id];
        }
        internal SFXResourceDesc GetSFXResourceDesc(in ScenarioResourceID id)
        {
            return m_sfxDescTable[id];
        }

        internal PropBackgroundEffectResourceDesc GetPropBackgroundEffectResourceDesc(in ScenarioResourceID id)
        {
            return m_propBackgroundEffectDescTable[id];
        }
        internal PropItemEffectResourceDesc GetPropItemEffectResourceDesc(in ScenarioResourceID id)
        {
            return m_propItemEffectDescTable[id];
        }
        internal CGEffectResourceDesc GetCGEffectResourceDesc(in ScenarioResourceID id)
        {
            return m_cgEffectDescTable[id];
        }
        internal CameraEffectResourceDesc GetCameraEffectResourceDesc(in ScenarioResourceID id)
        {
            return m_cameraEffectDescTable[id];
        }
        internal CustomEffectResourceDesc GetCustomEffectResourceDesc(in ScenarioResourceID id)
        {
            return m_customEffectDescTable[id];
        }

        internal PresetPointResourceDesc GetPresetPointResourceDesc(in ScenarioResourceID id)
        {
            return m_presetPointDescTable[id];
        }

        internal PostProcessingResourceDesc GetPostProcessingResourceDesc(in ScenarioResourceID id)
        {
            return m_postProcessingDeceTable[id];
        }
        #endregion

        protected override void Dispose(bool bisDisposing)
        {
            if(bisDisposing)
            {

            }
        }
    }
}