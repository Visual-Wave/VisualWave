using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using VisualWaveCoreLib;
using VisualWaveUnityLib;

namespace VisualWave.Starter
{
    // CH_<character>_<expression> [?PS_<position>] [?SZ_<size>] [?EF_Shiver | ?EF_Sway | ?EF_Hop]
    // DCH_<character>
    public sealed class StarterCharacterHandler : ICharacterHandler
    {
        [SerializeField] private ShakeAmplitudes m_shake = new ShakeAmplitudes { Shiver = 16f, Sway = 36f, Hop = 48f };

        private sealed class Actor
        {
            public RectTransform Rect;
            public string Path;
            public Vector2 Home;
            public readonly ShakeMotion Motion = new ShakeMotion();
        }

        private readonly Dictionary<ulong, Actor> m_actors = new Dictionary<ulong, Actor>();

        public override void ExecuteScenarioLine(in string line)
        {
            base.ExecuteScenarioLine(line);

            if (ScenarioInterface.GetScenarioLineType(line) == ScenarioInterface.ScenarioLineType.DeleteCharacter)
            {
                if (ScenarioTokenParser.DeleteCharacterCommand.TryParseCommand(line, out var delete))
                {
                    Remove(delete.CharacterResourceID);
                }
                return;
            }

            if (!ScenarioTokenParser.CharacterCommand.TryParseCommand(line, out var command)
                || !StarterKit.TryGet(() => ScenarioResourceInterface.GetCharacterBasicResourceDesc((command.CharacterResourceID, command.ExpressionID)), out var basic))
            {
                return;
            }

            // "None" marks a speaker that has no picture, such as a narrator.
            if (basic.Path == "None")
            {
                return;
            }

            Actor actor = GetOrCreate(command.CharacterResourceID, basic.Path);
            if (actor == null)
            {
                return;
            }

            if (StarterKit.TryGet(() => ScenarioResourceInterface.GetCharacterDetailResourceDesc(command.SizePresetID), out var size))
            {
                actor.Rect.sizeDelta = new Vector2((float)size.ImageSize_X, (float)size.ImageSize_Y);
            }

            if (StarterKit.TryGet(() => ScenarioResourceInterface.GetPresetPointResourceDesc(command.PosPresetID), out var point))
            {
                actor.Home = new Vector2((float)point.PresetPos_X, (float)point.PresetPos_Y);
                actor.Rect.anchoredPosition = actor.Home;
            }

            ShakeType shake = ShakeMotion.ParseOption(line);
            if (shake != ShakeType.None)
            {
                actor.Motion.Play(shake);
            }
        }

        public void SetExpression(ulong id, uint expression)
        {
            if (m_actors.ContainsKey(id)
                && StarterKit.TryGet(() => ScenarioResourceInterface.GetCharacterBasicResourceDesc((id, expression)), out var basic)
                && basic.Path != "None")
            {
                GetOrCreate(id, basic.Path);
                m_actors[id].Rect.anchoredPosition = m_actors[id].Home;
            }
        }

        private Actor GetOrCreate(ulong id, string path)
        {
            bool bisPrefab = path.EndsWith(".prefab");

            if (m_actors.TryGetValue(id, out Actor actor))
            {
                if (actor.Path == path)
                {
                    return actor;
                }

                // A new expression of a picture keeps the same object.
                if (!bisPrefab && actor.Rect.TryGetComponent(out Image current))
                {
                    current.sprite = StarterKit.LoadSprite(path);
                    actor.Path = path;
                    return actor;
                }

                Remove(id);
            }

            GameObject instance;
            if (bisPrefab)
            {
                GameObject prefab = StarterKit.Load<GameObject>(path);
                if (prefab == null)
                {
                    Debug.LogWarning($"[VisualWave] Character prefab not found in Resources: {path}");
                    return null;
                }
                instance = Instantiate(prefab, transform);
            }
            else
            {
                instance = new GameObject("Character_" + id, typeof(RectTransform), typeof(Image));
                instance.transform.SetParent(transform, false);
                Image image = instance.GetComponent<Image>();
                image.sprite = StarterKit.LoadSprite(path);
                image.preserveAspect = true;
                image.raycastTarget = false;
            }

            var rect = (RectTransform)instance.transform;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0f);

            actor = new Actor { Rect = rect, Path = path };
            m_actors[id] = actor;
            return actor;
        }

        private void Remove(ulong id)
        {
            if (m_actors.TryGetValue(id, out Actor actor))
            {
                Destroy(actor.Rect.gameObject);
                m_actors.Remove(id);
            }
        }

        private void Update()
        {
            foreach (Actor actor in m_actors.Values)
            {
                ShakeType type = actor.Motion.CurType;
                actor.Rect.anchoredPosition = actor.Home + actor.Motion.Advance(Time.unscaledDeltaTime) * m_shake.Get(type);
            }
        }

        public override void ResetElements()
        {
            foreach (Actor actor in m_actors.Values)
            {
                if (actor.Rect != null)
                {
                    Destroy(actor.Rect.gameObject);
                }
            }
            m_actors.Clear();
        }

        public override void Dispose()
        {
        }
    }
}
