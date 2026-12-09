# iFOUND: Lost it? We found it.

Lost and Found Management System for STI College.
Finals project for IT1811 (C# Programming) and IT2003 (Advanced Database Management).

- C# Windows Forms, .NET Framework 4.8
- ADO.NET (System.Data.SqlClient)
- SQL Server Express LocalDB, T-SQL scripts

## What you need

- Visual Studio Community 2026 with the **.NET desktop development** and **Data storage and processing** workloads.
  The second one installs SQL Server Express LocalDB.
- Windows 10 or 11

## First time setup

1. Open PowerShell in this folder and run:

   ```powershell
   .\Setup.ps1
   ```

   This installs the app fonts (Rubik and Nunito Sans) for your Windows account, so the Visual Studio
   designer shows them, and creates the database `iFOUND\LostAndFoundDB.mdf` from the scripts in
   `Database\`. It does not need admin rights.

2. Open `iFOUND.sln` in Visual Studio and press **F5**.

To start over with fresh sample data, run `.\Setup.ps1 -RebuildDatabase`. The old database files are moved to
`Database\Backup_<date>` first. The sample dates are moved so the story always happens "today".

If PowerShell refuses to run the script, run this once and try again:

```powershell
Set-ExecutionPolicy -Scope CurrentUser RemoteSigned
```

## Sample accounts

Every sample account uses the password `ChangeMe123` and asks for a new password at the first login.

| Role    | ID number   | Name          |
|---------|-------------|---------------|
| Admin   | EMP-0201    | R. Villanueva |
| Faculty | EMP-0214    | M. Santos     |
| Student | 02000187654 | Ana Lopez     |
| Student | 02000191122 | Paolo Sy      |

There are also 1,200 more student accounts so the lists look like a real school year.
`Database\SampleClassList.csv` can be used to try **Accounts > Import class list**.

## How the app is organized

```
iFOUND.sln
├── iFOUND               Windows Forms app (the screens)
│   ├── Forms            one form per screen (.cs + .Designer.cs)
│   ├── Controls         reusable controls: buttons, inputs, tags, rail, list rows
│   ├── UI               colors (light and dark), fonts, icons, drawing helpers
│   ├── Fonts            Rubik, Nunito Sans and Font Awesome Free (with their licenses)
│   ├── Pages.cs         page names used for navigation
│   └── Program.cs       start-up: fonts, database check, login, main window
├── iFOUND.Data          class library (DLL) for the database
│   ├── DbHelper.cs      opens connections, runs queries and stored procedures
│   ├── PasswordHelper.cs
│   ├── Models\User.cs
│   └── Repositories     SQL for each part of the system (Items, Claims, Users, ...)
└── Database
    ├── 01_Schema.sql
    ├── 02_SeedData.sql
    ├── 03_Views_Procedures_Triggers.sql
    └── Setup-Database.ps1
```

Every screen can be opened in the Visual Studio designer. The colors are picked with the **ForeRole**,
**BackRole** and **BorderRole** properties (under the **iFOUND** group in the Properties window) instead of fixed
colors, so each screen works in both light and dark mode. After the first build, the custom controls show up in
the Toolbox.

A repository class is split into several files (for example `ItemRepository.cs`, `ItemRepository.Desk.cs`).
They are all `partial` parts of the same class, grouped by the screen that uses them.

## Who can do what

| Admin                        | Faculty (front desk)          | Student                       |
|------------------------------|-------------------------------|-------------------------------|
| Home dashboard               | Desk home                     | Browse found items            |
| Search everything            | Search                        | Claim an item with proof      |
| Review claims                | Log a found item (with photo) | Report a lost or found item   |
| All items, archive           | Give back with a claim ticket | My claims and claim tickets   |
| Accounts, import class list  | Review claims                 | My reports and matches        |
| Activity log, Reports        | My activity                   | Account settings              |
| Settings                     |                               |                               |

## Where the lessons are used

**IT1811**

| Topic | Where |
|-------|-------|
| Classes, properties, inheritance | `PageForm` and `DialogForm` are base forms; every control in `Controls\` inherits a WinForms control |
| Events and delegates | `PageNavigateEventHandler` (UI\PageNavigateEventArgs.cs), `Theme.ThemeChanged`, `NavRail.NavigateRequested` |
| Generics and collections | `List<T>`, `Dictionary<string, string>` in Pages.cs, `Stack<string>` for the Back history in MainForm |
| Exception handling | `InvalidInputException` (iFOUND.Data\Exceptions), try/catch on every database call |
| Threads | Rail badge counts (MainForm) and Search load on a background `Thread`, then update the form with `BeginInvoke` |
| Files and streams | `StreamReader` for the class list import, `StreamWriter` for Save as CSV in the activity log, `FileStream` for item and proof photos |
| Class library assembly | `iFOUND.Data` is a separate DLL project used by the app |
| ADO.NET | `DbHelper` with `SqlConnection`, `SqlCommand`, `SqlParameter`, `SqlDataAdapter` and `DataTable` |
| Printing | Release slip and reports use `PrintDocument` |

**IT2003**

| Topic | Where |
|-------|-------|
| Tables, keys, constraints | `01_Schema.sql`: 15 tables with primary keys, foreign keys, CHECK and DEFAULT constraints (`df_` names) |
| Indexes | `ix_Items_Status`, `ix_Items_DateFound`, `ix_Claims_ItemStatus`, ... |
| Views | `vw_PublicItems` (students never see hidden marks), `vw_ClaimQueue`, `vw_Dashboard`, `vw_ItemsNearArchive` |
| Stored procedures | `usp_LogItem`, `usp_SubmitClaim`, `usp_ApproveClaim`, `usp_GiveBack`, `usp_ArchiveItem`, `usp_RestoreItem`, `usp_RefreshItemReports`, `usp_RunMaintenance`, ... |
| Transactions + TRY...CATCH | Each procedure that changes more than one table; class list import and Settings use `SqlTransaction` from C# |

The diagrams are in `docs\diagrams`, as PNG images and as draw.io files to edit. The logo files are in `docs\assets`.

## Fonts and icons

The app loads Rubik and Nunito Sans from its own `Fonts` folder when it starts (`UI\BundledFonts.cs`)
and lets go of them when it closes, so it looks the same on a PC where the fonts were never installed.

Rubik and Nunito Sans are under the SIL Open Font License. Font Awesome Free icons are under the
SIL OFL / CC BY 4.0 licenses. The license files are in `iFOUND\Fonts`.
