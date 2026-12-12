using System.Collections.Generic;
using UnityEngine;
using VisualWaveCoreLib;
using VisualWaveUnityLib;

namespace VisualWave.Starter
{
    // BCH lines that follow each other become one list of choices.
    public sealed class StarterBranchHandler : IBranchHandler
    {
        [SerializeField] private StarterBranchItem m_itemPrefab;
        [SerializeField] private RectTransform m_list;

        private readonly List<GameObject> m_items = new List<GameObject>();

        public override void ExecuteScenarioLine(in string line)
        {
            base.ExecuteScenarioLine(line);

            if (ScenarioInterface.GetScenarioLineType(line) != ScenarioInterface.ScenarioLineType.Branch)
            {
                return;
            }

            StarterBranchItem item = Instantiate(m_itemPrefab, m_list);
            item.Owner = this;
            m_items.Add(item.gameObject);
            item.ExecuteScenarioLine(line);
        }

        // Called by an item whose ?CD_ condition is false.
        public override void InactiveBranchItem(in IBranchItmHandler branchItem)
        {
            branchItem.gameObject.SetActive(false);
        }

        public override void ResetElements()
        {
            foreach (GameObject item in m_items)
            {
                if (item != null)
                {
                    item.SetActive(false);
                    Destroy(item);
                }
            }
            m_items.Clear();
        }

        public override void Dispose()
        {
        }
    }
}
