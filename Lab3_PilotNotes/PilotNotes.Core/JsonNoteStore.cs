using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Text;

namespace PilotNotes.Core
{
    public class JsonNoteStore : INoteStore
    {
        public string FilePath { get; }

        public JsonNoteStore(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Путь к файлу хранилища не может быть пустым.", nameof(filePath));
            FilePath = filePath;
        }

        public List<Note> Load()
        {
            if (!File.Exists(FilePath)) return new List<Note>();
            string json = File.ReadAllText(FilePath, Encoding.UTF8);
            if (string.IsNullOrWhiteSpace(json)) throw new InvalidDataException("Файл хранения заметок пуст.");
            DataContractJsonSerializer serializer = new DataContractJsonSerializer(typeof(List<Note>));
            using (MemoryStream ms = new MemoryStream(Encoding.UTF8.GetBytes(json)))
            {
                List<Note> rawList = serializer.ReadObject(ms) as List<Note>;
                return NoteRules.ValidateCopy(rawList);
            }
        }

        public void Save(List<Note> notes)
        {
            List<Note> validated = NoteRules.ValidateCopy(notes);
            string directory = Path.GetDirectoryName(FilePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory)) Directory.CreateDirectory(directory);
            DataContractJsonSerializer serializer = new DataContractJsonSerializer(typeof(List<Note>));
            using (MemoryStream ms = new MemoryStream())
            {
                using (var writer = JsonReaderWriterFactory.CreateJsonWriter(ms, Encoding.UTF8, false, true, "  "))
                {
                    serializer.WriteObject(writer, validated);
                    writer.Flush();
                }
                File.WriteAllText(FilePath, Encoding.UTF8.GetString(ms.ToArray()), new UTF8Encoding(false));
            }
        }
    }
}
