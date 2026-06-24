# Inventory-Forecasting-and-Supply-Chain-Optimizer
Inventory Optimization &amp; Management System built with C# (.NET) and SQL Server featuring EOQ, Reorder Point (ROP), Safety Stock calculations, demand forecasting, and OOP design pattern.

📦 Inventory Forecasting & Supply Chain Optimizer


A console-based inventory management system built with C# (.NET 10) and SQL Server, demonstrating core OOP principles, design patterns, and relational database design.


📁 Project Structure

finalproject/
│
├── product.cs                  # Abstract base class (Encapsulation + Abstraction)
├── Perishableproduct.cs        # Derived class with expiry tracking (Inheritance)
├── Nonperishableproduct.cs     # Derived class with dimension tracking (Inheritance)
├── Forecaststrategies.cs       # IForecastStrategy + Standard + WhatIf (Strategy Pattern)
├── Inventoryservice.cs         # Core business logic layer
├── Inventoryrepository.cs      # Data access layer (Repository Pattern)
├── Supportingmodels.cs         # Vendor, SalesRecord, ForecastResult models
├── Appconfig.cs                # Centralized configuration constants
├── Program.cs                  # Console UI and application entry point
├── appsettings.json            # Database connection string
│
└── Inventory db.sql                      # Full SQL Server database script





✨ Features

FeatureDescription📊 EOQ CalculatorEconomic Order Quantity using √(2DS/H)🔔

Reorder Point AlertsROP = (Avg Daily Demand × Lead Time) + Safety Stock📈 

Demand Trend AnalysisClassifies products as Hot Seller, Stable, or Dead Stock🔮

What-If SimulationProjects EOQ & monthly sales at increased demand percentages🏪

Vendor Performance ScoringRanks vendors by on-time delivery rate🎨

Color-Coded Expiry ReportRed/Yellow/Green console output for perishable items🗄️

SQL Server IntegrationFull CRUD via stored procedures, views, and scalar functions


🏗️ Architecture

The project follows a 3-Layer Architecture:

┌─────────────────────────────────┐
│        Presentation Layer        │  Program.cs (Console UI / Menus)
├─────────────────────────────────┤
│       Business Logic Layer       │  InventoryService.cs + Forecast Strategies
├─────────────────────────────────┤
│         Data Access Layer        │  InventoryRepository.cs (Repository Pattern)
└─────────────────────────────────┘
                │
                ▼
        SQL Server (InventoryDB)

🗄️ Database Design (SQL Server — InventoryDB)

Schema — Table-Per-Type Inheritance

Vendors
  └── Products (base table)
        ├── PerishableDetails    (ProductType = 'Perishable')
        └── NonPerishableDetails (ProductType = 'NonPerishable')
              └── SalesHistory


Stored Procedures

Procedure                                  Purpose

usp_AddProduct                             Inserts product + type-specific extension row
usp_DeleteProduct                          Cascades deletion across all tables
usp_CalculateROP                           Returns ROP status for all products
usp_GetMonthlySalesHistory                 Returns N months of sales data per product
usp_WhatIfSimulation                       Projects demand at a given increase percentage
usp_VendorPerformance                      Returns vendor ranking by performance score


Scalar Functions

Function                                      Purpose

dbo.ufn_TestEOQ                               Calculates EOQ given demand, ordering cost, holding cost
dbo.ufn_RunForecast                           Returns both EOQ and ROP in one call

📸 Screenshots
<img width="1316" height="651" alt="Screenshot 2026-06-24 152549" src="https://github.com/user-attachments/assets/f5368325-f02b-4aba-8ddf-00eace7a884a" />

<img width="851" height="231" alt="Screenshot 2026-06-24 152712" src="https://github.com/user-attachments/assets/905ad98f-0cfc-4015-bfaa-ed5b60be4794" />

<img width="635" height="202" alt="Screenshot 2026-06-24 152747" src="https://github.com/user-attachments/assets/4ae73dc3-b23e-4520-9c82-5f9f93c6127f" />

<img width="435" height="151" alt="Screenshot 2026-06-24 152822" src="https://github.com/user-attachments/assets/09844416-2e1b-4b55-9f94-76c9a9ca8471" />

<img width="708" height="267" alt="Screenshot 2026-06-24 152903" src="https://github.com/user-attachments/assets/6addff35-5466-4ce0-9bfb-b60e2e9206b4" />

<img width="747" height="170" alt="Screenshot 2026-06-24 152928" src="https://github.com/user-attachments/assets/7916d597-4b89-491d-87a5-974f0bcd4950" />

<img width="467" height="206" alt="Screenshot 2026-06-24 153030" src="https://github.com/user-attachments/assets/50e64bfa-db81-4967-b7ae-d17954a19d34" />

<img width="454" height="291" alt="Screenshot 2026-06-24 153123" src="https://github.com/user-attachments/assets/016ae92f-f1c7-409c-adb2-03b7bfa2cbd4" />

<img width="522" height="198" alt="Screenshot 2026-06-24 153218" src="https://github.com/user-attachments/assets/fd32b82d-7860-4db1-8758-771029dd04e6" />

<img width="518" height="542" alt="Screenshot 2026-06-24 153542" src="https://github.com/user-attachments/assets/f7c3c267-9c8a-4906-a389-bbedd2312ce9" />

<img width="677" height="345" alt="Screenshot 2026-06-24 153627" src="https://github.com/user-attachments/assets/44e15cc2-e899-45a4-97f9-b7fccd8cf071" />




Prerequisites

.NET 10 SDK
SQL Server (Express or Developer Edition)
Visual Studio 2022 or VS Code



🛠️ Tech Stack

Language: C# (.NET 10)
Database: Microsoft SQL Server
ORM / Data Access: ADO.NET with stored procedures
IDE: Visual Studio 2022

📚 What I Learned

Applying all 4 OOP pillars (Encapsulation, Abstraction, Inheritance, Polymorphism) in a real project
Implementing the Repository Pattern and Strategy Pattern
Designing a normalized SQL Server database with Table-Per-Type inheritance
Writing and calling stored procedures and scalar functions from C#
3-Layer architecture separating UI, business logic, and data access
Debugging appsettings.json not copying to output directory (the classic!)



🧑‍💻 About

This is my Semester 2 final project for BSc Software Engineering, covering both Object-Oriented Programming (OOP) and Database Design coursework.

The system helps businesses manage their inventory by calculating optimal order quantities, detecting low-stock alerts, analyzing vendor performance, and simulating future demand scenarios — all from a color-coded console interface connected to a live SQL Server database.
