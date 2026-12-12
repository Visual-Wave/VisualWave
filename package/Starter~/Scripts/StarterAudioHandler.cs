using UnityEngine;
using UnityEngine.Events;
using VisualWaveCoreLib;
using VisualWaveUnityLib;

namespace VisualWave.Starter
{
    // BGM_<number> loops music, SFX_<number> plays a sound once.
    public sealed class StarterAudioHandler : IAudioHanlder
    {
        [SerializeField] private AudioSource m_music;
        [SerializeField] private AudioSource m_effects;
        [SerializeField] private float m_fadeSeconds = 1f;

        private AudioClip m_next;

        private void Awake()
        {
            if (m_onExecuteScenarioLine == null)
            {
                m_onExecuteScenarioLine = new UnityEvent<string>();
            }
            m_onExecuteScenarioLine.AddListener(Play);
        }

        private void Play(string line)
        {
            if (ScenarioInterface.GetScenarioLineType(line) == ScenarioInterface.ScenarioLineType.BGM)
            {
                if (ScenarioTokenParser.BGMCommand.TryParseCommand(line, out var music)
                    && StarterKit.TryGet(() => ScenarioResourceInterface.GetBGMResourceDesc(music.BGMResourceID), out var desc))
                {
                    m_next = StarterKit.Load<AudioClip>(desc.Path);
                }
            }
            else if (ScenarioTokenParser.SFXommand.TryParseCommand(line, out var sound)
                     && StarterKit.TryGet(() => ScenarioResourceInterface.GetSFXResourceDesc(sound.SFXResourceID), out var desc))
            {
                AudioClip clip = StarterKit.Load<AudioClip>(desc.Path);
                if (clip != null)
                {
                    m_effects.PlayOneShot(clip);
                }
            }
        }

        // Fades the current music out before the next one starts.
        private void Update()
        {
            float step = m_fadeSeconds <= 0f ? 1f : Time.unscaledDeltaTime / m_fadeSeconds;

            if (m_next != null && m_next != m_music.clip)
            {
                m_music.volume = Mathf.MoveTowards(m_music.volume, 0f, step);
                if (m_music.clip == null || m_music.volume <= 0f)
                {
                    m_music.clip = m_next;
                    m_music.loop = true;
                    m_music.volume = 0f;
                    m_music.Play();
                }
            }
            else
            {
                m_music.volume = Mathf.MoveTowards(m_music.volume, 1f, step);
            }
        }

        public override void ResetElements()
        {
            m_next = null;
            m_music.Stop();
            m_music.clip = null;
            m_effects.Stop();
        }

        public override void Dispose()
        {
        }
    }
}
