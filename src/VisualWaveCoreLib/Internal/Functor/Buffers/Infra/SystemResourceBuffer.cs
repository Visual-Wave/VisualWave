using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CommonUtilLib.ThreadSafe;


namespace VisualWaveCoreLib
{
    /// <summary>
    /// *.vwsmr에 존재하지는 않지만, 시스템에서 사용하는 리소스에 대한 ID(Identifier에 대한 Hash Code)
    /// </summary>
    using SystemResourceID = UInt64;


    internal sealed class SystemResourceBuffer : SingleTon<SystemResourceBuffer>
    {
        private Dictionary<SystemResourceID, GlobalVariableDesc> m_globalVariableTable = new Dictionary<SystemResourceID, GlobalVariableDesc>();
        private Dictionary<SystemResourceID, LanguageIdentifierDesc> m_reservedIdentifierTable = new Dictionary<SystemResourceID, LanguageIdentifierDesc>();

        private bool m_bisLoaded = false;


        public SystemResourceBuffer()
        {

        }

        internal bool BIsLoaded
        {
            get
            {
                return m_bisLoaded;
            }
            set
            {
                m_bisLoaded = value;
            }
        }

        internal GlobalVariableDesc[] GlobalVariables
        {
            get
            {
                return m_globalVariableTable.Values.ToArray();
            }
        }
        internal LanguageIdentifierDesc[] Languages
        {
            get
            {
                return m_reservedIdentifierTable.Values.ToArray();
            }
        }

        internal void ClearBuffer()
        {
            m_globalVariableTable.Clear();
            m_reservedIdentifierTable.Clear();

            m_bisLoaded = false;
        }

        internal GlobalVariableDesc GetGlobalVariableDesc(in string identifier)
        {
            SystemResourceID id = (SystemResourceID)identifier.GetHashCode();
            if (m_globalVariableTable.TryGetValue(id, out var desc))
            {
                return desc;
            }

            return null;
        }
        internal LanguageIdentifierDesc? GetLanguageIdentifierDesc(in string identifier)
        {
            SystemResourceID id = (SystemResourceID)identifier.GetHashCode();
            if (m_reservedIdentifierTable.TryGetValue(id, out var desc))
            {
                return desc;
            }

            return null;
        }

        internal bool BSetGlobalVariableValue(in string identifier, in string value)
        {
            SystemResourceID id = (SystemResourceID)identifier.GetHashCode();
            if (m_globalVariableTable.TryGetValue(id, out var desc)
                && BTryConvertGlobalVariableValue(desc.Type, value, out object converted))
            {
                desc.Value = converted;
                return true;
            }
            return false;
        }

        // The value arrives as text. Conditions and Plus/Minus unbox it, so it must keep the declared type.
        private static bool BTryConvertGlobalVariableValue(GlobalVariableDesc.GlobalVariableType type, string value, out object converted)
        {
            converted = null;
            if (value == null)
            {
                return false;
            }
            string text = value.Replace("\"", string.Empty);

            switch (type)
            {
                case GlobalVariableDesc.GlobalVariableType.Integer:
                    if (!int.TryParse(text, out int integer))
                    {
                        return false;
                    }
                    converted = integer;
                    return true;

                case GlobalVariableDesc.GlobalVariableType.RealNumber:
                    if (!double.TryParse(text, out double real))
                    {
                        return false;
                    }
                    converted = real;
                    return true;

                case GlobalVariableDesc.GlobalVariableType.Boolean:
                    if (!bool.TryParse(text, out bool boolean))
                    {
                        return false;
                    }
                    converted = boolean;
                    return true;

                default:
                    converted = text;
                    return true;
            }
        }

        internal void AddGlobalVariable(GlobalVariableDesc desc)
        {
            var id = (SystemResourceID)desc.Identifier.GetHashCode();
            m_globalVariableTable.Add(id, desc);
        }
        internal void AddLanguageIdentifier(LanguageIdentifierDesc desc)
        {
            var id = (SystemResourceID)desc.Identifier.GetHashCode();
            m_reservedIdentifierTable.Add(id, desc);
        }

        protected override void Dispose(bool bisDisposing)
        {
            if(bisDisposing)
            {

            }
        }
    }
}