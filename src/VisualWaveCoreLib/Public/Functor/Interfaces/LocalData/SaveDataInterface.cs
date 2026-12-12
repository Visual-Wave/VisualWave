using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace VisualWaveCoreLib
{
    public static class SaveDataInterface
    {
        public static string[] GetSaveDataPaths()
        {
            return SaveDataBuffer.Instance.GetSaveDataPaths();
        }

        #region Cur Save Data
        //public static List<(SaveDataMetaData MetaData, SaveData Data)> GetSaveDatas()
        //{
        //    return SaveDataBuffer.Instance.SaveDatas;
        //}
        //public static (SaveDataMetaData MetaData, SaveData Data)? GetCurSaveData()
        //{
        //    return SaveDataBuffer.Instance.CurSaveData;
        //}
        //public static void SetCurSaveData(in (SaveDataMetaData MetaData, SaveData Data) saveData)
        //{
        //    SaveDataBuffer.Instance.CurSaveData = saveData;
        //}

        //public static (SaveDataMetaData, SaveData)? GetCurSaveData()
        //{
        //    return SaveDataBuffer.Instance.SaveData;
        //}

        public static SaveDataMetaData GetMetaData()
        {
            return SaveDataBuffer.Instance.MetaData;
        }
        public static SaveData GetSaveData()
        {
            return SaveDataBuffer.Instance.SaveData;
        }
        #endregion

        #region Load/Save/Add/Delete
        public static void SetRawDataPath(in string path)
        {
            SaveDataBuffer.Instance.SetRawDataPath(path);
        }

        public static void SetDefaultSceneID(in (string, UInt64) defaultSceneID)
        {
            SaveDataBuffer.Instance.SetDefaultSceneID(defaultSceneID);
        }
        
        public static void SetAdditionalMetaDataType(in Type additionalMetaDataType)
        {
            SaveDataBuffer.Instance.SetAdditionalMetaDataType(additionalMetaDataType);
        }
        public static void SetAdditionalDataType(in Type additionalDataType)
        {
            SaveDataBuffer.Instance.SetAdditionalDataType(additionalDataType);
        }

        public static void TryLoadData(in string saveFilePath)
        {
            SaveDataBuffer.Instance.TryLoadData(saveFilePath);
        }
        /// <summary>
        /// TrySaveData automatically updates the DateTime information of the currently selected save.
        /// </summary>
        public static void TrySaveAsFile()
        {
            SaveDataBuffer.Instance.TrySaveAsFile();
        }
        public static bool TrySaveData()
        {
            return SaveDataBuffer.Instance.TrySaveData();
        }

        //public static bool TryAddSaveData(in SaveDataMetaData metaData, in SaveData data)
        //{
        //    return SaveDataBuffer.Instance.TryAddSaveData(metaData, data);
        //}
        //public static bool TryDeleteSaveData(in SaveDataMetaData metaData)
        //{
        //    return SaveDataBuffer.Instance.TryDeleteSaveData(metaData);
        //}

        //public static void ClearSaveData()
        //{
        //    SaveDataBuffer.Instance.ClearSaveData();
        //}
        #endregion

        #region Utils
        public static void TryAddPassedScene(in (string RouteName, ulong ID) target)
        {
            if(!SaveDataBuffer.Instance.SaveData.PassedScenes.Contains(target))
            {
                SaveDataBuffer.Instance.SaveData.PassedScenes.Add(target);
            }
        }
        //public static void AvoidSelectedSaveData()
        //{
        //    SaveDataBuffer.Instance.AvoidSelectedSaveData();
        //}
        //public static bool TrySelectSaveData(in SaveDataMetaData metaData)
        //{
        //    return SaveDataBuffer.Instance.TrySelectSaveData(metaData);
        //}
        #endregion
    }
}