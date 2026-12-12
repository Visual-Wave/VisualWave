using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace VisualWaveUnityLib
{
    public interface IVisualWaveHandler : IDisposable
    {
        void ExecuteScenarioLine(in string line);

        void ResetElements();
    }
}