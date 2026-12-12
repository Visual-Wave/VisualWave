using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace VisualWaveCoreLib
{
    internal static class FileExtractor
    {
        internal static List<string> FindFileList(in string searchBasePath, in string fileExtention)
        {
            var fileList = new List<string>();
            if(Directory.Exists(searchBasePath))
            {
                var files = Directory.GetFiles(searchBasePath, $"*{fileExtention}", SearchOption.AllDirectories);
                fileList.AddRange(files);
                return fileList;
            }
            else
            {
                return null;
            }
        }
    }
}