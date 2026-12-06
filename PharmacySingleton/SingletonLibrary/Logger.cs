using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SingletonLibrary
{
    public sealed class Logger
    {
        private static Logger? _instance;
        private static readonly object _lock = new object();
        private readonly object _logLock = new object();
        private readonly DocumentSaver _documentSaver;
        private readonly List<string> _entries;
        private readonly string _logFileName = "pharmacy_log.txt";

        public int InstanceId { get; }
        public DocumentSaver DocumentSaver => _documentSaver;
        public string LogFileName => _logFileName;
        public string LogFilePath => _documentSaver.GetDocumentPath(_logFileName);

        private Logger()
        {
            InstanceId = RuntimeHelpers.GetHashCode(this);
            _documentSaver = DocumentSaver.GetInstance();
            _entries = new List<string>();
            Log("Logger", $"Логер ініціалізовано (DocumentSaver ID={_documentSaver.InstanceId})");
        }

        public static Logger GetInstance()
        {
            lock (_lock)
            {
                if (_instance == null)
                {
                    _instance = new Logger();
                }
                return _instance;
            }
        }

        public void Log(string message)
        {
            Log("Система", message);
        }

        public void Log(string source, string message)
        {
            string entry = $"[{DateTime.Now:dd.MM.yyyy HH:mm:ss}] [{source}] {message}";
            lock (_logLock)
            {
                _entries.Add(entry);
                _documentSaver.AppendToDocument(_logFileName, entry);
            }
        }

        public List<string> GetLog()
        {
            lock (_logLock)
            {
                return new List<string>(_entries);
            }
        }

        public string ReadLog()
        {
            lock (_logLock)
            {
                return _documentSaver.ReadDocument(_logFileName);
            }
        }
    }
}
