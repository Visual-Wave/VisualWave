using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace VisualWaveCoreLib
{
    public class VWParseException : Exception
    {
        public VWParseException()
        {
        }
        public VWParseException(string message) : base(message)
        {
        }
        public VWParseException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }

    public class VWRuntimeException : Exception
    {
        public VWRuntimeException()
        {
        }
        public VWRuntimeException(string message) : base(message)
        {
        }
        public VWRuntimeException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }

    public static class VWParseExceptionHelper
    {
        public static VWParseException PostFileSearchError(in string searchBasePath, in string fileExtention)
        {
            return new VWParseException($"Error : No {fileExtention} file found in {searchBasePath}");
        }
        public static VWParseException PostLineParseError(in string errorLineContent, in string filePath, in int lineNumber)
        {
            return new VWParseException($"Error : {errorLineContent}\n(File: {filePath}, Line: {lineNumber})");
        }
    }

    public static class VWRuntimeExceptionHelper
    {
        public static VWRuntimeException PostScenarioError(in (string, UInt64) sceneID, in int lineIndex)
        {
            return new VWRuntimeException($"Error : No {lineIndex}'(st/nd/th) line found in [{sceneID.Item1}, {sceneID.Item2.ToString()}] scenario file");
        }
        public static VWRuntimeException PostJumpError(in (string, UInt64) sceneID, in int lineIndex)
        {
            return new VWRuntimeException($"Error : There's no sceneID[{sceneID.Item1}, {sceneID.Item2.ToString()}] or lineIndex[{lineIndex.ToString()}]");
        }
        public static VWRuntimeException PostGenaralError(in string error)
        {
            return new VWRuntimeException($"Error : {error}");
        }
    }
}