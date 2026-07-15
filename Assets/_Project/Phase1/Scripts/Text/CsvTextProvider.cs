using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace Level1.Phase1
{
    /// <summary>
    /// ITextProvider backed by the TextData.csv in StreamingAssets, read at runtime.
    /// Loading (I/O) is separated from parsing: the ctor is pure over a string,
    /// FromStreamingAssets does the file read. UTF-8 to match the reference build
    /// (the provided file's bad bytes show as the same missing glyph there).
    /// </summary>
    public sealed class CsvTextProvider : ITextProvider
    {
        readonly Dictionary<string, string> _map;

        public CsvTextProvider(string csv) => _map = CsvParser.ParseIdText(csv);

        public string Get(string id) => _map.TryGetValue(id, out var v) ? v : string.Empty;

        public static CsvTextProvider FromStreamingAssets(string fileName)
        {
            string path = Path.Combine(Application.streamingAssetsPath, fileName);
            if (!File.Exists(path))
            {
                Debug.LogError($"[CsvTextProvider] Missing CSV at {path}");
                return new CsvTextProvider(string.Empty);
            }
            return new CsvTextProvider(File.ReadAllText(path, Encoding.UTF8));
        }
    }
}
