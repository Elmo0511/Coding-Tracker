
using Microsoft.Extensions.Configuration;

namespace Coding_Tracker;
partial class Program
{


    static void Main(string[] args)
    {
        //accesso al file di configurazione ed assegnazione di connectionstring
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
            .Build();

        string connectionString = configuration.GetValue<string>("ConnectionString");

        DBHandler DB = new DBHandler(connectionString);
        int choice = -1;

        do
        {
            Console.Clear();
            Console.WriteLine("\t\tCODING TRACKER");
            Console.WriteLine("1. Insert Session");
            Console.WriteLine("2. Update Session");
            Console.WriteLine("3. Delete Session");
            Console.WriteLine("4. Read Sessions");
            Console.WriteLine("5. Populate Database with Examples");
            Console.WriteLine("6. Clear Database");
            Console.WriteLine("0. Exit");
            Console.Write("Choose an option: ");
            choice = int.Parse(Console.ReadLine());
            switch (choice)
            {
                case 1:
                    Console.Clear();
                    CodingSession newSession = new CodingSession();
                    Console.Write("Enter date (yyyy-MM-dd): ");
                    newSession.Date = DateOnly.Parse(Console.ReadLine());
                    Console.Write("Enter start time (HH:mm): ");
                    newSession.StartTime = newSession.Date.ToDateTime(TimeOnly.Parse(Console.ReadLine()));
                    Console.Write("Enter end time (HH:mm): ");
                    newSession.EndTime = newSession.Date.ToDateTime(TimeOnly.Parse(Console.ReadLine()));
                    DB.InsertSession(newSession);
                    Console.WriteLine("Session inserted.");
                    Console.ReadKey();
                    break;
                case 2:
                    Console.Clear();
                    Console.Write("Enter session ID to update: ");
                    int updateId = int.Parse(Console.ReadLine());
                    CodingSession sessionToUpdate = DB.ReadSessionById(updateId);
                    if (sessionToUpdate != null)
                    {
                        Console.WriteLine("Current session details:");
                        Console.WriteLine(sessionToUpdate.ReadSession());
                        Console.Write("Enter new date (yyyy-MM-dd): ");
                        sessionToUpdate.Date = DateOnly.Parse(Console.ReadLine());
                        Console.Write("Enter new start time (HH:mm): ");
                        sessionToUpdate.StartTime = sessionToUpdate.Date.ToDateTime(TimeOnly.Parse(Console.ReadLine()));
                        Console.Write("Enter new end time (HH:mm): ");
                        sessionToUpdate.EndTime = sessionToUpdate.Date.ToDateTime(TimeOnly.Parse(Console.ReadLine()));
                        DB.UpdateSession(sessionToUpdate);
                        Console.WriteLine("Session updated.");
                    }
                    else
                    {
                        Console.WriteLine("Session not found.");
                    }
                    Console.ReadKey();
                    break;
                case 3:
                    Console.Clear();
                    Console.Write("Enter session ID to delete: ");
                    int deleteId = int.Parse(Console.ReadLine());
                    if (DB.ReadSessionById(deleteId) != null)
                    {
                        DB.DeleteSession(deleteId);
                        Console.WriteLine("Session deleted.");
                    }
                    else
                    {
                        Console.WriteLine("Session not found.");
                    }
                    Console.ReadKey();
                    break;
                case 4:
                    Console.Clear();
                    var sessions = DB.ReadSessions();
                    if (sessions.Count > 0)
                    {
                        Console.WriteLine("Coding Sessions:");
                        foreach (var session in sessions)
                        {
                            Console.WriteLine(session.ReadSession());
                        }
                    }
                    else
                    {
                        Console.WriteLine("No sessions found.");
                    }
                    Console.ReadKey();
                    break;
                case 5:
                    Console.Clear();
                    DB.PopulateDatabase();
                    Console.WriteLine("Database populated with example sessions.");
                    Console.ReadKey();
                    break;
                case 6:
                    Console.Clear();
                    DB.ResetDatabase();
                    Console.WriteLine("Database cleared.");
                    Console.ReadKey();
                    break;
                case 0:
                    Console.Clear();
                    Console.WriteLine("Exiting...");
                    break;
                default:
                    Console.Clear();
                    Console.WriteLine("Invalid option. Please try again.");
                    Console.ReadKey();
                    break;
            }
        }while (choice != 0);
    }
}