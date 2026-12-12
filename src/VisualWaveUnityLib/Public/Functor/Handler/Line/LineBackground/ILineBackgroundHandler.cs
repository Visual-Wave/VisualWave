using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using UnityEngine;
using UnityEngine.Events;


namespace VisualWaveUnityLib
{
    public abstract class ILineBackgroundHandler : MonoBehaviour, IVisualWaveHandler
    {
        protected UInt64 m_lineBackgroundID;

        [Header("On Execute Scenario Line")]
        [SerializeField] protected UnityEvent<string> m_onExecuteScenarioLine;


        public abstract void Dispose();

        public UInt64 LineBackgroundID
        {
            get
            {
                return m_lineBackgroundID;
            }
        }

        public abstract bool BIsEndDisplay();
        public abstract void ForceDisplayFullText();

        public void SetLineBackgroundResourceID(in UInt64 id)
        {
            m_lineBackgroundID = id;
        }
        public void ExecuteScenarioLine(in string line)
        {
            m_onExecuteScenarioLine.Invoke(line);
        }

        public abstract void ResetElements();
    }
}