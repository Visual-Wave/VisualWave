using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace VisualWaveCoreLib
{
    public struct ScenarioScene
    {
        public string RouteName { get; internal set; }
        public UInt64 ID { get; internal set; }

        public string[] Lines { get; internal set; }
    }
}