# Inventory Management System

[![Build](https://github.com/mahmoudEwiis/Inventory-Management-System/actions/workflows/build.yml/badge.svg)](https://github.com/mahmoudEwiis/Inventory-Management-System/actions/workflows/build.yml)

A web app for tracking products and stock levels, built with **ASP.NET Core Razor Pages** on **.NET 10** using **Clean Architecture**.

It started as a rework of [BookListRazor](https://github.com/mkassm/BookListRazor) (a small Razor Pages CRUD project): the same features, rebuilt around products and stock, split into layers, and given a full UI design.

## Features

- **Dashboard** (the home page): totals, stock status split, the most urgent products to reorder, products per category and quick links to add a product, category or supplier.
- **Categories**: add, edit and delete categories; products pick theirs from a dropdown. A category that still has products can't be deleted.
- **Suppliers**: add, edit and delete suppliers with optional contact person, email and phone; products pick theirs from a dropdown. A supplier that still has products can't be deleted.
- **Reports**: total stock value, stock value per category, and a reorder list (Low Stock and Out of Stock products, a suggested order quantity and the supplier's contact details).
- **Filters**: Categories and Suppliers have a search box and tabs (with products, without products, and suppliers with no contact details). Reports can be narrowed to one category and supplier, and the reorder list to Low Stock or Out of Stock. The filter is part of the page address, so it can be bookmarked.
- **Stock movements**: a product's quantity changes only through a movement with a reason (received, customer return, sale, damaged, lost, expired, or a stock count), an optional reference and note, and the name of who did it.
  - **Stock History** lists every movement with the balance after it, filtered by text, reason, product and dates, and exports to CSV.
  - Movements are never edited or deleted. **Reverse** undoes a mistake by adding the opposite movement, once.
  - Stock can't go below zero, and two people changing the same product at once can't overwrite each other.
- **Product list** with stock summary cards (total, low stock, out of stock, categories).
- **Stock status** worked out from each product's quantity and minimum stock: *In Stock*, *Low Stock* or *Out of Stock*, with a coloured stock bar.
- **DataTables** table loaded over AJAX: search (name, SKU, category, supplier), status tabs, sorting and paging.
- **Add, edit and delete** products:
  - separate **Create** and **Edit** pages, and an **Upsert** page that does both (the list uses Upsert);
  - client and server validation;
  - optional **SKU**, unique across products and stored in upper case, with a button that generates a free one from the category and name (`MEA-BRE-001`);
  - delete through a confirmation popup, with a toast message for the result.
- **Export** the product list to a CSV file that opens in Excel. It holds the same rows, in the same order, as the table on screen (status tab, search and sort), with column titles in the current language.
- **Sign in** with ASP.NET Core Identity: every page and the API need a signed-in user. The sign-in page has a show/hide password button and a "Keep me signed in" option, the account locks for 15 minutes after 5 wrong passwords, and **Sign out** is at the bottom of the sidebar. The top bar shows the signed-in user's name and email.
- **Friendly errors**: a failure shows a short message and a reference number, never technical details; those go to the log with the same number. If the database is down, signing in stays on the form and says so, and the API answers `500 { "success": false, "message": "..." }`.
- **JSON API** for the table: `GET api/product`, `DELETE api/product/{id}`, and `GET api/product/export` for the CSV file.
- **English and Arabic**: a language button in the top bar switches every page, message and validation error. Arabic uses a right-to-left layout. The choice is kept in a cookie, and prices and numbers stay in the same format in both languages.
- **Settings**: choose the default language, used by anyone who hasn't picked one with the language button. Stored in the database.

### Adding or changing a translation

Each English text in the code is its own key: `L["Save Changes"]` in a page, or `[Display(Name = "...")]` and `ErrorMessage = "..."` on a form model. The Arabic text for each key is in `src/InventoryManagement.Web/Resources/SharedResource.ar.resx`. A key with no Arabic entry shows in English. Texts used by JavaScript are listed in `Localization/ClientTexts.cs`.

## Tech stack

| Area | Used |
|---|---|
| Framework | .NET 10, ASP.NET Core Razor Pages, Web API controller |
| Data | Entity Framework Core 10, SQL Server (Express or LocalDB) |
| Front end | Bootstrap 5 (base styles, RTL build for Arabic), custom CSS, jQuery, DataTables 2, Toastr, native `<dialog>` |
| Sign-in | ASP.NET Core Identity with EF Core stores, cookie authentication |
| Localization | ASP.NET Core request localization, `IStringLocalizer` with a `.resx` file |
| CI | GitHub Actions: build and a check that migrations match the model |

## Architecture

```
src/
├── InventoryManagement.Domain          Entities and enums. No dependencies.
├── InventoryManagement.Application     Interfaces (product, category, supplier, stock and report services). Depends on Domain.
├── InventoryManagement.Infrastructure  EF Core: DbContext, configurations, migrations,
│                                       Product/Category/Supplier/Stock/ReportService, and Identity
│                                       (ApplicationUser, AuthService). Depends on Application.
└── InventoryManagement.Web             Razor Pages, API controller, form models, CSS/JS.
                                        Depends on Application and Infrastructure.
```

- **Domain** holds `Product` and its calculated `Status`. It knows nothing about EF Core or the UI.
- **Application** defines what the UI can do with products (`IProductService`).
- **Infrastructure** implements it with EF Core. The database rules (lengths, precision, the unique SKU index) live in `ProductConfiguration`, not as attributes on the entity.
- **Web** only talks to `IProductService`. Form validation lives on `ProductFormModel`, and the API returns `ProductListItem`, never the entity itself.

## Getting started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- SQL Server: [Express](https://www.microsoft.com/sql-server/sql-server-downloads) or LocalDB

### Run it

```bash
git clone https://github.com/mahmoudEwiis/Inventory-Management-System.git
cd Inventory-Management-System

# Installs dotnet-ef at the version pinned in dotnet-tools.json
dotnet tool restore

# Creates the InventoryManagement database and its tables
dotnet ef database update --project src/InventoryManagement.Infrastructure --startup-project src/InventoryManagement.Web

dotnet run --project src/InventoryManagement.Web
```

Then open the URL shown in the terminal (by default `http://localhost:5242`) and sign in.

### The first account

On startup the app creates one account when the database has none, from the `SeedAdmin` settings. In Development they are in `src/InventoryManagement.Web/appsettings.Development.json` (email `admin@inventory.local`, and the password next to it). That password is for local development only; change it there if you like before the first run.

For any other environment, don't put a password in a file: set it as environment variables instead.

```bash
SeedAdmin__Email=you@example.com
SeedAdmin__Password=<a strong password>
SeedAdmin__DisplayName="Your Name"
```

Passwords need at least 8 characters, with an upper and lower case letter, a digit and a symbol.

### Connection string

The default in `src/InventoryManagement.Web/appsettings.json` points to a local **SQL Server Express** instance:

```
Server=.\SQLEXPRESS;Database=InventoryManagement;Trusted_Connection=True;MultipleActiveResultSets=True;TrustServerCertificate=True
```

For **LocalDB** use `Server=(localdb)\MSSQLLocalDB;...` instead. To keep your own value out of git, set it with user secrets:

```bash
dotnet user-secrets init --project src/InventoryManagement.Web
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<your connection string>" --project src/InventoryManagement.Web
```

The database starts empty: add products from the **+ Add Product** button.

### Time zone

Movements are stored in UTC and shown in the `TimeZone` from `appsettings.json` (`Africa/Cairo`). Change it to your own, e.g. `Europe/London`.

## API

All API calls need the sign-in cookie; without it they answer `401` (they don't redirect to the sign-in page).

| Method | URL | Response |
|---|---|---|
| `GET` | `/api/product` | `{ "data": [ ...products ] }`: raw values plus display text (`priceText`, `statusLabel`, …) |
| `DELETE` | `/api/product/{id}` | `200 { "success": true, "message": "..." }`, or `404` with `success: false` |
| `GET` | `/api/product/export` | A CSV file (UTF-8). Optional: `status` (`InStock`, `LowStock`, `OutOfStock`), `search`, `sort` (`name`, `category`, `quantity`, `price`, `supplier`, `status`) and `dir` (`asc`, `desc`) |
| `GET` | `/api/product/sku?categoryId=4&name=Chicken%20Breast` | `{ "sku": "MEA-BRE-001" }`: a free SKU for the product form |
| `GET` | `/api/stock/export` | The stock history as a CSV file. Optional: `search`, `reason`, `product` (id), `from` and `to` (`yyyy-MM-dd`, both included) |

## Database migrations

| Migration | What it does |
|---|---|
| `AddProductToDb` | Creates the `Products` table |
| `AddSkuToProduct` | Adds the optional `Sku` column with a unique index |
| `AddCategories` | Moves each product's category text into a `Categories` table and links products to it by `CategoryId` (keeps existing data) |
| `AddSuppliers` | Same for suppliers: a `Suppliers` table with contact details, linked by `SupplierId` |
| `AddAppSettings` | Creates the one-row `AppSettings` table (default language, starting as English) |
| `AddStockMovements` | Creates the `StockMovements` table and records each existing product's quantity as its opening stock |

After changing an entity or its configuration, add a migration:

```bash
dotnet ef migrations add <Name> --project src/InventoryManagement.Infrastructure --startup-project src/InventoryManagement.Web --output-dir Persistence/Migrations
```

CI fails if the model changed and no migration was added.

## Roadmap

- [x] Categories page
- [x] Suppliers page
- [x] Reports page
- [x] Dashboard and Settings pages
- [x] Export the product list
- [x] Sign in and sign out (ASP.NET Core Identity)
- [x] Stock movements and history
