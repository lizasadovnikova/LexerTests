using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LexerTestProj
{
    public interface IFileReader
    {
        bool Exists(string filePath);
        string ReadAllText(string filePath);
    }

    public class PhysicalFileReader : IFileReader
    {
        public bool Exists(string filePath) => System.IO.File.Exists(filePath);
        public string ReadAllText(string filePath) => System.IO.File.ReadAllText(filePath);
    }
}
