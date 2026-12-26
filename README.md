[![College Management System CI](https://github.com/HadiMch/College-Management-System/actions/workflows/dotnet-framework.yml/badge.svg?branch=main)](https://github.com/HadiMch/College-Management-System/actions/workflows/dotnet-framework.yml)

# College Management System

A C# Windows Forms desktop application for basic college administration workflows.

## Features

- Administrative dashboard and navigation
- Student record management
- Department management
- Teacher information management
- Fee deposit management
- SQL Server database scripts and typed datasets

## Technology

- C#
- .NET Framework 4.5 / Windows Forms
- SQL Server
- Visual Studio

## Verification

GitHub Actions validates the Visual Studio solution and project configuration, installs the .NET Framework 4.5 reference assemblies on a Windows runner, and builds the Release solution with MSBuild. GitHub Actions builds the Release solution on every push and pull request. This confirms compilation; database connectivity and full Windows desktop runtime behavior still require local verification.

## CI build artifact

Successful GitHub Actions runs publish the Windows Release output as the `college-management-system-windows-release-build` artifact. It is a .NET Framework 4.5 desktop build and still requires a configured SQL Server database and local administrator credentials.

## Run Locally

1. Open `sln-file/CollegeManagementSystem.sln` in Visual Studio with the .NET Framework 4.5 developer tools installed.
2. Install SQL Server Express and create the `CollegeDB` database.
3. Review and run `SRCs-and-DataSets/SQLQuery1.sql` to create the sample tables.
4. Update the local connection string in `SRCs-and-DataSets/App.config` for your SQL Server instance.
5. Configure the administrator login before launching the app by setting:
   - `COLLEGE_ADMIN_USERNAME`
   - `COLLEGE_ADMIN_PASSWORD`
6. Build and run the Windows Forms project.

The application no longer contains a hard-coded default administrator username or password. If the environment variables are missing, login is refused. Database access is configured through the named connection string in `App.config`; update it for your own SQL Server instance. No developer-machine hostname is embedded in the source.

## Security and Limitations

This is an academic desktop prototype, not a production-ready student information system. The current administrator check uses local environment variables and is not a replacement for a managed identity provider, role-based authorization, or secure credential provisioning. The SQL login schema uses a `VARCHAR(255)` password field intended for salted password hashes; never store plaintext passwords. Review authorization, input validation, audit logging, backups, and privacy controls before any real institutional use.

## Project Structure

- `SRCs-and-DataSets/` — Windows Forms source, datasets, configuration and SQL script
- `DataBase/` — database-related project files
- `assests/` — UI image assets
- `sln-file/` — Visual Studio solution

## Author

**Hadi Mcheimech** — [GitHub](https://github.com/HadiMch) · [LinkedIn](https://www.linkedin.com/in/hadi-mcheimech-a23791309)
