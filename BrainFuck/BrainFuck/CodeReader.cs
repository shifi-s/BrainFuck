using System;
using System.IO;

namespace BrainFuck
{
    public class CodeReader
    {
        public CodeReader()
        {

        }

        public static string ReadCode(string filePath)
        {
            if (!filePath.Contains('\\'))
                filePath = Path.Combine(Environment.CurrentDirectory, filePath);
            if (!File.Exists(filePath))
                throw new FileNotFoundException("File not found.", filePath);
            return File.ReadAllText(filePath);
        }
    }
}
