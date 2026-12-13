using System;
using System.Collections.Generic;
using System.Text;

namespace TradingLookup.Client.Internal
{
    internal static class CsvParser
    {
        internal static List<Dictionary<string, string>> ParseWithHeaders(string csvText)
        {
            var result = new List<Dictionary<string, string>>();
            if (string.IsNullOrEmpty(csvText))
            {
                return result;
            }

            string text = csvText[0] == '\uFEFF' ? csvText.Substring(1) : csvText;
            List<List<string>> rows = ParseRows(text);
            if (rows.Count == 0)
            {
                return result;
            }

            List<string> headers = rows[0];
            for (int r = 1; r < rows.Count; r++)
            {
                List<string> values = rows[r];
                if (values.Count == 1 && string.IsNullOrEmpty(values[0]))
                {
                    continue;
                }

                var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                for (int c = 0; c < headers.Count; c++)
                {
                    string key = headers[c].Trim();
                    if (key.Length == 0)
                    {
                        continue;
                    }

                    dict[key] = c < values.Count ? values[c] : string.Empty;
                }

                if (dict.Count > 0)
                {
                    result.Add(dict);
                }
            }

            return result;
        }

        private static List<List<string>> ParseRows(string text)
        {
            var rows = new List<List<string>>();
            var currentRow = new List<string>();
            var field = new StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < text.Length; i++)
            {
                char ch = text[i];
                if (inQuotes)
                {
                    if (ch == '"')
                    {
                        if (i + 1 < text.Length && text[i + 1] == '"')
                        {
                            field.Append('"');
                            i++;
                        }
                        else
                        {
                            inQuotes = false;
                        }
                    }
                    else
                    {
                        field.Append(ch);
                    }
                }
                else
                {
                    if (ch == '"')
                    {
                        inQuotes = true;
                    }
                    else if (ch == ',')
                    {
                        currentRow.Add(field.ToString());
                        field.Clear();
                    }
                    else if (ch == '\r')
                    {
                        if (i + 1 < text.Length && text[i + 1] == '\n')
                        {
                            i++;
                        }

                        currentRow.Add(field.ToString());
                        field.Clear();
                        rows.Add(currentRow);
                        currentRow = new List<string>();
                    }
                    else if (ch == '\n')
                    {
                        currentRow.Add(field.ToString());
                        field.Clear();
                        rows.Add(currentRow);
                        currentRow = new List<string>();
                    }
                    else
                    {
                        field.Append(ch);
                    }
                }
            }

            if (field.Length > 0 || currentRow.Count > 0)
            {
                currentRow.Add(field.ToString());
                rows.Add(currentRow);
            }

            return rows;
        }
    }
}
