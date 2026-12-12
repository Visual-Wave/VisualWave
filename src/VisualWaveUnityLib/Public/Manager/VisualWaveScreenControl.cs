using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using UnityEngine;


namespace VisualWaveUnityLib
{
    [ExecuteAlways]
    public sealed class VisualWaveScreenControl : MonoBehaviour
    {
        [Header(nameof(HandlerPrefabPathTable))]
        [SerializeField] private HandlerPrefabPathTable m_handlerPathTable = null;

        [Header("Handlers")]
        [SerializeField] private IAudioHanlder m_audioHanlder = null;
        [SerializeField] private IBackgroundHandler m_backgroundHandler = null;
        [SerializeField] private IBranchHandler m_branchHandler = null;
        [SerializeField] private ICharacterHandler m_characterHandler = null;
        [SerializeField] private ILineHandler m_lineHandler = null;
        [SerializeField] private ICameraEffectHandler m_cameraEffectHandler = null;
        [SerializeField] private ICGEffectHandler m_cgEffectHandler = null;
        [SerializeField] private ICustomEffectHandler m_customEffectHandler = null;
        [SerializeField] private IPropEffectHandler m_propEffectHandler = null;
        [SerializeField] private IPostProcessHandler m_postProcessHandler = null;


        public void Awake()
        {
            int childCount = transform.childCount;
            for(int index = 0; index < childCount; index++)
            {
                var child = transform.GetChild(index).GetComponent<IVisualWaveHandler>();
                if (child != null)
                {
                    if(child is IAudioHanlder)
                    {
                        m_audioHanlder = child as IAudioHanlder;
                    }
                    else if (child is IBackgroundHandler)
                    {
                        m_backgroundHandler = child as IBackgroundHandler;
                    }
                    else if (child is IBranchHandler)
                    {
                        m_branchHandler = child as IBranchHandler;
                    }
                    else if (child is ICharacterHandler)
                    {
                        m_characterHandler = child as ICharacterHandler;
                    }
                    else if (child is ILineHandler)
                    {
                        m_lineHandler = child as ILineHandler;
                    }
                    else if (child is ICameraEffectHandler)
                    {
                        m_cameraEffectHandler = child as ICameraEffectHandler;
                    }
                    else if (child is ICGEffectHandler)
                    {
                        m_cgEffectHandler = child as ICGEffectHandler;
                    }
                    else if (child is ICustomEffectHandler)
                    {
                        m_customEffectHandler = child as ICustomEffectHandler;
                    }
                    else if (child is IPropEffectHandler)
                    {
                        m_propEffectHandler = child as IPropEffectHandler;
                    }
                    else if (child is IPostProcessHandler)
                    {
                        m_postProcessHandler = child as IPostProcessHandler;
                    }
                }
            }
        }

        public IAudioHanlder AudioHanlder
        {
            get
            {
                return m_audioHanlder;
            }
        }
        public IBackgroundHandler BackgroundHandler
        {
            get
            {
                return m_backgroundHandler;
            }
        }
        public IBranchHandler BranchHandler
        {
            get
            {
                return m_branchHandler;
            }
        }
        public ICharacterHandler CharacterHandler
        {
            get
            {
                return m_characterHandler;
            }
        }
        public ILineHandler LineHandler
        {
            get
            {
                return m_lineHandler;
            }
        }
        public ICameraEffectHandler CameraEffectHandler
        {
            get
            {
                return m_cameraEffectHandler;
            }
        }
        public ICGEffectHandler CGEffectHandler
        {
            get
            {
                return m_cgEffectHandler;
            }
        }
        public ICustomEffectHandler CustomEffectHandler
        {
            get
            {
                return m_customEffectHandler;
            }
        }
        public IPropEffectHandler PropEffectHandler
        {
            get
            {
                return m_propEffectHandler;
            }
        }
        public IPostProcessHandler PostProcessHandler
        {
            get
            {
                return m_postProcessHandler;
            }
        }

        internal HandlerPrefabPathTable HandlerPathTable
        {
            get
            {
                return m_handlerPathTable;
            }
        }


