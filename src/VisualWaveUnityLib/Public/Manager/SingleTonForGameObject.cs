using System;

using UnityEngine;


namespace VisualWaveUnityLib
{
    /// <summary>
    /// Component reached through one static reference. The component registers itself with
    /// SetInstance, the latest registration wins, and nothing is cleared when it is destroyed.
    /// </summary>
    public abstract class SingleTonForGameObject<_T> : MonoBehaviour, IDisposable where _T : class
    {
        private static _T m_instance = null;


        /// <summary>The registered instance. Throws when there is none.</summary>
        public static _T Instance
        {
            get
            {
                if (m_instance == null)
                {
                    throw new Exception("Must call SetInstance method, before use Instance");
                }

                return m_instance;
            }
        }

        public static bool BIsInstanceNull
        {
            get
            {
                return m_instance == null;
            }
        }

        public static void SetInstance(_T instance)
        {
            m_instance = instance;
        }

        /// <summary>Forgets the registered instance, then releases this component's resources.</summary>
        public virtual void Dispose()
        {
            m_instance = null;
            Dispose(true);
        }

        protected abstract void Dispose(bool bisDisposing);
    }
}
