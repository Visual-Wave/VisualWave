using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace VisualWaveCoreLib
{
    public static class SettingDataInterface
    {
        public static SettingData GetData()
        {
            return SettingDataBuffer.Instance.Data;
        }

        #region Load/Save
        public static void SetRawDataPath(in string path)
        {
            SettingDataBuffer.Instance.SetRawDataPath(path);
        }

        public static void SetAdditionalDataType(in Type additionalDataType)
        {
            SettingDataBuffer.Instance.SetAdditionalDataType(additionalDataType);
        }

        public static bool TryLoadData()
        {
            return SettingDataBuffer.Instance.TryLoadData();
        }
        public static bool TrySaveData()
        {
            return SettingDataBuffer.Instance.TrySaveData();
        }
        #endregion
    }
}