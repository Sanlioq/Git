using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;

namespace SingletonLibrary
{
    public sealed class DocumentSaver
    {
        private static DocumentSaver? _instance;
        private static readonly object _lock = new object();
        private readonly object _fileLock = new object();
        private readonly string _documentsFolder;

        public int InstanceId { get; }
        public string DocumentsFolder => _documentsFolder;

        private DocumentSaver()
        {
            InstanceId = RuntimeHelpers.GetHashCode(this);
            _documentsFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Documents");
            if (!Directory.Exists(_documentsFolder))
            {
                Directory.CreateDirectory(_documentsFolder);
            }
        }

        public static DocumentSaver GetInstance()
        {
            lock (_lock)
            {
                if (_instance == null)
                {
                    _instance = new DocumentSaver();
                }
                return _instance;
            }
        }

        public string GetDocumentPath(string fileName)
        {
            return Path.Combine(_documentsFolder, fileName);
        }

        public string SaveDocument(string fileName, string content)
        {
            string filePath = GetDocumentPath(fileName);
            lock (_fileLock)
            {
                File.WriteAllText(filePath, content, Encoding.UTF8);
            }
            return filePath;
        }

        public string AppendToDocument(string fileName, string line)
        {
            string filePath = GetDocumentPath(fileName);
            lock (_fileLock)
            {
                File.AppendAllText(filePath, line + Environment.NewLine, Encoding.UTF8);
            }
            return filePath;
        }

        public string SaveReceipt(string medicineName, int quantity, double totalPrice)
        {
            string fileName = $"Receipt_{DateTime.Now:yyyyMMdd_HHmmss}_{Guid.NewGuid().ToString("N")[..6]}.txt";

            var sb = new StringBuilder();
            sb.AppendLine("============================================");
            sb.AppendLine("          АПТЕКА - ЧЕК ПРОДАЖУ");
            sb.AppendLine("============================================");
            sb.AppendLine($"  Дата: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
            sb.AppendLine($"  Препарат: {medicineName}");
            sb.AppendLine($"  Кількість: {quantity}");
            sb.AppendLine($"  Сума: {totalPrice:F2} грн");
            sb.AppendLine("============================================");
            sb.AppendLine("         Дякуємо за покупку!");
            sb.AppendLine("============================================");

            return SaveDocument(fileName, sb.ToString());
        }

        public string SaveReport(string reportTitle, string content)
        {
            string fileName = $"Report_{DateTime.Now:yyyyMMdd_HHmmss}_{Guid.NewGuid().ToString("N")[..6]}.txt";

            var sb = new StringBuilder();
            sb.AppendLine("============================================");
            sb.AppendLine($"  ЗВІТ: {reportTitle}");
            sb.AppendLine($"  Дата: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
            sb.AppendLine("============================================");
            sb.AppendLine(content);
            sb.AppendLine("============================================");

            return SaveDocument(fileName, sb.ToString());
        }

        public List<string> GetAllDocuments()
        {
            var files = new List<string>();
            lock (_fileLock)
            {
                if (Directory.Exists(_documentsFolder))
                {
                    foreach (var filePath in Directory.GetFiles(_documentsFolder, "*.txt"))
                    {
                        files.Add(Path.GetFileName(filePath));
                    }
                    files.Sort(StringComparer.OrdinalIgnoreCase);
                }
            }
            return files;
        }

        public string ReadDocument(string fileName)
        {
            string filePath = GetDocumentPath(fileName);
            lock (_fileLock)
            {
                return File.Exists(filePath)
                    ? File.ReadAllText(filePath, Encoding.UTF8)
                    : "Файл не знайдено.";
            }
        }
    }
}
