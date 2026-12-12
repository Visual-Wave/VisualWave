using CommonUtilLib.ThreadSafe;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;


namespace VisualWaveCoreLib
{
    internal sealed class SaveDataBuffer : SingleTon<SaveDataBuffer>
    {
        private string m_rawDataPath = string.Empty;
        private string m_curSavePath = string.Empty;

        //private (SaveDataMetaData, SaveData)? m_saveData = null;
        private SaveDataMetaData m_metaData = null;
        private SaveData m_saveData = null;

        private (string RouteName, ulong ID)? m_defaultSceneID = null;

        private Type m_additionalMetaDataType = null;
        private Type m_additionalDataType = null;


        //internal (SaveDataMetaData, SaveData)? SaveData
        //{
        //    get
        //    {
        //        return m_saveData;
        //    }
        //}
        internal SaveDataMetaData MetaData
        {
            get
            {
                return m_metaData;
            }
        }
        internal SaveData SaveData
        {
            get
            {
                return m_saveData;
            }
        }
        //internal (SaveDataMetaData MetaData, SaveData Data)? CurSaveData
        //{
        //    get
        //    {
        //        if(m_curSaveData == -1)
        //        {
        //            return null;
        //        }

        //        return m_saveDatas[m_curSaveData];
        //    }
        //    set
        //    {
        //        if(m_curSaveData == -1)
        //        {
        //            return;
        //        }
        //        else if (!value.HasValue)
        //        {
        //            return;
        //        }

        //        m_saveDatas[m_curSaveData] = value.Value;
        //    }
        //}

        private string NewPath
        {
            get
            {
                return System.IO.Path.Combine(m_rawDataPath, "SaveData_" + Guid.NewGuid().ToString()) + ".json";
            }
        }

        internal string[] GetSaveDataPaths()
        {
            if (m_rawDataPath == string.Empty)
            {
                return null;
            }

            var paths = Directory.GetFiles(m_rawDataPath, "SaveData_*.json");
            Dictionary<string, SaveDataMetaData> metaDataTable = new Dictionary<string, SaveDataMetaData>();
            foreach (var path in paths)
            {
                string jsonText = File.ReadAllText(path);
                var data = JsonConvert.DeserializeObject<(SaveDataMetaData, SaveData)>(jsonText);

                metaDataTable.Add(path, data.Item1);
            }

            return metaDataTable
                .OrderByDescending(kvp => kvp.Value.DateTime)
                .Select(kvp => kvp.Key)
                .ToArray();
        }

        #region Load/Save/Add/Delete/Clear
        internal void SetRawDataPath(in string path)
        {
            m_rawDataPath = path;
        }

        internal void SetDefaultSceneID(in (string RouteName, ulong ID) defaultSceneID)
        {
            m_defaultSceneID = defaultSceneID;
        }

        internal void SetAdditionalMetaDataType(in Type additionalMetaDataType)
        {
            m_additionalMetaDataType = additionalMetaDataType;
        }
        internal void SetAdditionalDataType(in Type additionalDataType)
        {
            m_additionalDataType = additionalDataType;
        }

