
using Microsoft.Extensions.Configuration;
using System;
using Spectre.Console;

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
            AnsiConsole.MarkupLine("[Yellow]\t\tCODING TRACKER[/]");
            choice= AnsiConsole.Prompt(
                new SelectionPrompt<int>()
                    .Title("[Blue]Select an option:[/]")
                    .AddChoices(1, 2, 3, 4, 5, 6, 0)
                    .UseConverter(option =>
                    {
                        return option switch
                        {
                            1 => "Insert Session",
                            2 => "Update Session",
                            3 => "Delete Session",
                            4 => "Read Sessions",
                            5 => "Populate Database with Examples",
                            6 => "Clear Database",
                            0 => "[Red]Exit[/]",
                            _ => "Unknown"
                        };
                    })
            );
            switch (choice)
            {
                case 1:
                    Console.Clear();
                    CodingSession newSession = new CodingSession();
                    newSession.Date = AnsiConsole.Prompt(
                        new TextPrompt<DateOnly>("Enter date [yellow](yyyy-MM-dd):[/]")
                            .Validate(date =>
                            {
                                if (date.Month < 1 || date.Month > 12)
                                    return ValidationResult.Error("[red]Invalid month. Must be between 1 and 12.[/]");
                                if (date.Day < 1 || date.Day > DateTime.DaysInMonth(date.Year, date.Month))
                                    return ValidationResult.Error($"[red]Invalid day. Must be between 1 and {DateTime.DaysInMonth(date.Year, date.Month)}.[/]");
                                return ValidationResult.Success();
                            })
                    );
                    newSession.StartTime = AnsiConsole.Prompt(
                        new TextPrompt<DateTime>("Enter start time [yellow](HH:mm):[/]")
                            .Validate(time =>
                            {
                                if (time.Hour < 0 || time.Hour > 23)
                                    return ValidationResult.Error("[red]Invalid hour. Must be between 0 and 23.[/]");
                                if (time.Minute < 0 || time.Minute > 59)
                                    return ValidationResult.Error("[red]Invalid minute. Must be between 0 and 59.[/]");
                                return ValidationResult.Success();
                            })
                    );
                    newSession.EndTime = AnsiConsole.Prompt(
                        new TextPrompt<DateTime>("Enter end time [yellow](HH:mm):[/]")
                            .Validate(time =>
                            {
                                if (time.Hour < 0 || time.Hour > 23)
                                    return ValidationResult.Error("[red]Invalid hour. Must be between 0 and 23.[/]");
                                if (time.Minute < 0 || time.Minute > 59)
                                    return ValidationResult.Error("[red]Invalid minute. Must be between 0 and 59.[/]");
                                return ValidationResult.Success();
                            })
                    );
                    // se l'ora di fine è precedente a quella di inizio, si assume che la sessione sia terminata il giorno successivo
                    if (newSession.EndTime <= newSession.StartTime)
                        newSession.EndTime = newSession.EndTime.AddDays(1); 
                    DB.InsertSession(newSession);
                    AnsiConsole.MarkupLine("[green]Session inserted successfully![/]");
                    Console.ReadKey();
                    break;
                case 2:
                    Console.Clear();
                    int updateId = AnsiConsole.Ask<int>("Enter [yellow]session ID [/]to update: ");
                    CodingSession sessionToUpdate = DB.ReadSessionById(updateId);
                    if (sessionToUpdate != null)
                    {   
                        AnsiConsole.Markup("[blue]Current session details: [/]");
                        Console.WriteLine(sessionToUpdate.ReadSession());
                        sessionToUpdate.Date = AnsiConsole.Prompt(
                            new TextPrompt<DateOnly>("Enter date [yellow](yyyy-MM-dd):[/]")
                                .Validate(date =>
                                {
                                    if (date.Month < 1 || date.Month > 12)
                                        return ValidationResult.Error("[red]Invalid month. Must be between 1 and 12.[/]");
                                    if (date.Day < 1 || date.Day > DateTime.DaysInMonth(date.Year, date.Month))
                                        return ValidationResult.Error($"[red]Invalid day. Must be between 1 and {DateTime.DaysInMonth(date.Year, date.Month)}.[/]");
                                    return ValidationResult.Success();
                                })
                        );
                        sessionToUpdate.StartTime = AnsiConsole.Prompt(
                            new TextPrompt<DateTime>("Enter start time [yellow](HH:mm):[/]")
                                .Validate(time =>
                                {
                                    if (time.Hour < 0 || time.Hour > 23)
                                        return ValidationResult.Error("[red]Invalid hour. Must be between 0 and 23.[/]");
                                    if (time.Minute < 0 || time.Minute > 59)
                                        return ValidationResult.Error("[red]Invalid minute. Must be between 0 and 59.[/]");
                                    return ValidationResult.Success();
                                })
                        );
                        sessionToUpdate.EndTime = AnsiConsole.Prompt(
                            new TextPrompt<DateTime>("Enter end time [yellow](HH:mm):[/]")
                                .Validate(time =>
                                {
                                    if (time.Hour < 0 || time.Hour > 23)
                                        return ValidationResult.Error("[red]Invalid hour. Must be between 0 and 23.[/]");
                                    if (time.Minute < 0 || time.Minute > 59)
                                        return ValidationResult.Error("[red]Invalid minute. Must be between 0 and 59.[/]");
                                    return ValidationResult.Success();
                                })
                        );
                        if (sessionToUpdate.EndTime <= sessionToUpdate.StartTime)
                        sessionToUpdate.EndTime = sessionToUpdate.EndTime.AddDays(1); 
                        DB.UpdateSession(sessionToUpdate);
                        AnsiConsole.MarkupLine("[green]Session updated successfully![/]");
                    }
                    else
                    {
                        AnsiConsole.Markup("[red]Session not found.[/]");
                    }
                    Console.ReadKey();
                    break;
                case 3:
                    Console.Clear();
                    int deleteId = AnsiConsole.Ask<int>("Enter [yellow]session ID [/]to delete: ");
                    if (DB.ReadSessionById(deleteId) != null)
                    {
                        DB.DeleteSession(deleteId);
                        AnsiConsole.MarkupLine("[green]Session deleted successfully![/]");
                    }
                    else
                    {
                        AnsiConsole.Markup("[red]Session not found.[/]");
                    }
                    Console.ReadKey();
                    break;
                case 4:
                    Console.Clear();
                    var sessions = DB.ReadSessions();
                    if (sessions.Count > 0)
                    {
                        /*
                        Console.WriteLine("Coding Sessions:");
                        foreach (var session in sessions)
                        {
                            Console.WriteLine(session.ReadSession());
                        }
                        */
                        var table = new Table()
                            .RoundedBorder()
                            .BorderColor(Color.Green)
                            .Title("[Yellow]Coding Sessions[/]");
                        table.AddColumn("[Blue]ID[/]", column => column.Centered());
                        table.AddColumn("[Blue]Date[/]", column => column.Centered());
                        table.AddColumn("[Blue]Start Time[/]", column => column.Centered());
                        table.AddColumn("[Blue]End Time[/]", column => column.Centered());
                        table.AddColumn("[Blue]Duration (minutes)[/]", column => column.Centered());

                        foreach (var session in sessions)
                        {
                            table.AddRow(
                                session.Id.ToString(),
                                session.ReadDate(),
                                session.ReadStartTime(),
                                session.ReadEndTime(),
                                session.ReadDuration()
                            );
                        }
                        AnsiConsole.Write(table);
                    }
                    else
                    {
                        AnsiConsole.Markup("[red]No sessions found.[/]");
                    }
                    Console.ReadKey();
                    break;
                case 5:
                    Console.Clear();
                    DB.PopulateDatabase();
                    AnsiConsole.MarkupLine("[green]Database populated with example sessions.[/]");
                    Console.ReadKey();
                    break;
                case 6:
                    Console.Clear();
                    DB.ResetDatabase();
                    AnsiConsole.MarkupLine("[green]Database cleared.[/]");
                    Console.ReadKey();
                    break;
                case 0:
                    Console.Clear();
                    AnsiConsole.Markup("[Blue]Exiting...[/]");
                    break;
                default:
                    Console.Clear();
                    AnsiConsole.Markup("[red]Invalid option. Please try again.[/]");
                    Console.ReadKey();
                    break;
            }
        }while (choice != 0);
    }
}