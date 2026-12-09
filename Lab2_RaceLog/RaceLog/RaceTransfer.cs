using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace RaceLog
{
    public static class RaceTransfer
    {
        public static void SaveJson(string path, List<RaceResult> rows)
        {
            var s = new DataContractJsonSerializer(typeof(List<RaceResult>));
            using (var ms = new MemoryStream())
            {
                using (var w = JsonReaderWriterFactory.CreateJsonWriter(ms, Encoding.UTF8, false, true, "  ")) { s.WriteObject(w, rows); w.Flush(); }
                File.WriteAllText(path, Encoding.UTF8.GetString(ms.ToArray()), new UTF8Encoding(false));
            }
        }

        public static List<RaceResult> LoadJson(string path)
        {
            string json = File.ReadAllText(path, Encoding.UTF8);
            if (string.IsNullOrWhiteSpace(json)) throw new InvalidDataException("Файл JSON пуст.");
            var s = new DataContractJsonSerializer(typeof(List<RaceResult>));
            using (var ms = new MemoryStream(Encoding.UTF8.GetBytes(json)))
            {
                var res = s.ReadObject(ms) as List<RaceResult>;
                if (res == null) throw new InvalidDataException("Ошибка чтения JSON.");
                return res;
            }
        }

        public static void SaveXml(string path, List<RaceResult> rows)
        {
            var s = new XmlSerializer(typeof(List<RaceResult>));
            using (var fs = File.Create(path)) s.Serialize(fs, rows);
        }

        public static List<RaceResult> LoadXml(string path)
        {
            var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null };
            var s = new XmlSerializer(typeof(List<RaceResult>));
            using (var r = XmlReader.Create(path, settings))
            {
                var res = s.Deserialize(r) as List<RaceResult>;
                if (res == null) throw new InvalidDataException("Ошибка чтения XML.");
                return res;
            }
        }
    }
}
