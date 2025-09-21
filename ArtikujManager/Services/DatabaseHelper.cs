using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using ArtikujManager.Models;

namespace ArtikujManager.Services
{
    public class DatabaseHelper
    {
        private readonly string _connectionString;
        private readonly string _databasePath;

        public DatabaseHelper()
        {
            var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            var appFolder = Path.Combine(appDataPath, "ArtikujManager");
            Directory.CreateDirectory(appFolder);
            
            _databasePath = Path.Combine(appFolder, "ArtikujDB.sqlite");
            _connectionString = $"Data Source={_databasePath}";
        }

        public async Task InitializeDatabaseAsync()
        {
            try
            {
                using var connection = new SqliteConnection(_connectionString);
                await connection.OpenAsync();

                var createTableCommand = @"
                    CREATE TABLE IF NOT EXISTS Artikuj (
                        Barkod TEXT PRIMARY KEY,
                        Emertimi TEXT NOT NULL,
                        Njesia TEXT NOT NULL,
                        DataSkadences DATE NOT NULL,
                        Cmimi REAL NOT NULL,
                        Lloj TEXT CHECK(Lloj IN ('I','V')) NOT NULL,
                        KaTVSH INTEGER NOT NULL CHECK(KaTVSH IN (0,1)),
                        Tipi TEXT CHECK(Tipi IN ('Ushqimore','Bulmet','Pije','Embelsire')) NOT NULL
                    )";

                using var command = new SqliteCommand(createTableCommand, connection);
                await command.ExecuteNonQueryAsync();

                await InsertSampleDataIfEmptyAsync(connection);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error initializing database: {ex.Message}", ex);
            }
        }

        private async Task InsertSampleDataIfEmptyAsync(SqliteConnection connection)
        {
            var countCommand = "SELECT COUNT(*) FROM Artikuj";
            using var countCmd = new SqliteCommand(countCommand, connection);
            var count = Convert.ToInt32(await countCmd.ExecuteScalarAsync());

            if (count == 0)
            {
                var today = DateTime.Today;
                var sampleData = new[]
                {
                    new Artikuj("1234567890123", "Buke e Bardhe", "Cope", today.AddDays(3), 1.20m, "I", 0, "Ushqimore"),
                    new Artikuj("1234567890124", "Qumesht i Fresket", "Litra", today.AddDays(7), 1.80m, "I", 1, "Ushqimore"),
                    new Artikuj("1234567890125", "Coca Cola", "Shishe", today.AddMonths(8), 1.50m, "V", 1, "Pije"),
                    new Artikuj("1234567890126", "Sheqer i Bardhe", "Kg", today.AddYears(2), 2.50m, "I", 0, "Ushqimore"),
                    new Artikuj("1234567890127", "Çokolate", "Cope", today.AddMonths(6), 3.20m, "V", 1, "Embelsire"),
                    new Artikuj("1234567890128", "Kafe Turke", "Pako", today.AddMonths(12), 4.50m, "I", 1, "Pije"),
                    new Artikuj("1234567890129", "Mish Puleshi", "Kg", today.AddDays(5), 8.90m, "I", 0, "Ushqimore"),
                    new Artikuj("1234567890130", "Ujë Mineral", "Shishe", today.AddMonths(10), 0.80m, "V", 1, "Pije"),
                    new Artikuj("1234567890131", "Biskota", "Pako", today.AddMonths(4), 2.30m, "V", 1, "Embelsire"),
                    new Artikuj("1234567890132", "Oriz i Bardhe", "Kg", today.AddYears(1), 3.40m, "I", 0, "Ushqimore")
                };

                foreach (var artikuj in sampleData)
                {
                    await InsertArtikujAsync(artikuj, connection);
                }
            }
        }

        public async Task<bool> InsertArtikujAsync(Artikuj artikuj)
        {
            try
            {
                using var connection = new SqliteConnection(_connectionString);
                await connection.OpenAsync();
                return await InsertArtikujAsync(artikuj, connection);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error inserting artikuj: {ex.Message}", ex);
            }
        }

