using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using UnityEngine;
using UnityEngine.Events;


namespace VisualWaveUnityLib
{
    public abstract class ILineItemHandler : MonoBehaviour, IVisualWaveHandler
    {
        [Header("On Execute Scenario Line")]
        [SerializeField] protected UnityEvent<string> m_onExecuteScenarioLine;


        public abstract bool BIsEndDisplay();
        public abstract void ForceDisplayFullText();

        public abstract void Dispose();

        public void ExecuteScenarioLine(in string line)
        {
            m_onExecuteScenarioLine.Invoke(line);
        }

        public abstract void ResetElements();
    }
}