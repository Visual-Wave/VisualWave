using UnityEngine;
using UnityEngine.EventSystems;
using VisualWaveCoreLib;
using VisualWaveUnityLib;

namespace VisualWave.Starter
{
    // Starts the first scene and advances the story on click. Attached to the full-screen click catcher.
    public sealed class StarterGameDriver : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private string m_startRoute = "Prologue";
        [SerializeField] private int m_startSceneNumber = 0;

        private void Start()
        {
            // The library records passed scenes, so save data has to exist before the first line is shown.
            SaveDataInterface.SetDefaultSceneID(StartSceneID);
            SaveDataInterface.SetAdditionalMetaDataType(typeof(StarterSaveData));
            SaveDataInterface.SetAdditionalDataType(typeof(StarterSaveData));
            SaveDataInterface.TryLoadData(string.Empty);

            ChiefVisualWaveManager.Instance.JumpPlayState(StartSceneID, 0);
        }

        private (string, ulong) StartSceneID
        {
            get { return (m_startRoute, (ulong)m_startSceneNumber); }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            Advance();
        }

        public void Advance()
        {
            ChiefVisualWaveManager manager = ChiefVisualWaveManager.Instance;

            // The first click while text is typing only completes it.
            var box = manager.ScreenControl.LineHandler.GetComponentInChildren<ILineBackgroundHandler>();
            if (box != null && !box.BIsEndDisplay())
            {
                box.ForceDisplayFullText();
                return;
            }

            // False while choices are on screen.
            if (!manager.BIsCommonStepaable())
            {
                return;
            }

            // Nothing is left to show when ES comes next, so start over.
            if (ScenarioInterface.GetLine(manager.LastRenderedScenarioID.Value, manager.LastRenderedScenarioLineIndex + 1, out string next)
                && ScenarioInterface.GetScenarioLineType(next) == ScenarioInterface.ScenarioLineType.SceneEnd)
            {
                manager.JumpPlayState(StartSceneID, 0, true);
                return;
            }

            manager.RenderVisualWaveScenarioLine();
        }
    }
}
