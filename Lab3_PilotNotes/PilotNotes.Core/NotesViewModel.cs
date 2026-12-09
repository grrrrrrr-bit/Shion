using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;

namespace PilotNotes.Core
{
    public class NotesViewModel : INotifyPropertyChanged
    {
        private readonly INoteStore _store;
        private List<Note> _allNotes = new List<Note>();
        private string _draft = "";
        private string _query = "";
        private Note _selectedNote;
        private string _status = "Готово.";
        private bool _isDirty;

        public event PropertyChangedEventHandler PropertyChanged;
        public ObservableCollection<Note> VisibleNotes { get; } = new ObservableCollection<Note>();

        public RelayCommand AddCommand { get; }
        public RelayCommand DeleteCommand { get; }
        public RelayCommand SearchCommand { get; }
        public RelayCommand ResetSearchCommand { get; }
        public RelayCommand SaveCommand { get; }
        public RelayCommand LoadCommand { get; }

        public NotesViewModel(INoteStore store)
        {
            _store = store ?? throw new ArgumentNullException(nameof(store));
            AddCommand = new RelayCommand(Add, () => !string.IsNullOrWhiteSpace(Draft));
            DeleteCommand = new RelayCommand(Delete, () => SelectedNote != null);
            SearchCommand = new RelayCommand(Search, () => true);
            ResetSearchCommand = new RelayCommand(ResetSearch, () => true);
            SaveCommand = new RelayCommand(Save, () => true);
            LoadCommand = new RelayCommand(Load, () => !IsDirty);
        }

        public string Draft { get => _draft; set { string n = value ?? ""; if (_draft == n) return; _draft = n; Changed(nameof(Draft)); AddCommand.Refresh(); } }
        public string Query { get => _query; set { string n = value ?? ""; if (_query == n) return; _query = n; Changed(nameof(Query)); } }
        public Note SelectedNote { get => _selectedNote; set { if (ReferenceEquals(_selectedNote, value)) return; _selectedNote = value; Changed(nameof(SelectedNote)); DeleteCommand.Refresh(); } }
        public string Status { get => _status; set { string n = value ?? ""; if (_status == n) return; _status = n; Changed(nameof(Status)); } }
        public bool IsDirty { get => _isDirty; set { if (_isDirty == value) return; _isDirty = value; Changed(nameof(IsDirty)); Changed(nameof(SaveState)); LoadCommand.Refresh(); } }
        public string CountText => $"Показано: {VisibleNotes.Count}. Всего: {_allNotes.Count}";
        public string SaveState => IsDirty ? "Есть несохранённые изменения (нажмите «Сохранить»)" : "Все изменения сохранены";

        public void RebuildVisible()
        {
            SelectedNote = null;
            VisibleNotes.Clear();
            foreach (Note item in NoteRules.Find(_allNotes, Query)) VisibleNotes.Add(item);
            Changed(nameof(CountText));
        }

        public void Add()
        {
            try
            {
                string clean = NoteRules.CleanText(Draft);
                Note created = new Note { Id = NoteRules.NextId(_allNotes), Text = clean };
                _allNotes.Add(created);
                Draft = "";
                IsDirty = true;
                RebuildVisible();
                Status = $"Добавлена заметка Id = {created.Id}.";
            }
            catch (Exception ex) { Status = "Ошибка добавления: " + ex.Message; }
        }

        public void Delete()
        {
            if (SelectedNote == null) { Status = "Выберите заметку для удаления."; return; }
            long targetId = SelectedNote.Id;
            if (_allNotes.RemoveAll(n => n.Id == targetId) > 0) { IsDirty = true; RebuildVisible(); Status = $"Удалена заметка Id = {targetId}."; }
        }

        public void Search() { RebuildVisible(); Status = $"Поиск выполнен ({CountText})."; }
        public void ResetSearch() { Query = ""; RebuildVisible(); Status = "Поиск сброшен."; }
        public void Save() { try { _store.Save(_allNotes); IsDirty = false; Status = $"Журнал сохранён ({_allNotes.Count} заметок)."; } catch (Exception ex) { Status = "Ошибка сохранения: " + ex.Message; } }
        public void Load()
        {
            if (IsDirty) { Status = "Загрузка запрещена: есть несохранённые изменения."; return; }
            try { _allNotes = _store.Load().ToList(); Query = ""; Draft = ""; IsDirty = false; RebuildVisible(); Status = $"Журнал загружен ({_allNotes.Count} заметок)."; }
            catch (Exception ex) { Status = "Ошибка загрузки: " + ex.Message; }
        }
        private void Changed(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