        private async Task<bool> InsertArtikujAsync(Artikuj artikuj, SqliteConnection connection)
        {
            const string insertCommand = @"
                INSERT INTO Artikuj (Barkod, Emertimi, Njesia, DataSkadences, Cmimi, Lloj, KaTVSH, Tipi)
                VALUES (@Barkod, @Emertimi, @Njesia, @DataSkadences, @Cmimi, @Lloj, @KaTVSH, @Tipi)";

            using var command = new SqliteCommand(insertCommand, connection);
            AddParameters(command, artikuj);

            var result = await command.ExecuteNonQueryAsync();
            return result > 0;
        }

        public async Task<bool> UpdateArtikujAsync(Artikuj artikuj)
        {
            try
            {
                using var connection = new SqliteConnection(_connectionString);
                await connection.OpenAsync();

                const string updateCommand = @"
                    UPDATE Artikuj 
                    SET Emertimi = @Emertimi, Njesia = @Njesia, DataSkadences = @DataSkadences, 
                        Cmimi = @Cmimi, Lloj = @Lloj, KaTVSH = @KaTVSH, Tipi = @Tipi
                    WHERE Barkod = @Barkod";

                using var command = new SqliteCommand(updateCommand, connection);
                AddParameters(command, artikuj);

                var result = await command.ExecuteNonQueryAsync();
                return result > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating artikuj: {ex.Message}", ex);
            }
        }

        public async Task<bool> DeleteArtikujAsync(string barkod)
        {
            try
            {
                using var connection = new SqliteConnection(_connectionString);
                await connection.OpenAsync();

                const string deleteCommand = "DELETE FROM Artikuj WHERE Barkod = @Barkod";
                using var command = new SqliteCommand(deleteCommand, connection);
                command.Parameters.AddWithValue("@Barkod", barkod);

                var result = await command.ExecuteNonQueryAsync();
                return result > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting artikuj: {ex.Message}", ex);
            }
        }

        public async Task<Artikuj?> GetArtikujByBarkodAsync(string barkod)
        {
            try
            {
                using var connection = new SqliteConnection(_connectionString);
                await connection.OpenAsync();

                const string selectCommand = "SELECT * FROM Artikuj WHERE Barkod = @Barkod";
                using var command = new SqliteCommand(selectCommand, connection);
                command.Parameters.AddWithValue("@Barkod", barkod);

                using var reader = await command.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    return MapReaderToArtikuj(reader);
                }

                return null;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting artikuj by barkod: {ex.Message}", ex);
            }
        }

