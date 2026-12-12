using System;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace VisualWaveCoreLib
{
    public sealed class GlobalVariableDesc
    {
        public enum GlobalVariableType
        {
            Integer,
            RealNumber,
            String,
            Boolean
        }


        [JsonProperty] public GlobalVariableType Type { get; internal set; }
        [JsonProperty] public string Identifier { get; internal set; }
        [JsonProperty] public object Value { get; internal set; }
    }
    public struct LanguageIdentifierDesc
    {
        public string Identifier { get; internal set; }
    }

    public static class GlobalVariableExtension
    {
        public static int GetValue_Int(this GlobalVariableDesc self)
        {
            if(self.Type != GlobalVariableDesc.GlobalVariableType.Integer)
            {
                throw new ArgumentException("GlobalVariableExtension.GetValue_Int : Wrong Value Conversion");
            }

            return (int)self.Value;
        }
        public static double GetValue_RealNumber(this GlobalVariableDesc self)
        {
            if (self.Type != GlobalVariableDesc.GlobalVariableType.RealNumber)
            {
                throw new ArgumentException("GlobalVariableExtension.GetValue_RealNumber : Wrong Value Conversion");
            }

            return (double)self.Value;
        }
        public static string GetValue_String(this GlobalVariableDesc self)
        {
            if (self.Type != GlobalVariableDesc.GlobalVariableType.String)
            {
                throw new ArgumentException("GlobalVariableExtension.GetValue_String : Wrong Value Conversion");
            }

            return (string)self.Value;
        }
        public static bool GetValue_Bool(this GlobalVariableDesc self)
        {
            if (self.Type != GlobalVariableDesc.GlobalVariableType.Integer)
            {
                throw new ArgumentException("GlobalVariableExtension.GetValue_Bool : Wrong Value Conversion");
            }

            return (bool)self.Value;
        }

        public static void SetValue(this GlobalVariableDesc self, object value)
        {
            self.Value = value;
        }
    }
}