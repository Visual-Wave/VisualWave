using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CommonUtilLib.ThreadSafe;


namespace VisualWaveCoreLib
{
    internal sealed class ScenarioBuffer : SingleTon<ScenarioBuffer>
    {
        private Dictionary<(string RouteName, UInt64 ID), ScenarioScene> m_sceneTable = new Dictionary<(string, UInt64), ScenarioScene>();

        private bool m_bisLoaded = false;


        public ScenarioBuffer()
        {

        }

        internal ScenarioScene this[in (string, UInt64) id]
        {
            get
            {
                return m_sceneTable[id];
            }
        }
        internal (string, UInt64)[] SceneIDs
        {
            get
            {
                return m_sceneTable.Keys.ToArray();
            }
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
            m_sceneTable.Clear();

            m_bisLoaded = false;
        }

        internal void AddScene(in ScenarioScene scene)
        {
            m_sceneTable.Add((scene.RouteName, scene.ID), scene);
        }

        protected override void Dispose(bool bisDisposing)
        {
            if(bisDisposing)
            {

            }
        }
    }
}