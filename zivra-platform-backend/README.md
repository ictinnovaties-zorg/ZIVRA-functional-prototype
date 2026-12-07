# ZIVRA Platform Backend

Backend service for the ZIVRA Platform. It provides core API functionality, authentication, real-time communication (WebSockets/SignalR), database access via PostgreSQL, and file storage via Azure Blob Storage.

## Overview

The backend is responsible for:

- Authentication and role-based access control (JWT)
- Patient, therapist, and administrator management
- Rehabilitation session processing
- Game and session data storage
- Real-time communication via WebSockets / SignalR between the XR plugin and the frontend
- File storage using Azure Blob Storage

## API Documentation

The publicly available API documentation can be found at the following URL:

- [Documentation](https://zivra-backend.azurewebsites.net/docs/)

## Solution Structure

### ZivraPlatformAPI

Main backend project containing the core logic and API.

### Tests

Contains the automated tests that are executed in the CI/CD pipeline.

### tester-app

Console application used to test WebSocket connections.

### editorconfig

Configuration file to maintain consistent coding styles across editors.

### bitbucket-pipelines

CI/CD pipeline definitions using Bitbucket Pipelines.

---

## Packages Used

Below is a list of the main NuGet packages used in this solution, with their versions:

**ZivraPlatformAPI**

- Azure.Storage.Blobs: 12.23.0
- DotNetEnv: 3.1.1
- Fhir.Metrics: 1.3.0
- Microsoft.AspNetCore.Authentication.JwtBearer: 8.0.14
- Microsoft.AspNetCore.Identity.EntityFrameworkCore: 8.0.14
- Microsoft.AspNetCore.OpenApi: 8.0.11
- Microsoft.AspNetCore.SignalR: 1.2.0
- Microsoft.AspNetCore.SignalR.Client: 9.0.1
- Microsoft.EntityFrameworkCore: 9.0.2
- Microsoft.EntityFrameworkCore.Design: 9.0.2
- Microsoft.EntityFrameworkCore.Tools: 9.0.2
- Npgsql.EntityFrameworkCore.PostgreSQL: 9.0.3

**Tests**

- Microsoft.AspNetCore.Mvc.Testing: 8.0.14
- Microsoft.EntityFrameworkCore: 9.0.2
- Microsoft.EntityFrameworkCore.InMemory: 8.0.15
- Microsoft.NET.Test.Sdk: 17.8.0
- Moq: 4.20.72
- NUnit: 3.14.0
- NUnit.Analyzers: 3.9.0
- NUnit3TestAdapter: 4.5.0
- System.Text.Json: 9.0.0
- coverlet.collector: 6.0.0

**tester-app**

- Microsoft.AspNetCore: 2.3.0
- Microsoft.AspNetCore.SignalR: 1.2.0
- Microsoft.AspNetCore.SignalR.Client: 9.0.1
- Microsoft.VisualStudio.Azure.Containers.Tools.Targets: 1.21.0
- WebSocketSharp: 1.0.3-rc11

---

# Setup Guide

This guide explains how to run the project on your local machine.

---

## Requirements

Ensure the following are installed and configured on your system:

- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download)
- PostgreSQL Database
- Azure Storage Account with a container named `bvh-container-storage`

---

## Getting Started

1. Clone the repository
2. Verify that .NET 8 is installed on your machine by opening a terminal and executing the following command:

```bash
dotnet --version
```

3. Open the project and create a `.env` file in the `ZivraPlatformAPI` directory if one does not already exist. Make sure the `.env` file contains the following variables (replace the placeholders with your actual values):

```
AZURE_STORAGE_BLOB_ENDPOINT=<URL>
AZURE_STORAGE_SAS_TOKEN=<TOKEN>
AZURE_STORAGE_READ_SAS_TOKEN=<TOKEN_WITH_READ_PERMISSIONS_ON_VIDEO_CONTAINER>
JWT_KEY=<SECRET JWT KEY>
DB_CONNECTION_STRING=Host=<URL>;Port=<Portnumber>;Database=<DBName>;Username=<User>;Password=<Password>;SslMode=Require
ADMIN_EMAIL=<FIRST ADMIN EMAIL>
ADMIN_PASSWORD=<FIRST ADMIN PASSWORD>
```

Provide your own Azure storage account and PostgreSQL database if you are running the backend locally.

######

## Running Database Migrations

This section covers how to run the database migrations. Running the migrations should be done after the setup process is completed.

Before starting make sure the `DB_CONNECTION_STRING` in your `ZivraPlatformAPI/.env` file is correct and points to the database you want to run the migrations on.

Two ways of executing migrations will be covered:

- Through the package manager console in Visual Studio
- Through the command line using the dotnet CLI

