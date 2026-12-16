# Student Record Management System

## Developer

BUMATAY, JAY-ROWEEN B.

National Teachers College | BSIT | ITELEC2

## Project Overview

The Student Record Management System is a C# Windows Forms
application integrated with SQL Server LocalDB. It allows
users to create, read, update, and delete fictional student
records securely.

This project integrates the Week 3 GUI prototype, Week 4
database CRUD implementation, and Week 5 object-oriented
design improvements.

## Features

- Create, read, update, and delete student records
- Persistent SQL Server database storage
- Required-field and character-length validation
- Numeric and year-level range validation
- Parameterized SQL queries
- Primary-key-based update and deletion
- Deletion confirmation
- Friendly database error handling
- Keyboard-based record selection
- Encapsulated student data model

## Technologies Used

- C#
- Windows Forms
- Microsoft Visual Studio
- .NET
- SQL Server LocalDB
- Microsoft.Data.SqlClient
- Git and GitHub

## Prerequisites

- Windows operating system
- Visual Studio with the .NET desktop development workload
- .NET SDK matching the project's target framework
- SQL Server Express LocalDB
- SQL Server Object Explorer or an equivalent SQL query tool

## Installation and Setup

1. Clone or download this GitHub repository.
2. Open the StudentRecordManagementSystem.slnx solution in Visual Studio.
3. Restore the required NuGet packages.
4. Open View > SQL Server Object Explorer.
5. Connect to (localdb)\MSSQLLocalDB.
6. Open DatabaseSetup.sql in a SQL query window.
7. Execute the entire SQL script.
8. Verify that StudentRecordsDB and dbo.Students exist.
9. Build the solution using Ctrl + Shift + B.
10. Press F5 to run the application.

## Database Configuration

Database: StudentRecordsDB

Table: dbo.Students

Server: (localdb)\MSSQLLocalDB

The application uses Windows integrated authentication.
No database username or password is required.

The database setup script is located in the repository
root as DatabaseSetup.sql.

## Database Structure

| Column | Data Type | Constraint |
| --- | --- | --- |
| StudentId | INT | Primary Key, Identity |
| FullName | NVARCHAR(100) | NOT NULL |
| Course | NVARCHAR(20) | NOT NULL |
| YearLevel | INT | NOT NULL, CHECK 1-4 |

## Class Design

### Student

Represents an individual student record. It uses public
properties with private setters and validates student
information through its constructor and UpdateDetails method.

### StudentRepository

Handles database connections and CRUD operations.
It uses explicitly typed SQL parameters, resource disposal,
and affected-row verification.

### Form1

Handles the graphical user interface, input validation,
record selection, button events, and user feedback.
SQL commands are kept outside the GUI event handlers.

## Application Usage

- Add: Enter valid student details and click Add.
- Read: Click Read to retrieve stored student records.
- Update: Select a record, edit its details, and click Update.
- Delete: Select a record, click Delete, and confirm.

Valid year levels range from 1 to 4.

## Testing Results

The Week 5 integrated system passed 13 functional tests:

- Valid lower and upper boundaries
- Apostrophe input
- Database persistence
- Targeted record update
- Canceled and confirmed deletion
- Blank input
- Nonnumeric year level
- Below-minimum year level
- Above-maximum year level
- Missing record selection
- Keyboard selection
- Database connection failure handling

The database connection was restored after failure testing,
and the final database contents were verified through SQL.

## Security and Privacy

The application uses fictional student data only.
Parameterized queries prevent user input from being
interpreted as SQL commands.

Database credentials and real personal student records
must not be committed to the repository.

## Development Milestones

- Week 3: Windows Forms GUI prototype
- Week 4: Secure SQL Server CRUD integration
- Week 5: OOP integration and final system testing

The completed Week 4 version is preserved in the
week4-submission branch.

## Project Purpose

This application was developed for educational purposes
as part of the ITELEC2 C# Language course.
---

## Week 6 Release - Version 1.1.0

### New Features

- Multi-form login and first-time account creation.
- PBKDF2-SHA256 password hashing with 600,000 iterations.
- Random 16-byte salts and 32-byte password hashes.
- Parameterized SQL authentication and CRUD operations.
- Persistent course settings stored in AppData.
- CSV export with proper comma and quotation handling.
- Visible application version.
- Application activity and error logging.
- Friendly file and database error messages.

### Database Setup

For a fresh database, execute DatabaseSetup.sql,
followed by DatabaseUpgrade_Week6.sql.

Existing Week 5 installations require the Week 6
database upgrade script.

Create an initial account during the first launch.
No default password is supplied.

### Local Application Files

Settings and application logs are stored under:

`%APPDATA%\StudentRecordManagementSystem`

### Verified Tests

- Successful and unsuccessful authentication.
- Login cancellation and application exit.
- Salt and password hash storage.
- Settings persistence and restoration.
- CSV export and Microsoft Excel compatibility.
- Failed-login and failed-save logging.
- Recovery after a controlled file-access error.
- Student record creation, reading, updating and deletion.

### Development Requirements

- Windows
- Visual Studio with .NET desktop development workload
- .NET 10 Windows Desktop Runtime
- SQL Server Express LocalDB

### Security Scope

This academic desktop application uses a local database
and application-level authentication. Local administrators
and database owners retain access to their environment.

### Deployment Status

ClickOnce installation and update verification are pending.


## Week 6 Deployment and Maintenance

### Release History

| Version | Description |
|---|---|
| 1.1.0 | Secure login, AppData settings, CSV reporting, version display, logging, and initial ClickOnce deployment |
| 1.1.1 | Visible version in the window title and verified automatic ClickOnce update |

### Deployment Verification

- Release build completed successfully.
- ClickOnce installation verified outside Visual Studio.
- Installed application launched from the Windows Start menu.
- Automatic update from 1.1.0 to 1.1.1 completed silently.
- Existing login credentials, four test student records, and saved settings were preserved.
- CSV export verified using Microsoft Excel.

### Security Maintenance

Microsoft.Bcl.Cryptography was updated from 10.0.15 to 10.0.16 after a high-severity dependency vulnerability was detected. The subsequent NuGet vulnerability scan passed.

### Installation Requirements

- Windows x64
- Compatible .NET 10 Desktop Runtime
- SQL Server LocalDB
- DatabaseSetup.sql
- DatabaseUpgrade_Week6.sql

Initialize the database before launching on a new Windows account or computer.

### Known Limitations

- Deployment and automatic updating were verified using the current Windows account.
- Separate-account or second-computer installation remains unverified.
- The ClickOnce update source is a local public documents folder.
- ClickOnce manifests are unsigned for academic testing.
- The machine-wide .NET runtime security update remains pending.
- LocalDB is intended for local academic use, not production multi-user deployment.

### Maintenance and Rollback

Versioned deployment archives and the Week 5 database backup are retained. If an update fails, investigate application logs, preserve current data, and recover using the previous verified release where appropriate.


