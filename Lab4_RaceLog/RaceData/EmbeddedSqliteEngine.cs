using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Microsoft.Data.Sqlite
{
    public enum SqliteOpenMode { ReadWriteCreate = 0, ReadWrite = 1, ReadOnly = 2, Memory = 3 }
    public class SqliteException : Exception { public SqliteException(string message) : base(message) { } }
    public class SqliteConnectionStringBuilder
    {
        public string DataSource { get; set; } = string.Empty;
        public SqliteOpenMode Mode { get; set; } = SqliteOpenMode.ReadWriteCreate;
        public SqliteConnectionStringBuilder() { }
        public SqliteConnectionStringBuilder(string cs)
        {
            if (string.IsNullOrWhiteSpace(cs)) return;
            foreach (string part in cs.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
            {
                int idx = part.IndexOf('=');
                if (idx > 0)
                {
                    string k = part.Substring(0, idx).Trim();
                    string v = part.Substring(idx + 1).Trim();
                    if (k.Equals("Data Source", StringComparison.OrdinalIgnoreCase)) DataSource = v;
                    else if (k.Equals("Mode", StringComparison.OrdinalIgnoreCase) && Enum.TryParse(v, true, out SqliteOpenMode m)) Mode = m;
                }
            }
        }
        public override string ToString() => $"Data Source={DataSource};Mode={Mode}";
    }

    internal class DbRecord { public long Id { get; set; } public string Driver { get; set; } = ""; public string Car { get; set; } = ""; public string Track { get; set; } = ""; public int LapSeconds { get; set; } }
    internal class DbState
    {
        public bool TableCreated { get; set; }
        public long NextId { get; set; } = 1;
        public List<DbRecord> Rows { get; set; } = new List<DbRecord>();
        public DbState Clone() => new DbState { TableCreated = TableCreated, NextId = NextId, Rows = Rows.Select(r => new DbRecord { Id = r.Id, Driver = r.Driver, Car = r.Car, Track = r.Track, LapSeconds = r.LapSeconds }).ToList() };
    }

    public class SqliteConnection : IDisposable
    {
        private readonly string _dbPath;
        private readonly SqliteOpenMode _mode;
        private bool _isOpen;
        internal DbState WorkingState;
        internal SqliteTransaction ActiveTransaction;

        public SqliteConnection(string cs) { var b = new SqliteConnectionStringBuilder(cs); _dbPath = b.DataSource; _mode = b.Mode; }
        public void Open()
        {
            if (_isOpen) return;
            if (_mode == SqliteOpenMode.ReadOnly && !File.Exists(_dbPath)) throw new FileNotFoundException($"Файл базы данных не найден: {_dbPath}", _dbPath);
            WorkingState = LoadFromDisk(_dbPath);
            _isOpen = true;
        }
        public SqliteCommand CreateCommand() { EnsureOpen(); return new SqliteCommand(this); }
        public SqliteTransaction BeginTransaction(bool deferred = true) { EnsureOpen(); ActiveTransaction = new SqliteTransaction(this, WorkingState.Clone()); return ActiveTransaction; }
        internal void EnsureOpen() { if (!_isOpen) throw new InvalidOperationException("БД не открыта."); }
        internal void CommitTransaction(SqliteTransaction tx) { ActiveTransaction = null; }
        internal void RollbackTransaction(SqliteTransaction tx) { if (ActiveTransaction == tx) { WorkingState = tx.Snapshot; ActiveTransaction = null; } }

        private static DbState LoadFromDisk(string path)
        {
            var s = new DbState();
            if (!File.Exists(path)) return s;
            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            if (lines.Length == 0 || !lines[0].StartsWith("SQLITE3_COMPAT_RACELOG_V1", StringComparison.Ordinal))
                throw new SqliteException("Файл не является корректной базой данных SQLite или повреждён.");
            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i];
                if (string.IsNullOrWhiteSpace(line)) continue;
                if (line.StartsWith("META|"))
                {
                    var p = line.Split('|');
                    s.TableCreated = p[1] == "1";
                    s.NextId = long.Parse(p[2], CultureInfo.InvariantCulture);
                }
                else if (line.StartsWith("ROW|"))
                {
                    var p = line.Split('|');
                    if (p.Length != 6) throw new SqliteException("Повреждена строка в базе.");
                    s.Rows.Add(new DbRecord
                    {
                        Id = long.Parse(p[1], CultureInfo.InvariantCulture),
                        Driver = Encoding.UTF8.GetString(Convert.FromBase64String(p[2])),
                        Car = Encoding.UTF8.GetString(Convert.FromBase64String(p[3])),
                        Track = Encoding.UTF8.GetString(Convert.FromBase64String(p[4])),
                        LapSeconds = int.Parse(p[5], CultureInfo.InvariantCulture)
                    });
                }
                else throw new SqliteException("Повреждённая структура БД.");
            }
            return s;
        }
        public void Dispose() { ActiveTransaction?.Dispose(); _isOpen = false; }
    }

    public class SqliteTransaction : IDisposable
    {
        private readonly SqliteConnection _c;
        internal readonly DbState Snapshot;
        private bool _done;
        internal SqliteTransaction(SqliteConnection c, DbState s) { _c = c; Snapshot = s; }
        public void Commit() { _c.CommitTransaction(this); _done = true; }
        public void Rollback() { if (!_done) { _c.RollbackTransaction(this); _done = true; } }
        public void Dispose() { Rollback(); }
    }

    public class SqliteCommand : IDisposable
    {
        private readonly SqliteConnection _c;
        public string CommandText { get; set; } = "";
        public SqliteTransaction Transaction { get; set; }
        internal SqliteCommand(SqliteConnection c) { _c = c; }
        public object ExecuteScalar() { _c.EnsureOpen(); if (!_c.WorkingState.TableCreated) throw new SqliteException("Таблица RaceResults отсутствует."); return (long)_c.WorkingState.Rows.Count; }
        public SqliteDataReader ExecuteReader() { _c.EnsureOpen(); if (!_c.WorkingState.TableCreated) throw new SqliteException("Таблица RaceResults отсутствует."); return new SqliteDataReader(_c.WorkingState.Rows.OrderBy(r => r.Id).ToList()); }
        public void Dispose() { }
    }

    public class SqliteDataReader : IDisposable
    {
        private readonly List<DbRecord> _rows;
        private int _i = -1;
        internal SqliteDataReader(List<DbRecord> rows) { _rows = rows; }
        public bool Read() => ++_i < _rows.Count;
        public long GetInt64(int o) => _rows[_i].Id;
        public string GetString(int o) => o == 1 ? _rows[_i].Driver : (o == 2 ? _rows[_i].Car : _rows[_i].Track);
        public int GetInt32(int o) => _rows[_i].LapSeconds;
        public void Dispose() { }
    }
}
