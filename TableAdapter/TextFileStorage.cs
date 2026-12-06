using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace TableAdapter
{
    public class TextFileStorage
    {
        public void WriteTextLines(string path, List<string> lines)
        {
            File.WriteAllLines(path, lines, Encoding.UTF8);
        }

        public List<string> ReadTextLines(string path)
        {
            return File.ReadAllLines(path, Encoding.UTF8).ToList();
        }
    }
}
