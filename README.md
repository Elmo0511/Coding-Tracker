# Coding Tracker
A console application that keeps tracks of time spent coding using an sqlite database and spectre console for a better user interface

## Project Objectives

- This application must perform CRUD operation for logging your daily coding time.
- To show the data on the console, you should use the Spectre.Console library.
- You're required to have separate classes in different files 
- You should tell the user the specific format you want the date and time to be logged and not allow any other format.
- You'll need to create a configuration file called appsettings.json, which will contain your database path and connection strings (and any other configs you might need).
- You'll need to create a CodingSession class in a separate file. It will contain the properties of your coding session: Id, StartTime, EndTime, Duration. When reading from the database, you can't use an anonymous object, you have to read your table into a List of CodingSession.
- The user shouldn't input the duration of the session. It should be calculated based on the Start and End times
- The user should be able to input the start and end times manually.
- You need to use Dapper ORM for the data access instead of ADO.NET.
- Follow the DRY Principle, and avoid code repetition.
