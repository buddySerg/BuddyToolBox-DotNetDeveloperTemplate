# Build Instructions

## Prerequisites

Before building and running the application, make sure the following software is installed::
- **.NET SDK 8.0 or later**
- **Visual Studio 2022 or later**
- **SQL Server** (if required by the application)

## Getting Started
Follow these steps to build and configure the application.

### 1. Clone the repository
Clone the repository to your local machine.

### 2. Open the solution
Open the solution file (.sln) in Visual Studio.

### 3. Restore NuGet packages.
Restore all required NuGet packages before building the application.

You can do this through Visual Studio or by running:
```cs
dotnet restore
```

### 4. Configure Authentication
Configure the authentication settings in the corresponding .csproj file according to your requirements.
```CS
<!-- Features -->
<EnableAuthentication>true</EnableAuthentication>
```
Set EnableAuthentication to true to enable authentication or false to disable it.

### 5. Configure the SQL Database
Update the SQL database settings in appsettings.json according to your environment.
```json
"Sql": {
    "Server": "localhost\\SQLEXPRESS",
    "Database": "myDatabase",
    "UseIntegratedSecurity": true,
    "TrustServerCertificate": true,
    "Encrypt": true
  }
```
**Note:** Adjust the server name and database name to match your SQL Server configuration.

### 6. Configure Logging

The application uses **Serilog** for structured logging.
   
Update the Serilog configuration in appsettings.json according to your requirements.

```json
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft": "Error",
        "System": "Error",
        "Microsoft.EntityFrameworkCore.Database.Command": "Error"
      }
    },
    "WriteTo": [
      {
        "Name": "File",
        "Args": {
          "outputTemplate": "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff} {Level}] => {Message:lj}{NewLine}{Exception}",
          "path": "logs/app-.log",
          "rollingInterval": "Day",
          "retainedFileCountLimit": 7
        }
      }
    ],
    "Enrich": [
      "FromLogContext",
      "WithThreadId",
      "WithMachineName"
    ]
  }
```
### 6. Build and run the application.

## Final Notes

Thank you for using the **.NET Developer Template!**

I hope this template provides a solid foundation for your development projects.

Happy coding and have fun building great applications!  🚀