### Using the Package Manager Console

If you are using Visual Studio you can use the package manager console to run the migrations. To do this follow the steps below:

1. Open the Package Manager Console in Visual Studio (Tools > NuGet Package Manager > Package Manager Console).
2. In the Package Manager Console, make sure the Default Project is set to `ZivraPlatformAPI`.
3. Run the following command to apply the migrations:

```bash
Update-Database
```

### Using the Command Line (dotnet CLI)

If you prefer to use the command line, you can use the dotnet CLI to run the migrations. To do this follow the steps below:

1. Open a terminal or command prompt and navigate to the project directory.
2. Make sure you have the dotnet ef tools installed. If not, you can install them globally using the following command:

```bash
dotnet tool install --global dotnet-ef
```

3. If not already done, restore the project dependencies by running:

```bash
dotnet restore
```

4. Run the following command to apply the migrations:

```bash
dotnet ef database update --project ZivraPlatformAPI/ZivraPlatformAPI.csproj --startup-project ZivraPlatformAPI/ZivraPlatformAPI.csproj
```

---

## Running the Application

To run the application, follow these steps:

### Running with Visual Studio

1. Ensure that your database is up and running and that the connection string in your `.env` file is correct.
2. Open the solution in Visual Studio.
3. Set `ZivraPlatformAPI` as the startup project if not already set.
4. Press the play button (or press F5) to start the application. The API will open to the Swagger documentation.

### Running with Command Line

1. Ensure that your database is up and running and that the connection string in your `.env` file is correct.
2. Open a terminal or command prompt and navigate to the project directory.
3. Run the following command to start the application:

```bash
dotnet run --project ZivraPlatformAPI/ZivraPlatformAPI.csproj
```

4. The API will start on http://localhost:5090/ and you can access the swagger documentation at http://localhost:5090/swagger.

---

## Admin Account Setup

All user registration endpoints (`/api/Auth/register/patient`, `/register/therapist`, `/register/administrator`) require an Administrator JWT token. This means a first admin account must exist in the database before any users can be created.

### How it works

On startup, the application automatically:

1. Creates the three roles (`Administrator`, `Therapist`, `Patient`) if they don't exist yet.
2. Checks if any Administrator account already exists in the database.
3. If **no admin exists**, it creates one using the `ADMIN_EMAIL` and `ADMIN_PASSWORD` values from your `.env` file.
4. If an admin already exists, it does nothing.

This only ever runs once — after the first admin account is in the database, the env vars are ignored on future startups.

### Password requirements

The password must satisfy ASP.NET Identity's default policy:

- At least 6 characters
- At least 1 uppercase letter
- At least 1 lowercase letter
- At least 1 digit
- At least 1 special character (e.g. `!`, `@`, `#`)

### Confirming it worked

After starting the app, check the console output. You should see:

```

Seeded default Administrator account <your email>.

```

If you see the following warning instead, the `ADMIN_EMAIL`/`ADMIN_PASSWORD` variables were not set or not loaded:

```

No Administrator account exists and ADMIN_EMAIL/ADMIN_PASSWORD are not set; skipping default admin seeding.

```

### Setting up on a fresh database

1. Add `ADMIN_EMAIL` and `ADMIN_PASSWORD` to `ZivraPlatformAPI/.env`.
2. Run `Update-Database` in the Package Manager Console.
3. Start the application — the admin is created automatically.
4. Log in via `POST /api/Auth/login` with those credentials to get a JWT token.
5. Use that token to create further patient, therapist, or admin accounts via the register endpoints.

### If an admin already exists in the database

If a previous admin account exists (e.g. from a prior setup) and you do not know its credentials, you can reset by running the following SQL directly on the database, then restarting the app:

```sql
-- Find the existing admin
SELECT u."Id", u."Email"
FROM "AspNetUsers" u
INNER JOIN "AspNetUserRoles" ur ON u."Id" = ur."UserId"
INNER JOIN "AspNetRoles" r ON ur."RoleId" = r."Id"
WHERE r."Name" = 'Administrator';

-- Remove the existing admin (replace <id> with the Id from above)
DELETE FROM "AspNetUserRoles" WHERE "UserId" = '<id>';
DELETE FROM "AspNetUsers" WHERE "Id" = '<id>';
```

After restarting, the seeder will create a fresh admin from your `.env` values.

---

## Running Tests

To run the automated tests, follow these steps:

1. Ensure that the `.env` file in the Tests project is correctly configured with the required environment variables.
2. Open a terminal or command prompt and navigate to the project directory.
3. Run the following command to execute the tests:

```bash
dotnet test
```

or by right-clicking the `Tests` project in Visual Studio and selecting "Run Tests".

---