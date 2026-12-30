# Snack-Track

A full-stack e-commerce platform for online snack shopping, built with C#, ASP.NET Web Forms, WCF and SQL Server. Features include user authentication, product management, shopping carts, wishlists, order processing and an administrative dashboard.

Web Wizards created this project in 2024 under the name **Snack-Trek**, which appears in the Visual Studio solutions and service names.

The ASP.NET Web Forms storefront calls a WCF service over HTTP. The service uses LINQ to SQL to read and write data in SQL Server LocalDB. Both solutions target .NET Framework 4.7.2.

## Run locally on Windows

1. Install Visual Studio with ASP.NET and web development, the .NET Framework 4.7.2 targeting pack, IIS Express and SQL Server LocalDB.
2. Open `SnackTrekService/SnackTrekService.sln` and `SnackTrekApplication/SnacktrekApplication.sln` in separate Visual Studio windows. Restore NuGet packages for each solution.
3. Configure the database before starting the service. The original project expects a local file named `]SnackTrekDatabase.mdf` in `SnackTrekService/SnackTrekService/App_Data/`. The leading bracket is part of the filename. If using a separate SQL Server database, update `_SnackTrekDatabaseConnectionString` in the service's `Web.config` and remove the local MDF and LDF project entries if unused.
4. Start the service with IIS Express. Verify that [SnackTrek.svc](http://localhost:59513/SnackTrek.svc) loads. If you use another port, change the endpoint in the storefront's `Web.config`.
5. Start the storefront and open [Home.aspx](http://localhost:60396/Home.aspx).

Local database files and records are excluded from this repository. A compatible database is required. See `SnackTrekService/SnackTrekService/SnackTrekDataClasses.dbml` for the table and relationship mappings.
