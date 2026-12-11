Campus Events Management System (CEMS) is a web application developed for Project 1 of the COMP2052 course. The purpose of this application is to allow students to find campus events, register for activities, and manage their registrations.

Visitors can browse events, search by name or location, filter by category, and view event details. Participants can create an account, log in, register for available events, and cancel their registrations. Organizers can create, edit, publish, cancel, and delete eligible events. They can also view the participants registered for their events. Administrators can manage Organizer roles, categories, and events from different organizers.

This project was developed throughout ten lessons using C#, ASP.NET Core MVC, Razor, Entity Framework Core, ASP.NET Core Identity, SQL Server, HTML, and CSS. Visual Studio Code was used to develop the application, GitHub was used for version control, and Docker was used to run SQL Server on macOS.

The application uses authentication, authorization, ownership checks, input validation, and anti-forgery protection. It also prevents duplicate registrations and uses database transactions and locking to prevent registrations from exceeding event capacity.

The project was developed using .NET SDK 10.0.202, targeting .NET 10, SQL Server 2022 Developer Edition, and Entity Framework Core command-line tools version 10.0.13.

To download and build the project, run the following commands:

    git clone https://github.com/413J4N9R0/CampusEvents.git
    cd CampusEvents
    dotnet restore CampusEvents.slnx
    dotnet build CampusEvents.slnx

A compatible SQL Server instance and the Entity Framework Core tools are required to run the application locally.

The database connection must be configured using User Secrets. This prevents database passwords from being stored in the repository.

    dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=127.0.0.1,1433;Database=CampusEventsDb;User ID=sa;Password=YOUR_LOCAL_PASSWORD;Encrypt=True;TrustServerCertificate=True;" --project CampusEvents.csproj

Replace YOUR_LOCAL_PASSWORD with your local SQL Server password.

The following commands configure the development accounts:

    dotnet user-secrets set "SeedAccounts:Organizer:Email" "organizer@campus.local" --project CampusEvents.csproj
    dotnet user-secrets set "SeedAccounts:Organizer:Password" "YOUR_ORGANIZER_PASSWORD" --project CampusEvents.csproj
    dotnet user-secrets set "SeedAccounts:Administrator:Email" "admin@campus.local" --project CampusEvents.csproj
    dotnet user-secrets set "SeedAccounts:Administrator:Password" "YOUR_ADMIN_PASSWORD" --project CampusEvents.csproj

These accounts are intended for local development only.

Make sure SQL Server is running before applying the database migrations.

    dotnet ef migrations list --project CampusEvents.csproj --startup-project CampusEvents.csproj
    dotnet ef database update --project CampusEvents.csproj --startup-project CampusEvents.csproj

To start the application:

    dotnet run --project CampusEvents.csproj

Open the URL displayed in the terminal to access the application.

The project includes an xUnit test project located in tests/CampusEvents.Tests. The tests verify application behavior, database operations, registrations, event management, and access restrictions.

When running the tests on macOS, configure the local SQL Server test connection:

    read -s "SQL_PASSWORD?Enter local SQL password: "
    echo
    export CEMS_TEST_SQLSERVER="Server=127.0.0.1,1433;Database=master;User ID=sa;Password=${SQL_PASSWORD};Encrypt=True;TrustServerCertificate=True;"

Run the automated tests using:

    dotnet test CampusEvents.slnx -c Release

The Lesson 9 regression test completed successfully with 84 passed tests, zero failed tests, and zero skipped tests. The test environment must remain separate from the production database.

GitHub Actions is used for continuous integration and continuous deployment. The CI workflow builds the application, runs the automated tests, and creates a Release ZIP with a SHA-256 checksum. The CD workflow is configured to use the tested package and deploy it to Azure only after CI succeeds.

The workflows are located in:

.github/workflows/cems-ci.yml

.github/workflows/cems-deploy-azure.yml

The application is hosted using Azure App Service and Azure SQL Database. The deployment uses OpenID Connect instead of storing a permanent Azure client password in GitHub. The running application uses a separate database account with read and write permissions.

To create a Release package manually on macOS:

    dotnet publish CampusEvents.csproj -c Release -o artifacts/Cems-Release
    cd artifacts/Cems-Release
    zip -r ../cems-release.zip .
    cd ../..
    shasum -a 256 artifacts/cems-release.zip

An authorized deployment operator can deploy the package to the existing Azure App Service using Azure CLI:

    az login
    az account set --subscription "Azure for Students"
    az webapp deploy --resource-group CEMS-RG --name cems-413j4n9r0 --src-path artifacts/cems-release.zip --type zip

Production settings must be configured in Azure before deployment. Database migrations must be reviewed and applied separately using an authorized database account. Production credentials must never be committed to GitHub.

The deployed application can be accessed at:

[WEBSITE URL](https://cems-413j4n9r0-asd0bxbte0grf0hy.chilecentral-01.azurewebsites.net/)

Additional project documentation is available in the following files:

[Requirements Traceability Matrix](RTM.MD)

[Project Traceability](docs/Project1-Traceability.md)

[Production Readiness](docs/Production-Readiness.md)

[Operations SOP](docs/Operations-SOP.md)

[Recovery and Incident Response](docs/Recovery-and-Incident-Response.md)

This project demonstrates the development of a web application from its initial requirements to database integration, user management, security, testing, and cloud deployment.
