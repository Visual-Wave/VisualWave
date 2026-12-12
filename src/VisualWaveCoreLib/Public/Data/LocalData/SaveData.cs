using System;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace VisualWaveCoreLib
{
    public sealed class SaveDataMetaData
    {
        [JsonProperty] public DateTime DateTime { get; internal set; }

        [JsonProperty] public object AdditionalData { get; internal set; }


        public override bool Equals(object obj)
        {
            if (obj is SaveDataMetaData)
            {
                var temp = (SaveDataMetaData)obj;
                return this.DateTime == temp.DateTime && ((this.AdditionalData == null && temp.AdditionalData == null) || (this.AdditionalData != null && this.AdditionalData.Equals(temp.AdditionalData)));
            }
            return false;
        }
        public override int GetHashCode()
        {
            return this.DateTime.GetHashCode() ^ (this.AdditionalData != null ? this.AdditionalData.GetHashCode() : 0);
        }
        public static bool operator ==(SaveDataMetaData left, SaveDataMetaData right)
        {
            return left.Equals(right);
        }
        public static bool operator !=(SaveDataMetaData left, SaveDataMetaData right)
        {
            return !(left == right);
        }
    }

    public sealed class SaveData
    {
        [JsonProperty] public (string RouteName, ulong ID) SceneID { get; internal set; }
        [JsonProperty] public int LineIndex { get; internal set; }

        [JsonProperty] public List<GlobalVariableDesc> GlobalVariables { get; internal set; }

        [JsonProperty] public List<(string RouteName, ulong ID)> PassedScenes { get; internal set; }

        [JsonProperty] public object AdditionalData { get; internal set; }
    }

    public static class SaveDataMetaDataExtension
    {
        public static void SetDateTime(this SaveDataMetaData metaData, in DateTime dateTime)
        {
            metaData.DateTime = dateTime;
        }
        public static void SetAdditionalData(this SaveDataMetaData metaData, in object additionalData, in Type additionalDataType)
        {
            metaData.AdditionalData = Convert.ChangeType(additionalData, additionalDataType);
        }
    }
    public static class SaveDataExtionsion
    {
        public static object GetGlobalVariable(this SaveData saveData, in string name)
        {
            foreach(var item in saveData.GlobalVariables)
            {
                if(item.Identifier == name)
                {
                    return item.Value;
                }
            }
            return null;
        }

        public static void SetSceneID(this SaveData saveData, in (string, UInt64) sceneID)
        {
            saveData.SceneID = sceneID;
        }
        public static void SetLineIndex(this SaveData saveData, in int lineIndex)
        {
            saveData.LineIndex = lineIndex;
        }
        public static void SetAdditionalData(this SaveData saveData, in object additionalData, in Type additionalDataType)
        {
            saveData.AdditionalData = Convert.ChangeType(additionalData, additionalDataType);
        }
    }
}