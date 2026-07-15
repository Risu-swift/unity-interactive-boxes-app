using System.Collections.Generic;
using System.Text;

namespace Level1.Phase1
{
    /// <summary>
    /// Minimal RFC-4180 CSV parser: handles quoted fields containing commas,
    /// newlines, and escaped double-quotes (""). Enough for the swap-tested
    /// TextData.csv without pulling a dependency for a two-column file.
    /// ponytail: hand-rolled because String.Split(',') breaks on the quoted,
    /// comma-and-newline-bearing fields in the provided data. Swap for a CSV
    /// package only if the schema grows beyond id,text.
    /// </summary>
    public static class CsvParser
    {
        /// <summary>
        /// Parse an "id,text" CSV (header row skipped) into an id → text map.
        /// Rows with fewer than two columns are ignored; duplicate ids: last wins.
        /// </summary>
        public static Dictionary<string, string> ParseIdText(string csv)
        {
            var map = new Dictionary<string, string>();
            var rows = ParseRows(csv);
            for (int i = 1; i < rows.Count; i++) // skip header
            {
                var row = rows[i];
                if (row.Count < 2) continue;
                map[row[0].Trim()] = row[1];
            }
            return map;
        }

        /// <summary>Tokenize CSV text into rows of raw field strings.</summary>
        public static List<List<string>> ParseRows(string csv)
        {
            var rows = new List<List<string>>();
            if (string.IsNullOrEmpty(csv)) return rows;

            var row = new List<string>();
            var field = new StringBuilder();
            bool inQuotes = false;
            int i = 0, n = csv.Length;

            while (i < n)
            {
                char c = csv[i];
                if (inQuotes)
                {
                    if (c == '"')
                    {
                        if (i + 1 < n && csv[i + 1] == '"') { field.Append('"'); i += 2; } // escaped ""
                        else { inQuotes = false; i++; }
                    }
                    else { field.Append(c); i++; }
                    continue;
                }

                switch (c)
                {
                    case '"': inQuotes = true; i++; break;
                    case ',': row.Add(field.ToString()); field.Clear(); i++; break;
                    case '\r': i++; break; // swallow CR; LF ends the line
                    case '\n':
                        row.Add(field.ToString()); field.Clear();
                        rows.Add(row); row = new List<string>();
                        i++; break;
                    default: field.Append(c); i++; break;
                }
            }

            // flush trailing field/row, but not a phantom row when input ends on a newline
            if (field.Length > 0 || row.Count > 0)
            {
                row.Add(field.ToString());
                rows.Add(row);
            }
            return rows;
        }
    }
}
