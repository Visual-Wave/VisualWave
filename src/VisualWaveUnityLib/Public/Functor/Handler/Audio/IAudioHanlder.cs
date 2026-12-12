using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using UnityEngine;
using UnityEngine.Events;

using VisualWaveCoreLib;


namespace VisualWaveUnityLib
{
    public abstract class IAudioHanlder : MonoBehaviour, IVisualWaveHandler
    {
        [Header("On Execute Scenario Line")]
        [SerializeField] protected UnityEvent<string> m_onExecuteScenarioLine;


        public abstract void Dispose();

        public void ExecuteScenarioLine(in string line)
        {
            m_onExecuteScenarioLine.Invoke(line);
        }

        public abstract void ResetElements();
    }
}