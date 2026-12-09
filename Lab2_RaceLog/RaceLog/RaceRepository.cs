using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace RaceLog
{
    public class RaceRepository
    {
        private readonly string connectionString;
        public string DatabasePath { get; }

        public RaceRepository(string databasePath)
        {
            DatabasePath = databasePath;
            connectionString = new SqliteConnectionStringBuilder { DataSource = databasePath }.ToString();
        }

        public void Initialize(string legacyPath = null)
        {
            using var connection = Open();
            using var transaction = connection.BeginTransaction();
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = @"CREATE TABLE IF NOT EXISTS RaceResults (
    Id INTEGER PRIMARY KEY,
    Driver TEXT NOT NULL,
    Car TEXT NOT NULL,
    Track TEXT NOT NULL,
    LapSeconds INTEGER NOT NULL CHECK (LapSeconds BETWEEN 30 AND 600)
);";
            command.ExecuteNonQuery();

            command.CommandText = "PRAGMA user_version;";
            if (Convert.ToInt64(command.ExecuteScalar()) == 0)
            {
                if (legacyPath != null)
                {
                    List<RaceResult> previousRows = LegacyRaceStore.Load(legacyPath);
                    RaceRules.ValidateImport(previousRows);
                    foreach (RaceResult row in previousRows)
                        Insert(connection, transaction, row);
                }

                command.CommandText = "PRAGMA user_version = 1;";
                command.ExecuteNonQuery();
            }
            transaction.Commit();
        }

        public List<RaceResult> GetAll()
        {
            var results = new List<RaceResult>();
            using var connection = Open();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Driver, Car, Track, LapSeconds FROM RaceResults ORDER BY Id;";
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                results.Add(new RaceResult
                {
                    Id = reader.GetInt64(0),
                    Driver = reader.GetString(1),
                    Car = reader.GetString(2),
                    Track = reader.GetString(3),
                    LapSeconds = reader.GetInt32(4)
                });
            }
            return results;
        }

        public long Add(RaceResult row)
        {
            RaceRules.ValidateNew(row);
            using var connection = Open();
            using var command = connection.CreateCommand();
            command.CommandText = @"INSERT INTO RaceResults (Driver, Car, Track, LapSeconds)
VALUES ($driver, $car, $track, $lapSeconds)
RETURNING Id;";
            AddValues(command, row);
            return Convert.ToInt64(command.ExecuteScalar());
        }

        public void Update(RaceResult row)
        {
            RaceRules.Validate(row);
            using var connection = Open();
            using var command = connection.CreateCommand();
            command.CommandText = @"UPDATE RaceResults SET Driver = $driver, Car = $car, Track = $track, LapSeconds = $lapSeconds
WHERE Id = $id;";
            command.Parameters.AddWithValue("$id", row.Id);
            AddValues(command, row);
            if (command.ExecuteNonQuery() != 1)
                throw new InvalidOperationException($"Запись Id = {row.Id} не найдена.");
        }

        public void Delete(long id)
        {
            using var connection = Open();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM RaceResults WHERE Id = $id;";
            command.Parameters.AddWithValue("$id", id);
            if (command.ExecuteNonQuery() != 1)
                throw new InvalidOperationException($"Запись Id = {id} не найдена.");
        }

        public void ReplaceAll(List<RaceResult> rows)
        {
            RaceRules.ValidateImport(rows);
            using var connection = Open();
            using var transaction = connection.BeginTransaction();
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = "DELETE FROM RaceResults;";
            command.ExecuteNonQuery();

            foreach (RaceResult row in rows)
                Insert(connection, transaction, row);

            transaction.Commit();
        }

        private SqliteConnection Open()
        {
            var connection = new SqliteConnection(connectionString);
            try
            {
                connection.Open();
                return connection;
            }
            catch
            {
                connection.Dispose();
                throw;
            }
        }

        private static void Insert(SqliteConnection connection, SqliteTransaction transaction, RaceResult row)
        {
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = @"INSERT INTO RaceResults (Id, Driver, Car, Track, LapSeconds)
VALUES ($id, $driver, $car, $track, $lapSeconds);";
            command.Parameters.AddWithValue("$id", row.Id);
            AddValues(command, row);
            command.ExecuteNonQuery();
        }

        private static void AddValues(SqliteCommand command, RaceResult row)
        {
            command.Parameters.AddWithValue("$driver", row.Driver);
            command.Parameters.AddWithValue("$car", row.Car);
            command.Parameters.AddWithValue("$track", row.Track);
            command.Parameters.AddWithValue("$lapSeconds", row.LapSeconds);
        }
    }
}

