using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace TableAdapter
{
    public class BinaryFileTableAdapter : ITableStorage
    {
        private readonly BinaryFileStorage binaryStorage;

        public BinaryFileTableAdapter(BinaryFileStorage s)
        {
            binaryStorage = s;
        }

        public void Save(DataGridView grid, string path)
        {
            using MemoryStream ms = new MemoryStream();
            using (BinaryWriter writer = new BinaryWriter(ms, Encoding.UTF8, leaveOpen: true))
            {
                int colCount = grid.Columns.Count;
                writer.Write(colCount);

                for (int c = 0; c < colCount; c++)
                {
                    writer.Write(grid.Columns[c].HeaderText ?? string.Empty);
                }

                List<DataGridViewRow> dataRows = new List<DataGridViewRow>();
                foreach (DataGridViewRow row in grid.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        dataRows.Add(row);
                    }
                }

                writer.Write(dataRows.Count);

                foreach (DataGridViewRow row in dataRows)
                {
                    for (int c = 0; c < colCount; c++)
                    {
                        string val = row.Cells[c].Value?.ToString() ?? string.Empty;
                        writer.Write(val);
                    }
                }
            }

            binaryStorage.WriteBytes(path, ms.ToArray());
        }

        public void Load(DataGridView grid, string path)
        {
            byte[] data = binaryStorage.ReadBytes(path);

            grid.Rows.Clear();
            grid.Columns.Clear();

            if (data.Length == 0)
            {
                return;
            }

            using MemoryStream ms = new MemoryStream(data);
            using BinaryReader reader = new BinaryReader(ms, Encoding.UTF8);

            int colCount = reader.ReadInt32();
            for (int c = 0; c < colCount; c++)
            {
                string header = reader.ReadString();
                grid.Columns.Add($"Col{c}", header);
            }

            int rowCount = reader.ReadInt32();
            for (int r = 0; r < rowCount; r++)
            {
                object[] rowValues = new object[colCount];
                for (int c = 0; c < colCount; c++)
                {
                    rowValues[c] = reader.ReadString();
                }
                grid.Rows.Add(rowValues);
            }
        }
    }
}
