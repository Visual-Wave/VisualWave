using System;


namespace VisualWaveCoreLib
{
    /// <summary>
    /// Lazily created single instance of a plain class.
    /// </summary>
    internal abstract class SingleTon<_T> : IDisposable where _T : class, new()
    {
        private static _T m_instance = null;
        private static readonly object m_lock = new object();


        ~SingleTon()
        {
            Dispose(false);
        }

        public static _T Instance
        {
            get
            {
                lock (m_lock)
                {
                    if (m_instance == null)
                    {
                        m_instance = new _T();
                    }

                    return m_instance;
                }
            }
        }

        public void Dispose()
        {
            Dispose(true);
        }

        protected abstract void Dispose(bool bisDisposing);
    }
}
