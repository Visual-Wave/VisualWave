using UnityEngine;
using VisualWaveUnityLib;

namespace VisualWave.Starter
{
    // PostProcess_: the starter only reports them. Replace this handler with your own effect.
    public sealed class StarterPostProcessHandler : IPostProcessHandler
    {
        public override void ExecuteScenarioLine(in string line)
        {
            base.ExecuteScenarioLine(line);
            Debug.Log($"[VisualWave] No starter effect for: {line.Trim()}");
        }

        public override void ResetElements()
        {
        }

        public override void Dispose()
        {
        }
    }
}