        internal void TryLoadData(in string saveFilePath)
        {
            if(m_defaultSceneID == null)
            {
                throw VWRuntimeExceptionHelper.PostGenaralError("You must initialize the Default Scene ID in advance using SetDefaultSceneID().");
            }

            if (saveFilePath == string.Empty)
            {
                m_metaData = new SaveDataMetaData()
                {
                    DateTime = DateTime.Now,
                    AdditionalData = Activator.CreateInstance(m_additionalMetaDataType),
                };
                m_saveData = new SaveData()
                {
                    SceneID = m_defaultSceneID.Value,
                    LineIndex = 0,
                    GlobalVariables = SystemResourceInterface.GetGlobalVariableDescs().ToList(),
                    AdditionalData = Activator.CreateInstance(m_additionalDataType),
                    PassedScenes = new List<(string RouteName, ulong ID)>()
                };

                //m_saveData = (new SaveDataMetaData()
                //    {
                //        DateTime = DateTime.Now,
                //        AdditionalData = Convert.ChangeType(null, m_additionalMetaDataType),
                //    },
                //    new SaveData()
                //    {
                //        SceneID = m_defaultSceneID.Value,
                //        LineIndex = 0,
                //        GlobalVariables = SystemResourceInterface.GetGlobalVariableDescs().ToList(),
                //        AdditionalData = Convert.ChangeType(null, m_additionalMetaDataType)
                //    });

                return;
            }

            string jsonText = File.ReadAllText(saveFilePath);
            var data = JsonConvert.DeserializeObject<(SaveDataMetaData, SaveData)>(jsonText);
            m_metaData = data.Item1;
            m_saveData = data.Item2;

            // AdditionalData is declared as object, so it comes back as a JObject until it is given its type.
            m_metaData.AdditionalData = ToDeclaredType(m_metaData.AdditionalData, m_additionalMetaDataType);
            m_saveData.AdditionalData = ToDeclaredType(m_saveData.AdditionalData, m_additionalDataType);
            if (m_saveData.PassedScenes == null)
            {
                m_saveData.PassedScenes = new List<(string RouteName, ulong ID)>();
            }
            RestoreGlobalVariables(m_saveData);

            m_curSavePath = saveFilePath;
        }

        private static object ToDeclaredType(object value, Type type)
        {
            JToken token = value as JToken;
            return token != null && type != null ? token.ToObject(type) : value;
        }

        // Puts the saved values back into the running game, then keeps pointing at the live variables
        // so that the next save records what they hold then.
        private static void RestoreGlobalVariables(SaveData saveData)
        {
            if (saveData.GlobalVariables != null)
            {
                foreach (var saved in saveData.GlobalVariables)
                {
                    if (saved.Value != null)
                    {
                        SystemResourceInterface.SetGlobalVariableValue(saved.Identifier, saved.Value.ToString());
                    }
                }
            }
            saveData.GlobalVariables = SystemResourceInterface.GetGlobalVariableDescs().ToList();
        }

        internal void TrySaveAsFile()
        {
            if(m_metaData == null || m_saveData == null)
            {
                return;
            }

            m_curSavePath = NewPath;
            TrySaveData();
        }
        internal bool TrySaveData()
        {
            if (m_curSavePath == string.Empty || m_metaData == null || m_saveData == null)
            {
                return false;
            }

            string directory = Path.GetDirectoryName(m_rawDataPath);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            m_metaData.DateTime = DateTime.Now;

            string json = JsonConvert.SerializeObject((m_metaData, m_saveData));
            File.WriteAllText(m_curSavePath, json);

            return true;
        }

        //internal bool TryAddSaveData(SaveDataMetaData metaData, in SaveData saveData)
        //{
        //    if (m_saveDatas.Any(sd => sd.Item1 == metaData))
        //    {
        //        return false;
        //    }

        //    m_saveDatas.Add((metaData, saveData));
        //    return true;
        //}
        //internal bool TryDeleteSaveData(SaveDataMetaData metaData)
        //{
        //    int index = m_saveDatas.FindIndex(sd => sd.Item1.Equals(metaData));
        //    if (index == -1)
        //    {
        //        return false;
        //    }

        //    m_saveDatas.RemoveAt(index);
        //    return true;
        //}

        //internal void ClearSaveData()
        //{
        //    m_saveDatas.Clear();
        //}
        #endregion

        #region Utils
        //internal void AvoidSelectedSaveData()
        //{
        //    TrySaveData();

        //    m_curSaveData = -1;
        //}
        //internal bool TrySelectSaveData(SaveDataMetaData metaData)
        //{
        //    if(m_curSaveData != -1)
        //    {
        //        return false;
        //    }
        //    else if(!m_saveDatas.Any(sd => sd.Item1 == metaData))
        //    {
        //        return false;
        //    }

        //    m_curSaveData = metaData.GetHashCode();

        //    return true;
        //}
        #endregion

        protected override void Dispose(bool bisDisposing)
        {
            m_rawDataPath = string.Empty;

            //m_saveDatas.Clear();
            //m_saveDatas = null;
        }
    }
}