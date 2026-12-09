using System;
using System.Collections.Generic;
using System.Linq;

namespace PilotNotes.Core
{
    public static class NoteRules
    {
        public static string CleanText(string raw)
        {
            string cleaned = (raw ?? string.Empty).Trim();
            if (cleaned.Length == 0)
                throw new ArgumentException("Введите текст заметки (пустая строка и пробелы не допускаются).");
            return cleaned;
        }

        public static long NextId(IEnumerable<Note> notes)
        {
            if (notes == null) return 1;
            long maxId = 0;
            foreach (Note note in notes)
            {
                if (note != null && note.Id > maxId) maxId = note.Id;
            }
            return maxId + 1;
        }

        public static List<Note> Find(IEnumerable<Note> notes, string rawQuery)
        {
            if (notes == null) return new List<Note>();
            string text = (rawQuery ?? string.Empty).Trim();
            if (text.Length == 0) return notes.ToList();
            return notes.Where(n => n != null && n.Text != null && n.Text.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
        }

        public static List<Note> ValidateCopy(List<Note> copy)
        {
            if (copy == null) throw new ArgumentException("Файл копии не содержит списка заметок (null).");
            List<Note> validated = new List<Note>(copy.Count);
            List<long> seenIds = new List<long>(copy.Count);
            foreach (Note item in copy)
            {
                if (item == null) throw new ArgumentException("В копии обнаружена пустая запись (null).");
                if (item.Id <= 0) throw new ArgumentException($"Некорректный идентификатор Id = {item.Id}.");
                if (seenIds.Contains(item.Id)) throw new ArgumentException($"Обнаружен повторяющийся идентификатор Id = {item.Id}.");
                string cleanedText = CleanText(item.Text);
                seenIds.Add(item.Id);
                validated.Add(new Note { Id = item.Id, Text = cleanedText });
            }
            return validated;
        }
    }
}
