
using System;
using Microsoft.Data.Sqlite;
using Dapper;

namespace Coding_Tracker
{
    public class DBHandler
    {
        public string ConnectionString { get; }
        private SqliteConnection Connection { get; }
        public DBHandler(string connectionString)
        {
            this.ConnectionString = connectionString;
            Connection = new SqliteConnection(ConnectionString);
            Connection.Open();
            InitializeDatabase();
        }
        ~DBHandler()
        {
            Connection.Close();
        }

        public void InitializeDatabase()
        {
            using var cmd = Connection.CreateCommand();
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Sessions(
                ID INTEGER PRIMARY KEY AUTOINCREMENT,
                Date TEXT NOT NULL,
                Start TEXT NOT NULL,
                End TEXT,
                Duration TEXT NOT NULL DEFAULT 0,

                UNIQUE(Date, Start, End)
                )";
            cmd.ExecuteNonQuery();
        }

        public void PopulateDatabase()
        {            
            List<CodingSession> examples = new List<CodingSession>
            {
                new CodingSession(null, new DateOnly(2024, 6, 1), new DateTime(2024, 6, 1, 9, 0, 0), new DateTime(2024, 6, 1, 10, 30, 0)),
                new CodingSession(null, new DateOnly(2024, 6, 2), new DateTime(2024, 6, 2, 14, 0, 0), new DateTime(2024, 6, 2, 15, 45, 0)),
                new CodingSession(null, new DateOnly(2024, 6, 3), new DateTime(2024, 6, 3, 18, 0, 0), new DateTime(2024, 6, 3, 19, 15, 0)),
                new CodingSession(null, new DateOnly(2024, 6, 4), new DateTime(2024, 6, 4, 20, 0, 0), new DateTime(2024, 6, 4, 21, 30, 0)),
                new CodingSession(null, new DateOnly(2024, 6, 5), new DateTime(2024, 6, 5,8 ,30 ,0 ), new DateTime(2024 ,6 ,5 ,9 ,45 ,0 )),
                new CodingSession(null ,new DateOnly(2024 ,6 ,6 ), new DateTime(2024 ,6 ,6 ,13 ,0 ,0 ), new DateTime(2024 ,6 ,6 ,14 ,30 ,0)),
                new CodingSession(null ,new DateOnly(2024 ,6 ,7 ), new DateTime(2024 ,6 ,7 ,17 ,0 ,0 ), new DateTime(2024 ,6 ,7 ,18 ,15 ,0 ))
            };
            string cmd= @"
                INSERT OR IGNORE INTO Sessions (Date, Start, End, Duration) 
                VALUES (@Date, @StartTime, @EndTime, @Duration)
                    ";
            foreach (var session in examples)
            {
                Connection.Execute(cmd, new { Date = session.ReadDate(), StartTime = session.ReadStartTime(), EndTime = session.ReadEndTime(), Duration = session.ReadDuration() });
            }
        }

        public void InsertSession(CodingSession session)
        {
            
            string cmd= @"
                INSERT OR IGNORE INTO Sessions (Date, Start, End, Duration) 
                VALUES (@Date, @StartTime, @EndTime, @Duration)";
            //aggiungere contrllo per sessioni che finiscono in un giorno diverso da quello di inizio
            Connection.Execute(cmd, new { Date = session.ReadDate(), StartTime = session.ReadStartTime(), EndTime = session.ReadEndTime(), Duration = session.ReadDuration() });
            
        }

        public void DeleteSession(int id)
        {
            string cmd = @"
                DELETE FROM Sessions 
                WHERE ID = @codice";
            Connection.Execute(cmd, new { codice = id });
        }

        public void UpdateSession(CodingSession session)
        {
            string cmd = @"
                UPDATE Sessions 
                SET Date = @Date, Start = @StartTime, End = @EndTime, Duration = @Duration
                WHERE ID = @Id";
            Connection.Execute(cmd, new { Date = session.ReadDate(), StartTime = session.ReadStartTime(), EndTime = session.ReadEndTime(), Duration = session.ReadDuration(), Id = session.Id });
            
        }
        public void ResetDatabase()
        {
            using var cmd = Connection.CreateCommand();
            cmd.CommandText = "DROP TABLE IF EXISTS Sessions";
            cmd.ExecuteNonQuery();
            InitializeDatabase();
        }
        public List<CodingSession> ReadSessions()
        {
            string cmd = "SELECT * FROM Sessions";

            return Connection.Query(cmd)
                .Select(row => new CodingSession
                {
                    Id = (int) row.ID,
                    Date = DateOnly.Parse(row.Date),
                    StartTime = DateTime.Parse(row.Start),
                    EndTime = DateTime.Parse(row.End)
                })
                .ToList();
        }
        public CodingSession? ReadSessionById(int id)
        {
            string cmd = "SELECT * FROM Sessions WHERE ID = @codice";

            return Connection.Query(cmd, new { codice = id })
                .Select(row => new CodingSession
                {
                    Id = (int)row.ID,
                    Date = DateOnly.Parse(row.Date),
                    StartTime = DateTime.Parse(row.Start),
                    EndTime = DateTime.Parse(row.End)
                })
                .FirstOrDefault();
        }
    }
}
