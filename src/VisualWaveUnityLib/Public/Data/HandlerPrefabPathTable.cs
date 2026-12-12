using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using UnityEngine;


namespace VisualWaveUnityLib
{
    [CreateAssetMenu(fileName = "HandlerPrefabPathTable", menuName = "VisualWave/HandlerPrefab")]
    public sealed class HandlerPrefabPathTable : ScriptableObject
    {
        [Header(nameof(AudioHandlerPath))]
        public string AudioHandlerPath = "VisualWave/Handlers/DefaultAudioHandler";

        [Header(nameof(BackgroundHandlerPath))]
        public string BackgroundHandlerPath = "VisualWave/Handlers/DefaultBackgroundHandler";

        [Header(nameof(BranchHandlerPath))]
        public string BranchHandlerPath = "VisualWave/Handlers/DefaultBranchHandler";

        [Header(nameof(CharacterHandlerPath))]
        public string CharacterHandlerPath = "VisualWave/Handlers/DefaultCharacterHandler";

        [Header(nameof(LineHandlerPath))]
        public string LineHandlerPath = "VisualWave/Handlers/DefaultLineHandler";
        public string LineBackgroundHandlerPath = "VisualWave/Handlers/DefaultLineBackgroundHandler";
        public string LineItemHandlerPath = "VisualWave/Handlers/DefaultLineItemHandler";

        [Header(nameof(CameraEffectHandlerPath))]
        public string CameraEffectHandlerPath = "VisualWave/Handlers/DefaultCameraEffectHandler";

        [Header(nameof(CGEffectHanderPath))]
        public string CGEffectHanderPath = "VisualWave/Handlers/DefaultCGEffectHandler";

        [Header(nameof(CustomEffectHanderPath))]
        public string CustomEffectHanderPath = "VisualWave/Handlers/DefaultCustomEffectHandler";

        [Header(nameof(PropEffectHandlerPath))]
        public string PropEffectHandlerPath = "VisualWave/Handlers/DefaultPropEffectHandler";

        [Header(nameof(PostProcessHandlerPath))]
        public string PostProcessHandlerPath = "VisualWave/Handlers/DefaultPostProcessHandler";
    }
}