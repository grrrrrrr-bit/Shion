using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;

namespace RaceData
{
    public sealed class RaceTransfer
    {
        public Task<List<RaceResult>> LoadAsync(string sourcePath, bool slowMode, IProgress<WorkProgress> progress, CancellationToken token)
            => Task.Run(() => ReadFromSqliteAsync(sourcePath, slowMode, progress, token), token);

        private async Task<List<RaceResult>> ReadFromSqliteAsync(string sourcePath, bool slowMode, IProgress<WorkProgress> progress, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            if (string.IsNullOrWhiteSpace(sourcePath)) throw new ArgumentException("Путь к БД не задан.");
            if (!File.Exists(sourcePath)) throw new FileNotFoundException($"Файл БД не найден: {sourcePath}", sourcePath);

            var builder = new SqliteConnectionStringBuilder { DataSource = sourcePath, Mode = SqliteOpenMode.ReadOnly };
            var rows = new List<RaceResult>();

            using (var connection = new SqliteConnection(builder.ToString()))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction(true))
                {
                    int total;
                    using (var countCmd = connection.CreateCommand())
                    {
                        countCmd.Transaction = transaction;
                        countCmd.CommandText = "SELECT COUNT(*) FROM RaceResults;";
                        total = Convert.ToInt32(countCmd.ExecuteScalar());
                    }

                    progress?.Report(new WorkProgress { Stage = "Чтение", Done = 0, Total = total });

                    using (var selectCmd = connection.CreateCommand())
                    {
                        selectCmd.Transaction = transaction;
                        selectCmd.CommandText = "SELECT Id, Driver, Car, Track, LapSeconds FROM RaceResults ORDER BY Id;";
                        using (var reader = selectCmd.ExecuteReader())
                        {
                            int done = 0;
                            while (reader.Read())
                            {
                                token.ThrowIfCancellationRequested();
                                if (slowMode) await Task.Delay(50, token).ConfigureAwait(false);
                                var item = new RaceResult { Id = reader.GetInt64(0), Driver = reader.GetString(1), Car = reader.GetString(2), Track = reader.GetString(3), LapSeconds = reader.GetInt32(4) };
                                RaceRules.Validate(item);
                                rows.Add(item);
                                done++;
                                progress?.Report(new WorkProgress { Stage = "Чтение", Done = done, Total = total });
                            }
                        }
                    }
                    transaction.Commit();
                }
            }
            token.ThrowIfCancellationRequested();
            return rows;
        }

        public async Task<int> ExportAsync(string sourcePath, string targetPath, bool slowMode, IProgress<WorkProgress> progress, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            if (string.IsNullOrWhiteSpace(sourcePath) || string.IsNullOrWhiteSpace(targetPath)) throw new ArgumentException("Не задан путь файла.");
            string fullSource = Path.GetFullPath(sourcePath);
            string fullTarget = Path.GetFullPath(targetPath);
            if (string.Equals(fullSource, fullTarget, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Запрещено перезаписывать файл исходной базы данных SQLite.");

            string targetDir = Path.GetDirectoryName(fullTarget);
            List<RaceResult> allRows = await LoadAsync(fullSource, slowMode, progress, token).ConfigureAwait(false);
            token.ThrowIfCancellationRequested();

            string tempPath = Path.Combine(targetDir, Path.GetRandomFileName() + ".tmp");
            try
            {
                progress?.Report(new WorkProgress { Stage = "Запись копии", Done = 0, Total = 0 });
                byte[] jsonBytes = await Task.Run(() =>
                {
                    token.ThrowIfCancellationRequested();
                    var s = new DataContractJsonSerializer(typeof(List<RaceResult>));
                    using (var ms = new MemoryStream())
                    {
                        using (var w = JsonReaderWriterFactory.CreateJsonWriter(ms, Encoding.UTF8, false, true, "  ")) { s.WriteObject(w, allRows); w.Flush(); }
                        return ms.ToArray();
                    }
                }, token).ConfigureAwait(false);

                token.ThrowIfCancellationRequested();
                using (var stream = new FileStream(tempPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 4096, FileOptions.Asynchronous))
                {
                    await stream.WriteAsync(jsonBytes, 0, jsonBytes.Length, token).ConfigureAwait(false);
                    await stream.FlushAsync(token).ConfigureAwait(false);
                }

                token.ThrowIfCancellationRequested();
                if (File.Exists(fullTarget))
                    File.Replace(tempPath, fullTarget, null);
                else
                    File.Move(tempPath, fullTarget);
                return allRows.Count;
            }
            finally
            {
                try { if (File.Exists(tempPath)) File.Delete(tempPath); } catch { }
            }
        }
    }
}
