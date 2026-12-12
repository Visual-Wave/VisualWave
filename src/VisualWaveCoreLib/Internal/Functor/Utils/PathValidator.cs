using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace VisualWaveCoreLib
{
    internal static class PathValidator
    {
        internal static bool BIsValidFilePathFormat(in string path, in string[] targetExtentions)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return false;
            }

            if (path.IndexOfAny(Path.GetInvalidPathChars()) >= 0)
            {
                return false;
            }

            string fileName = Path.GetFileName(path);
            if (fileName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            {
                return false;
            }

            if (!Path.HasExtension(path))
            {
                return false;
            }

            if(!targetExtentions.Contains(Path.GetExtension(path)))
            {
                return false;
            }

            return true;
        }
    }
}