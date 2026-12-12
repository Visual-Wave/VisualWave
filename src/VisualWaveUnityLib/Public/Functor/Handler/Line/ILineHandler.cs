using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using UnityEngine;
using UnityEngine.Events;


namespace VisualWaveUnityLib
{
    public abstract class ILineHandler : MonoBehaviour, IVisualWaveHandler
    {
        [Header("On Execute Scenario Line")]
        [SerializeField] protected UnityEvent<string> m_onExecuteScenarioLine;


        public abstract void Dispose();

        public virtual void ExecuteScenarioLine(in string line)
        {
            m_onExecuteScenarioLine.Invoke(line);
        }

        public abstract void ResetElements();

        internal void InactiveLineBackground()
        {
            var lineBackgrounds = FindObjectsByType<ILineBackgroundHandler>(FindObjectsSortMode.None);
            foreach(var lineBackground in lineBackgrounds)
            {
                lineBackground.gameObject.SetActive(false);
            }
        }
    }
}