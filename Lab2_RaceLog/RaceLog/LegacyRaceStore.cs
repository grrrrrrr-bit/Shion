using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace RaceLog
{
    internal static class LegacyRaceStore
    {
        internal static List<RaceResult> Load(string path)
        {
            var rows = new List<RaceResult>();
            if (!File.Exists(path)) return rows;

            using var reader = new StreamReader(path, Encoding.UTF8);
            string header = reader.ReadLine();
            if (header != "SQLITE3_COMPAT_RACELOG_V1")
                throw new InvalidDataException("Не удалось распознать формат прежнего файла журнала: " + path);

            string line;
            while ((line = reader.ReadLine()) != null)
            {
                if (string.IsNullOrWhiteSpace(line) || line.StartsWith("META|", StringComparison.Ordinal))
                    continue;

                string[] fields = line.Split('|');
                if (fields.Length != 6 || fields[0] != "ROW")
                    throw new InvalidDataException("В прежнем журнале найдена повреждённая строка.");

                rows.Add(new RaceResult
                {
                    Id = long.Parse(fields[1], CultureInfo.InvariantCulture),
                    Driver = Decode(fields[2]),
                    Car = Decode(fields[3]),
                    Track = Decode(fields[4]),
                    LapSeconds = int.Parse(fields[5], CultureInfo.InvariantCulture)
                });
            }
            return rows;
        }

        private static string Decode(string text) => Encoding.UTF8.GetString(Convert.FromBase64String(text));
    }
}

