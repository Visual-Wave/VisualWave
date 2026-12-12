using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using UnityEngine;


namespace VisualWaveUnityLib
{
    [CreateAssetMenu(fileName = "RawDataPathTable", menuName = "VisualWave/RawDataPathTable")]
    public sealed class RawDataPathTable : ScriptableObject
    {
        public string SettingDataPath = "VisualWave/RawData/SettingData";
        public string SaveDataPath = "VisualWave/RawData/SaveData";
    }
}