        public async Task<List<Artikuj>> GetAllArtikujAsync()
        {
            try
            {
                var artikujList = new List<Artikuj>();

                using var connection = new SqliteConnection(_connectionString);
                await connection.OpenAsync();

                const string selectCommand = "SELECT * FROM Artikuj ORDER BY Emertimi";
                using var command = new SqliteCommand(selectCommand, connection);

                using var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    artikujList.Add(MapReaderToArtikuj(reader));
                }

                return artikujList;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting all artikuj: {ex.Message}", ex);
            }
        }

        public async Task<List<Artikuj>> SearchArtikujAsync(string searchTerm)
        {
            try
            {
                var artikujList = new List<Artikuj>();

                using var connection = new SqliteConnection(_connectionString);
                await connection.OpenAsync();

                const string searchCommand = @"
                    SELECT * FROM Artikuj 
                    WHERE Barkod LIKE @SearchTerm 
                       OR Emertimi LIKE @SearchTerm 
                       OR Njesia LIKE @SearchTerm 
                       OR Tipi LIKE @SearchTerm
                    ORDER BY Emertimi";

                using var command = new SqliteCommand(searchCommand, connection);
                command.Parameters.AddWithValue("@SearchTerm", $"%{searchTerm}%");

                using var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    artikujList.Add(MapReaderToArtikuj(reader));
                }

                return artikujList;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error searching artikuj: {ex.Message}", ex);
            }
        }

        public async Task<bool> SaveOrUpdateArtikujAsync(Artikuj artikuj)
        {
            try
            {
                var existing = await GetArtikujByBarkodAsync(artikuj.Barkod);
                if (existing != null)
                {
                    return await UpdateArtikujAsync(artikuj);
                }
                else
                {
                    return await InsertArtikujAsync(artikuj);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error saving or updating artikuj: {ex.Message}", ex);
            }
        }

        private static void AddParameters(SqliteCommand command, Artikuj artikuj)
        {
            command.Parameters.AddWithValue("@Barkod", artikuj.Barkod);
            command.Parameters.AddWithValue("@Emertimi", artikuj.Emertimi);
            command.Parameters.AddWithValue("@Njesia", artikuj.Njesia);
            command.Parameters.AddWithValue("@DataSkadences", artikuj.DataSkadences.ToString("yyyy-MM-dd"));
            command.Parameters.AddWithValue("@Cmimi", artikuj.Cmimi);
            command.Parameters.AddWithValue("@Lloj", artikuj.Lloj);
            command.Parameters.AddWithValue("@KaTVSH", artikuj.KaTVSH);
            command.Parameters.AddWithValue("@Tipi", artikuj.Tipi);
        }

        private static Artikuj MapReaderToArtikuj(SqliteDataReader reader)
        {
            return new Artikuj
            {
                Barkod = reader["Barkod"].ToString() ?? string.Empty,
                Emertimi = reader["Emertimi"].ToString() ?? string.Empty,
                Njesia = reader["Njesia"].ToString() ?? string.Empty,
                DataSkadences = ParseDateSafely(reader["DataSkadences"].ToString()),
                Cmimi = Convert.ToDecimal(reader["Cmimi"]),
                Lloj = reader["Lloj"].ToString() ?? "I",
                KaTVSH = Convert.ToInt32(reader["KaTVSH"]),
                Tipi = reader["Tipi"].ToString() ?? "Ushqimore"
            };
        }

        private static DateTime ParseDateSafely(string? dateString)
        {
            if (string.IsNullOrWhiteSpace(dateString))
                return DateTime.Now.AddMonths(6);

            string[] formats = { "yyyy-MM-dd", "MM/dd/yyyy", "dd/MM/yyyy", "yyyy-MM-dd HH:mm:ss" };
            
            foreach (var format in formats)
            {
                if (DateTime.TryParseExact(dateString, format, null, System.Globalization.DateTimeStyles.None, out DateTime result))
                    return result;
            }

            if (DateTime.TryParse(dateString, out DateTime standardResult))
                return standardResult;

            return DateTime.Now.AddMonths(6);
        }

        public string GetDatabasePath() => _databasePath;

        public async Task<bool> ExistsByBarkodAsync(string barkod)
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            const string query = "SELECT COUNT(*) FROM Artikuj WHERE Barkod = @Barkod";
            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@Barkod", barkod);

            var count = Convert.ToInt32(await command.ExecuteScalarAsync());
            return count > 0;
        }

        public async Task<bool> ExistsByEmrimiAsync(string emertimi)
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            const string query = "SELECT COUNT(*) FROM Artikuj WHERE LOWER(Emertimi) = LOWER(@Emertimi)";
            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@Emertimi", emertimi);

            var count = Convert.ToInt32(await command.ExecuteScalarAsync());
            return count > 0;
        }

        public async Task<List<string>> GetSuggestionsAsync(string searchTerm, int maxResults = 10)
        {
            var suggestions = new List<string>();
            
            if (string.IsNullOrWhiteSpace(searchTerm) || searchTerm.Length < 2)
                return suggestions;

            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            const string query = @"
                SELECT DISTINCT Emertimi 
                FROM Artikuj 
                WHERE LOWER(Emertimi) LIKE LOWER(@SearchTerm) 
                   OR LOWER(Barkod) LIKE LOWER(@SearchTerm)
                ORDER BY Emertimi 
                LIMIT @MaxResults";

            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@SearchTerm", $"%{searchTerm}%");
            command.Parameters.AddWithValue("@MaxResults", maxResults);

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                var suggestion = reader["Emertimi"].ToString();
                if (!string.IsNullOrEmpty(suggestion))
                    suggestions.Add(suggestion);
            }

            return suggestions;
        }
    }
}