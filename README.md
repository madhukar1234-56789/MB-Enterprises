# MB Enterprises — Smart Warehouse & Fleet Control Tower

An enterprise-grade web application built with **ASP.NET MVC (.NET Framework)** and **Microsoft SQL Server** to centralize warehouse inventory management, fleet logistics, and real-time shipment dispatch operations into a single unified Control Tower.

---

## Table of Contents
- [Project Aim](#project-aim)
- [Key Features & Modules](#key-features--modules)
- [Technology Stack](#technology-stack)
- [Database Schema](#database-schema)
- [Getting Started](#getting-started)
- [Default Credentials](#default-credentials)
- [Project Structure](#project-structure)

---

## Project Aim
The aim of **MB Enterprises** is to streamline warehouse and fleet logistics by replacing fragmented manual tracking with an integrated web platform. It provides real-time visibility into stock levels, storage zones, and vehicle availability while automating low-stock alerts, inventory deduction on dispatch, and CSV reporting.

---

## Key Features & Modules

1. **Authentication & Role Management (`AccountController`)**
   - Secure session-based login and staff registration.
   - Supports role-based access for **Admin**, **WarehouseStaff**, and **FleetManager**.
2. **Control Tower Dashboard (`DashboardController`)**
   - Live operational KPIs: Total SKUs, Total Warehouse Units, Available Fleet count, and Active Transits.
   - Automated **Low Stock Alerts** panel highlighting items at or below reorder thresholds.
   - Recent fleet dispatch activity feed.
3. **Warehouse Inventory Manager (`InventoryController`)**
   - Add new products with SKU, category, warehouse storage zone, initial quantity, and reorder alert levels.
   - Instant client-side search and stock status filtering (`All`, `Low Stock`, `In Stock`).
   - One-click **Quick Restock** (`+Add`) and product deletion.
4. **Fleet Manager (`FleetController`)**
   - Register vehicles with registration format validation (e.g., `GJ-03-AD-2312`), driver assignments, vehicle types, and payload capacity (in tons).
   - Toggle vehicle availability (`Available` / `Maintenance`) with automatic status locking while on active delivery.
5. **Dispatch Center (`DispatchController`)**
   - Create dispatch orders linking available warehouse stock with an available vehicle and destination hub.
   - Client-side and server-side stock validation to prevent over-dispatching.
   - Automatically deducts inventory quantity upon dispatch and releases the vehicle back to `Available` once marked `Delivered`.
6. **Reports & Export (`ReportsController`)**
   - Displays completed dispatches, total units shipped, and fleet utilization rate.
   - One-click export of current warehouse inventory status to a downloadable `.csv` report.

---

## Technology Stack

| Layer | Technology |
| :--- | :--- |
| **Front End** | HTML5, CSS3, Bootstrap 5, Bootstrap Icons, JavaScript, Razor Views (`.cshtml`) |
| **Back End** | C# (.NET Framework) |
| **Web Framework** | ASP.NET MVC 5 |
| **ORM / Data Access** | Entity Framework 6 (Code First) |
| **Database** | Microsoft SQL Server / LocalDB |
| **IDE & Tools** | Visual Studio 2022, SQL Server Management Studio (SSMS) |

---

## Database Schema

The application uses **Entity Framework 6 (`AppDBContext`)** with four primary tables:
- **`Users`**: `Id`, `FullName`, `Email`, `Password`, `Role`
- **`Products`**: `Id`, `SKU`, `Name`, `Category`, `Quantity`, `ReorderLevel`, `WarehouseZone`
- **`Vehicles`**: `Id`, `VehicleNumber`, `DriverName`, `VehicleType`, `CapacityTons`, `Status`
- **`DispatchOrders`**: `Id`, `ProductId` (FK), `VehicleId` (FK), `QuantityDispatched`, `Destination`, `DispatchDate`, `Status`

---

## Getting Started

### Prerequisites
- Visual Studio 2022 (with **ASP.NET and web development** workload installed)
- .NET Framework 4.7.2 or 4.8
- Microsoft SQL Server / SQL Server Express LocalDB

### Installation & Setup
1. **Clone the Repository**
   ```bash
   git clone https://github.com/<your-username>/MB-Enterprises.git
   cd MB-Enterprises
   ```
2. **Open in Visual Studio**
   - Open `MB Enterprises.sln` in Visual Studio.
3. **Configure Database Connection**
   - Open the root `Web.config` file and verify the `MBEnterprisesDB` connection string matches your local SQL Server instance:
   ```xml
   <connectionStrings>
     <add name="MBEnterprisesDB"
          connectionString="Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=MBEnterprisesDB;Integrated Security=True;MultipleActiveResultSets=True"
          providerName="System.Data.SqlClient" />
   </connectionStrings>
   ```
4. **Restore NuGet Packages & Build**
   - Right-click the Solution in Solution Explorer and select **Restore NuGet Packages**.
   - Press `Ctrl + Shift + B` to build the solution.
5. **Run the Application**
   - Press `F5` to launch the application. Entity Framework will automatically initialize the database and seed the default admin user on first run.

---

## Default Credentials

| Role | Email | Password |
| :--- | :--- | :--- |
| **Admin** | `admin@mbenterprises.com` | `admin123` |

*(Additional staff and fleet manager accounts can be created directly from the **Create Staff Account** link on the login screen.)*

---

## Project Structure

```text
MB_Enterprises/
├── Content/
│   └── site-custom.css          # Custom sidebar, KPI cards, and table styling
├── Controllers/
│   ├── AccountController.cs     # Authentication & staff registration
│   ├── DashboardController.cs   # Control Tower KPIs & low-stock alerts
│   ├── InventoryController.cs   # Product CRUD & quick restock
│   ├── FleetController.cs       # Vehicle registration & status management
│   ├── DispatchController.cs    # Shipment creation, stock deduction & delivery completion
│   └── ReportsController.cs     # Analytics summary & CSV export
├── Data/
│   └── AppDBContext.cs          # Entity Framework DbContext configuration
├── Models/
│   ├── User.cs
│   ├── Product.cs
│   ├── Vehicle.cs
│   └── DispatchOrder.cs
└── Views/
    ├── Account/                 # Login & Register views
    ├── Dashboard/               # Control Tower view
    ├── Inventory/               # Inventory list & Create views
    ├── Fleet/                   # Fleet list & Create views
    ├── Dispatch/                # Dispatch orders & Create views
    ├── Reports/                 # Analytics & CSV download view
    └── Shared/                  # _Layout.cshtml master template
```