# CLI Inventory Management System
A C# Console Application that implements a full-featured CLI-Based Inventory Management System using Object-Oriented Programming principles.


## How to Run
```bash
cd InventorySystem
dotnet run
```

## Requirements
- [.NET 8 SDK](https://dotnet.microsoft.com/download)

## Default Login
| Username | Password | Role |
|---|---|---|
| `admin` | `admin123` | Admin |


## Features
- **Login System** — secure password masking, role-based access (Admin / Staff)
- **Category Management** — add and view product categories
- **Supplier Management** — add and view suppliers with contact details
- **Product Management** — add, view, search, update, delete products
- **Stock Management** — restock products, deduct stock with validation
- **Transaction History** — full audit log of all operations
- **Low Stock Alerts** — visual warnings for items below threshold
- **Inventory Value Report** — total inventory valuation breakdown
- **User Management** (Admin only) — view and register users

## Project Structure
```
InventorySystem/
├── Models/
│   ├── Product.cs
│   ├── Category.cs
│   ├── Supplier.cs
│   ├── User.cs
│   └── TransactionRecord.cs
├── Services/
│   ├── InventoryManager.cs
│   └── UserManager.cs
├── UI/
│   └── ConsoleUI.cs
├── Program.cs
└── InventorySystem.csproj
```

## OOP Concepts Used
| Concept | Where Applied |
|---|---|
| Classes & Objects | All 5 models, Services, UI |
| Constructors | Every model class |
| Properties | Private backing fields with getters/setters |
| Encapsulation | Private fields, public properties |
| Access Modifiers | `private`, `public`, `static` throughout |
| Methods | Services, UI helpers |
| Exception Handling | All user inputs, all service operations |
