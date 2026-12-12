using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using UnityEngine;


namespace VisualWaveUnityLib
{
    [CreateAssetMenu(fileName = "BasesPrefabPathTable", menuName = "VisualWave/BasesPrefab")]
    public sealed class BasesPrefabPathTable : ScriptableObject
    {
        public string BasesPath = "VisualWave/Bases/VisualWaveBase";
    }
}