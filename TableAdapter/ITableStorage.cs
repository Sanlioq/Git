using System.Windows.Forms;

namespace TableAdapter
{
    public interface ITableStorage
    {
        void Save(DataGridView grid, string path);
        void Load(DataGridView grid, string path);
    }
}
