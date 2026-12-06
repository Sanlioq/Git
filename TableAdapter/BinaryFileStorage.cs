using System.IO;

namespace TableAdapter
{
    public class BinaryFileStorage
    {
        public void WriteBytes(string path, byte[] data)
        {
            File.WriteAllBytes(path, data);
        }

        public byte[] ReadBytes(string path)
        {
            return File.ReadAllBytes(path);
        }
    }
}