        [ContextMenu(nameof(ConstructScreenSettings))]
        public void ConstructScreenSettings()
        {
            if(!Application.isEditor)
            {
                return;
            }

            if(m_handlerPathTable == null)
            {
                Debug.LogError($"{nameof(HandlerPrefabPathTable)} is not setted");
                return;
            }

            int childCount = transform.childCount;
            for(int index = childCount - 1; index >= 0; index--)
            {
                var child = transform.GetChild(index);
                if(child.GetComponent<IVisualWaveHandler>() != null)
                {
                    DestroyImmediate(child.gameObject);
                }
            }

            try
            {
                (Instantiate(Resources.Load(m_handlerPathTable.AudioHandlerPath), transform) as GameObject).name = Path.GetFileName(m_handlerPathTable.AudioHandlerPath);
            }
            catch
            {
                Debug.LogWarning($"{nameof(IAudioHanlder)} is not created");
            }

            try
            {
                (Instantiate(Resources.Load(m_handlerPathTable.BackgroundHandlerPath), transform) as GameObject).name = Path.GetFileName(m_handlerPathTable.BackgroundHandlerPath);
            }
            catch
            {
                Debug.LogWarning($"{nameof(IBackgroundHandler)} is not created");
            }
            
            try
            {
                (Instantiate(Resources.Load(m_handlerPathTable.BranchHandlerPath), transform) as GameObject).name = Path.GetFileName(m_handlerPathTable.BranchHandlerPath);
            }
            catch
            {
                Debug.LogWarning($"{nameof(IBranchHandler)} is not created");
            }
            
            try
            {
                (Instantiate(Resources.Load(m_handlerPathTable.CharacterHandlerPath), transform) as GameObject).name = Path.GetFileName(m_handlerPathTable.CharacterHandlerPath);
            }
            catch
            {
                Debug.LogWarning($"{nameof(ICharacterHandler)} is not created");
            }
            
            try
            {
                (Instantiate(Resources.Load(m_handlerPathTable.LineHandlerPath), transform) as GameObject).name = Path.GetFileName(m_handlerPathTable.LineHandlerPath);
            }
            catch
            {
                Debug.LogWarning($"{nameof(ILineHandler)} is not created");
            }
            
            try
            {
                (Instantiate(Resources.Load(m_handlerPathTable.CameraEffectHandlerPath), transform) as GameObject).name = Path.GetFileName(m_handlerPathTable.CameraEffectHandlerPath);
            }
            catch
            {
                Debug.LogWarning($"{nameof(ICameraEffectHandler)} is not created");
            }
            
            try
            {
                (Instantiate(Resources.Load(m_handlerPathTable.CGEffectHanderPath), transform) as GameObject).name = Path.GetFileName(m_handlerPathTable.CGEffectHanderPath);
            }
            catch
            {
                Debug.LogWarning($"{nameof(ICGEffectHandler)} is not created");
            }
            
            try
            {
                (Instantiate(Resources.Load(m_handlerPathTable.CustomEffectHanderPath), transform) as GameObject).name = Path.GetFileName(m_handlerPathTable.CustomEffectHanderPath);
            }
            catch
            {
                Debug.LogWarning($"{nameof(ICustomEffectHandler)} is not created");
            }
            
            try
            {
                (Instantiate(Resources.Load(m_handlerPathTable.PropEffectHandlerPath), transform) as GameObject).name = Path.GetFileName(m_handlerPathTable.PropEffectHandlerPath);
            }
            catch
            {
                Debug.LogWarning($"{nameof(IPropEffectHandler)} is not created");
            }
            
            try
            {
                (Instantiate(Resources.Load(m_handlerPathTable.PostProcessHandlerPath), transform) as GameObject).name = Path.GetFileName(m_handlerPathTable.PostProcessHandlerPath);
            }
            catch
            {
                Debug.LogWarning($"{nameof(IPostProcessHandler)} is not created");
            }
        }

        internal void Dispose()
        {
            m_audioHanlder.Dispose();
            m_backgroundHandler.Dispose();
            m_branchHandler.Dispose();
            m_characterHandler.Dispose();
            m_lineHandler.Dispose();
            m_cameraEffectHandler.Dispose();
            m_cgEffectHandler.Dispose();
            m_customEffectHandler.Dispose();
            m_propEffectHandler.Dispose();
            m_postProcessHandler.Dispose();
        }

        internal void ResetScreen()
        {
            m_audioHanlder.ResetElements();
            m_backgroundHandler.ResetElements();
            m_branchHandler.ResetElements();
            m_characterHandler.ResetElements();
            m_lineHandler.ResetElements();
            m_cameraEffectHandler.ResetElements();
            m_cgEffectHandler.ResetElements();
            m_customEffectHandler.ResetElements();
            m_propEffectHandler.ResetElements();
            m_postProcessHandler.ResetElements();
        }
    }
}