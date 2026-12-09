WEEK 5 — MILESTONE 1: MIDTERM PREPARATION AND DEFENSE
Project: Student Records Management System

PROJECT OVERVIEW
A Windows Forms desktop application for managing fictional student records. It uses C# and SQL Server LocalDB.

PREREQUISITES
- Windows 10/11
- Visual Studio 2022 with .NET desktop development workload
- .NET 8 SDK
- SQL Server Express LocalDB
- Internet access for the first NuGet restore, if the Microsoft.Data.SqlClient package is not cached

DATABASE SETUP
1. Open SQL Server Object Explorer in Visual Studio, or SQL Server Management Studio.
2. Connect to (localdb)\MSSQLLocalDB.
3. Open Database/Setup.sql and execute it.
4. Confirm that Week4StudentsDb and dbo.Students exist.

BUILD AND RUN
1. Open Week4_StudentRecords.csproj in Visual Studio.
2. Allow NuGet package restore.
3. Press F5.
4. Test Add, Read, Update, Delete, validation, apostrophe input and delete cancellation.

CLASS RESPONSIBILITIES
- Program: application entry point; starts MainForm.
- MainForm: Windows Forms user interface, input validation, user messages and calls to repository methods.
- Student: represents one student record using StudentId, FullName, Course and YearLevel properties.
- StudentRepository: database access; implements GetAll, Add, Update and Delete using typed SQL parameters.

DATA FLOW
User -> MainForm -> StudentRepository -> SQL Server LocalDB
SQL Server LocalDB -> StudentRepository -> MainForm grid

SECURITY AND SAFETY
- User-provided values are passed as typed SQL parameters.
- UPDATE and DELETE target one StudentId.
- SQL connections, commands and readers are disposed using using declarations.
- YearLevel is validated as an integer from 1 to 4 in the application and by a database CHECK constraint.
- The sample connection uses Windows Integrated Security; no database password is stored in source code.
- Use fictional records only.

IMPORTANT MIDTERM NOTES
- Run the app from a clean start before the defense.
- Complete actual test results and capture your own screenshots.
- The instructor's broken-code listing and peer source code were not supplied. Do not claim those were audited or peer-reviewed; use the report templates when the materials are provided.
- Create or update the Git repository yourself. The ZIP does not contain your real Git history or remote repository URL.
