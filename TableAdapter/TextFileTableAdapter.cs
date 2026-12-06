using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;

namespace TableAdapter
{
    public class TextFileTableAdapter : ITableStorage
    {
        private readonly TextFileStorage textStorage;

        public TextFileTableAdapter(TextFileStorage s)
        {
            textStorage = s;
        }

        public void Save(DataGridView grid, string path)
        {
            List<string> lines = new List<string>();

            List<string> headers = new List<string>();
            foreach (DataGridViewColumn col in grid.Columns)
            {
                headers.Add(EscapeCell(col.HeaderText));
            }
            lines.Add(string.Join("\t", headers));

            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.IsNewRow)
                {
                    continue;
                }

                List<string> cells = new List<string>();
                for (int i = 0; i < grid.Columns.Count; i++)
                {
                    string val = row.Cells[i].Value?.ToString() ?? string.Empty;
                    cells.Add(EscapeCell(val));
                }
                lines.Add(string.Join("\t", cells));
            }

            textStorage.WriteTextLines(path, lines);
        }

        public void Load(DataGridView grid, string path)
        {
            List<string> lines = textStorage.ReadTextLines(path);

            grid.Rows.Clear();
            grid.Columns.Clear();

            if (lines.Count == 0)
            {
                return;
            }

            string[] headers = lines[0].Split('\t');
            for (int i = 0; i < headers.Length; i++)
            {
                string headerText = UnescapeCell(headers[i]);
                grid.Columns.Add($"Col{i}", headerText);
            }

            for (int r = 1; r < lines.Count; r++)
            {
                string[] parts = lines[r].Split('\t');
                object[] rowValues = new object[headers.Length];
                for (int c = 0; c < headers.Length; c++)
                {
                    rowValues[c] = c < parts.Length ? UnescapeCell(parts[c]) : string.Empty;
                }
                grid.Rows.Add(rowValues);
            }
        }

        private static string EscapeCell(string value)
        {
            return value
                .Replace("\\", "\\\\")
                .Replace("\t", "\\t")
                .Replace("\r", "\\r")
                .Replace("\n", "\\n");
        }

        private static string UnescapeCell(string value)
        {
            StringBuilder sb = new StringBuilder(value.Length);
            for (int i = 0; i < value.Length; i++)
            {
                if (value[i] == '\\' && i + 1 < value.Length)
                {
                    char next = value[i + 1];
                    if (next == 't') { sb.Append('\t'); i++; }
                    else if (next == 'r') { sb.Append('\r'); i++; }
                    else if (next == 'n') { sb.Append('\n'); i++; }
                    else if (next == '\\') { sb.Append('\\'); i++; }
                    else { sb.Append(value[i]); }
                }
                else
                {
                    sb.Append(value[i]);
                }
            }
            return sb.ToString();
        }
    }
}
