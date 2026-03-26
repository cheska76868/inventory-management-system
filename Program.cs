using InventorySystem.Models;
using InventorySystem.Services;
using InventorySystem.UI;

class Program
{
	static InventoryManager inventory = new InventoryManager();
	static UserManager userManager = new UserManager();
	static User? currentUser = null;

	static void Main(string[] args)
	{
		Console.Title = "CLI Inventory Management System";
		SeedSampleData();
		ShowLoginScreen();
	}

	// ── LOGIN ─────────────────────────────────────────────────────────────────

	static void ShowLoginScreen()
	{
		while (true)
		{
			Console.Clear();
			ConsoleUI.PrintHeader("CLI INVENTORY MANAGEMENT SYSTEM");
			Console.WriteLine();
			Console.WriteLine("  [1] Login");
			Console.WriteLine("  [2] Exit");
			ConsoleUI.PrintDivider();

			string choice = ConsoleUI.PromptString("Enter choice");
			switch (choice)
			{
				case "1": AttemptLogin(); break;
				case "2":
					Console.WriteLine("\n  Goodbye!\n");
					return;
				default:
					ConsoleUI.PrintError("Invalid choice.");
					ConsoleUI.PressAnyKey();
					break;
			}
		}
	}

	static void AttemptLogin()
	{
		Console.Clear();
		ConsoleUI.PrintHeader("LOGIN");
		try
		{
			string username = ConsoleUI.PromptString("Username");
			Console.Write("  Password: ");
			string password = ReadPassword();

			currentUser = userManager.Login(username, password);
			if (currentUser == null)
			{
				ConsoleUI.PrintError("Invalid username or password.");
				ConsoleUI.PressAnyKey();
			}
			else
			{
				ConsoleUI.PrintSuccess($"Welcome, {currentUser.FullName}! ({currentUser.Role})");
				ConsoleUI.PressAnyKey();
				ShowMainMenu();
			}
		}
		catch (Exception ex)
		{
			ConsoleUI.PrintError(ex.Message);
			ConsoleUI.PressAnyKey();
		}
	}

	static string ReadPassword()
	{
		string pass = "";
		ConsoleKeyInfo key;
		do
		{
			key = Console.ReadKey(true);
			if (key.Key != ConsoleKey.Backspace && key.Key != ConsoleKey.Enter)
			{
				pass += key.KeyChar;
				Console.Write("*");
			}
			else if (key.Key == ConsoleKey.Backspace && pass.Length > 0)
			{
				pass = pass[..^1];
				Console.Write("\b \b");
			}
		} while (key.Key != ConsoleKey.Enter);
		Console.WriteLine();
		return pass;
	}

	// ── MAIN MENU ─────────────────────────────────────────────────────────────

	static void ShowMainMenu()
	{
		while (true)
		{
			Console.Clear();
			ConsoleUI.PrintHeader($"MAIN MENU  — Current login: {currentUser!.Username} [{currentUser.Role}]");
			Console.WriteLine();
			Console.WriteLine("  PRODUCT MANAGEMENT");
			Console.WriteLine("  [1]  Add Product         [2]  View All Products");
			Console.WriteLine("  [3]  Search Product      [4]  Update Product");
			Console.WriteLine("  [5]  Delete Product");
			Console.WriteLine();
			Console.WriteLine("  STOCK MANAGEMENT");
			Console.WriteLine("  [6]  Restock Product     [7]  Deduct Stock");
			Console.WriteLine();
			Console.WriteLine("  CATEGORIES & SUPPLIERS");
			Console.WriteLine("  [8]  Add Category        [9]  Add Supplier");
			Console.WriteLine("  [10] View Categories     [11] View Suppliers");
			Console.WriteLine();
			Console.WriteLine("  REPORTS");
			Console.WriteLine("  [12] Transaction History [13] Low Stock Items");
			Console.WriteLine("  [14] Total Inventory Value");
			Console.WriteLine();
			if (currentUser.Role == UserRole.Admin)
				Console.WriteLine("  [15] Manage Users (Admin)\n");
			Console.WriteLine("  [0]  Logout");
			ConsoleUI.PrintDivider();

			string choice = ConsoleUI.PromptString("Enter choice");
			Console.Clear();

			try
			{
				switch (choice)
				{
					case "1": AddProduct(); break;
					case "2": ViewAllProducts(); break;
					case "3": SearchProduct(); break;
					case "4": UpdateProduct(); break;
					case "5": DeleteProduct(); break;
					case "6": RestockProduct(); break;
					case "7": DeductStock(); break;
					case "8": AddCategory(); break;
					case "9": AddSupplier(); break;
					case "10": ViewCategories(); break;
					case "11": ViewSuppliers(); break;
					case "12": ViewTransactionHistory(); break;
					case "13": ViewLowStockItems(); break;
					case "14": ViewTotalInventoryValue(); break;
					case "15":
						if (currentUser.Role == UserRole.Admin) ManageUsers();
						else ConsoleUI.PrintError("Access denied.");
						break;
					case "0":
						currentUser = null;
						return;
					default:
						ConsoleUI.PrintError("Invalid choice. Please try again.");
						break;
				}
			}
			catch (Exception ex)
			{
				ConsoleUI.PrintError(ex.Message);
			}

			ConsoleUI.PressAnyKey();
		}
	}

	// ── CATEGORY OPERATIONS ───────────────────────────────────────────────────

	static void AddCategory()
	{
		ConsoleUI.PrintHeader("ADD CATEGORY");
		string name = ConsoleUI.PromptString("Category Name");
		string desc = ConsoleUI.PromptString("Description (optional)", required: false);

		var category = inventory.AddCategory(name, desc, currentUser!);
		ConsoleUI.PrintSuccess($"Category added: {category}");
	}

	static void ViewCategories()
	{
		ConsoleUI.PrintHeader("ALL CATEGORIES");
		var categories = inventory.Categories;
		if (categories.Count == 0)
		{
			ConsoleUI.PrintWarning("No categories found.");
			return;
		}
		foreach (var c in categories)
			ConsoleUI.PrintInfo(c.ToString());
	}

	// ── SUPPLIER OPERATIONS ───────────────────────────────────────────────────

	static void AddSupplier()
	{
		ConsoleUI.PrintHeader("ADD SUPPLIER");
		string name = ConsoleUI.PromptString("Supplier Name");
		string contact = ConsoleUI.PromptString("Contact Person (optional)", required: false);
		string email = ConsoleUI.PromptString("Email (optional)", required: false);
		string phone = ConsoleUI.PromptString("Phone (optional)", required: false);

		var supplier = inventory.AddSupplier(name, contact, email, phone, currentUser!);
		ConsoleUI.PrintSuccess($"Supplier added: {supplier}");
	}

	static void ViewSuppliers()
	{
		ConsoleUI.PrintHeader("ALL SUPPLIERS");
		var suppliers = inventory.Suppliers;
		if (suppliers.Count == 0)
		{
			ConsoleUI.PrintWarning("No suppliers found.");
			return;
		}
		foreach (var s in suppliers)
			ConsoleUI.PrintInfo(s.ToString());
	}

	// ── PRODUCT OPERATIONS ────────────────────────────────────────────────────

	static void AddProduct()
	{
		ConsoleUI.PrintHeader("ADD PRODUCT");

		if (inventory.Categories.Count == 0 || inventory.Suppliers.Count == 0)
		{
			ConsoleUI.PrintWarning("You must add at least one Category and one Supplier first.");
			return;
		}

		ViewCategories();
		ViewSuppliers();
		ConsoleUI.PrintDivider();

		string name = ConsoleUI.PromptString("Product Name");
		string description = ConsoleUI.PromptString("Description (optional)", required: false);
		double price = ConsoleUI.PromptDouble("Price (PHP)", min: 0);
		int stock = ConsoleUI.PromptInt("Initial Stock", min: 0);
		int categoryId = ConsoleUI.PromptInt("Category ID", min: 1);
		int supplierId = ConsoleUI.PromptInt("Supplier ID", min: 1);
		int threshold = ConsoleUI.PromptInt("Low Stock Threshold", min: 0);

		var product = inventory.AddProduct(name, description, price, stock,
											categoryId, supplierId, threshold, currentUser!);
		ConsoleUI.PrintSuccess($"Product added successfully!");
		ConsoleUI.PrintInfo(product.ToString());
	}

	static void ViewAllProducts()
	{
		ConsoleUI.PrintHeader("ALL PRODUCTS");
		var products = inventory.GetAllProducts();
		if (products.Count == 0)
		{
			ConsoleUI.PrintWarning("No products found.");
			return;
		}

		Console.ForegroundColor = ConsoleColor.DarkCyan;
		Console.WriteLine($"  {"ID",-5} {"Name",-22} {"Price",10} {"Stock",7} {" CatID",5} {" SupID",5} {"Low?",5}");
		ConsoleUI.PrintDivider();
		Console.ResetColor();

		foreach (var p in products)
		{
			if (p.IsLowStock) Console.ForegroundColor = ConsoleColor.Red;
			Console.WriteLine($"  {p.ProductId,-5} {p.Name,-22} {p.Price,10:C} {p.StockQuantity,7} {p.CategoryId,5} {p.SupplierId,5} {(p.IsLowStock ? "YES" : "no"),5}");
			Console.ResetColor();
		}

		Console.WriteLine();
		ConsoleUI.PrintInfo($"Total products: {products.Count}");
	}

	static void SearchProduct()
	{
		ConsoleUI.PrintHeader("SEARCH PRODUCT");
		string keyword = ConsoleUI.PromptString("Search keyword");
		var results = inventory.SearchProducts(keyword);

		if (results.Count == 0)
		{
			ConsoleUI.PrintWarning("No products matched your search.");
			return;
		}

		ConsoleUI.PrintSuccess($"{results.Count} product(s) found:");
		foreach (var p in results)
			ConsoleUI.PrintInfo(p.ToString());
	}

	static void UpdateProduct()
	{
		ConsoleUI.PrintHeader("UPDATE PRODUCT");
		ViewAllProducts();
		ConsoleUI.PrintDivider();

		int id = ConsoleUI.PromptInt("Enter Product ID to update", min: 1);
		var product = inventory.GetProductById(id);
		if (product == null)
		{
			ConsoleUI.PrintError($"Product ID {id} not found.");
			return;
		}

		ConsoleUI.PrintInfo($"Updating: {product}");
		ConsoleUI.PrintInfo("(Press Enter to keep current value)");
		Console.WriteLine();

		ViewCategories();
		ViewSuppliers();
		ConsoleUI.PrintDivider();

		string name = ConsoleUI.PromptString($"Name [{product.Name}]", required: false);
		string desc = ConsoleUI.PromptString($"Description [{product.Description}]", required: false);
		string priceInput = "";
		Console.Write($"  Price [{product.Price:C}]: ");
		priceInput = Console.ReadLine()?.Trim() ?? "";
		string stockThreshInput = "";
		Console.Write($"  Low Stock Threshold [{product.LowStockThreshold}]: ");
		stockThreshInput = Console.ReadLine()?.Trim() ?? "";
		string catInput = "";
		Console.Write($"  Category ID [{product.CategoryId}]: ");
		catInput = Console.ReadLine()?.Trim() ?? "";
		string supInput = "";
		Console.Write($"  Supplier ID [{product.SupplierId}]: ");
		supInput = Console.ReadLine()?.Trim() ?? "";

		inventory.UpdateProduct(
			id,
			string.IsNullOrWhiteSpace(name) ? product.Name : name,
			string.IsNullOrWhiteSpace(desc) ? product.Description : desc,
			string.IsNullOrWhiteSpace(priceInput) ? product.Price : double.Parse(priceInput),
			string.IsNullOrWhiteSpace(catInput) ? product.CategoryId : int.Parse(catInput),
			string.IsNullOrWhiteSpace(supInput) ? product.SupplierId : int.Parse(supInput),
			string.IsNullOrWhiteSpace(stockThreshInput) ? product.LowStockThreshold : int.Parse(stockThreshInput),
			currentUser!
		);

		ConsoleUI.PrintSuccess("Product updated successfully.");
	}

	static void DeleteProduct()
	{
		ConsoleUI.PrintHeader("DELETE PRODUCT");
		ViewAllProducts();
		ConsoleUI.PrintDivider();

		int id = ConsoleUI.PromptInt("Enter Product ID to delete", min: 1);
		var product = inventory.GetProductById(id);
		if (product == null)
		{
			ConsoleUI.PrintError($"Product ID {id} not found.");
			return;
		}

		ConsoleUI.PrintWarning($"You are about to delete: {product.Name}");
		if (!ConsoleUI.Confirm("Are you sure?"))
		{
			ConsoleUI.PrintInfo("Delete cancelled.");
			return;
		}

		inventory.DeleteProduct(id, currentUser!);
		ConsoleUI.PrintSuccess($"Product '{product.Name}' deleted.");
	}

	// ── STOCK OPERATIONS ──────────────────────────────────────────────────────

	static void RestockProduct()
	{
		ConsoleUI.PrintHeader("RESTOCK PRODUCT");
		ViewAllProducts();
		ConsoleUI.PrintDivider();

		int id = ConsoleUI.PromptInt("Enter Product ID to restock", min: 1);
		int qty = ConsoleUI.PromptInt("Quantity to add", min: 1);

		inventory.RestockProduct(id, qty, currentUser!);
		var product = inventory.GetProductById(id);
		ConsoleUI.PrintSuccess($"Restocked! New stock for '{product!.Name}': {product.StockQuantity}");
	}

	static void DeductStock()
	{
		ConsoleUI.PrintHeader("DEDUCT STOCK");
		ViewAllProducts();
		ConsoleUI.PrintDivider();

		int id = ConsoleUI.PromptInt("Enter Product ID", min: 1);
		int qty = ConsoleUI.PromptInt("Quantity to deduct", min: 1);

		inventory.DeductStock(id, qty, currentUser!);
		var product = inventory.GetProductById(id);
		ConsoleUI.PrintSuccess($"Stock deducted. Remaining for '{product!.Name}': {product.StockQuantity}");

		if (product.IsLowStock)
			ConsoleUI.PrintWarning($"Low stock alert! '{product.Name}' is at or below threshold ({product.LowStockThreshold}).");
	}

	// ── REPORTS ───────────────────────────────────────────────────────────────

	static void ViewTransactionHistory()
	{
		ConsoleUI.PrintHeader("TRANSACTION HISTORY");
		var transactions = inventory.Transactions;
		if (transactions.Count == 0)
		{
			ConsoleUI.PrintWarning("No transactions recorded yet.");
			return;
		}

		foreach (var t in transactions)
			ConsoleUI.PrintInfo(t.ToString());

		Console.WriteLine();
		ConsoleUI.PrintInfo($"Total transactions: {transactions.Count}");
	}

	static void ViewLowStockItems()
	{
		ConsoleUI.PrintHeader("LOW STOCK ITEMS");
		var lowStock = inventory.GetLowStockProducts();
		if (lowStock.Count == 0)
		{
			ConsoleUI.PrintSuccess("All products have sufficient stock.");
			return;
		}

		ConsoleUI.PrintWarning($"{lowStock.Count} product(s) are low on stock:");
		ConsoleUI.PrintDivider();
		foreach (var p in lowStock)
		{
			Console.ForegroundColor = ConsoleColor.Red;
			Console.WriteLine($"  ⚠  [ID:{p.ProductId}] {p.Name} — Stock: {p.StockQuantity} (Threshold: {p.LowStockThreshold})");
			Console.ResetColor();
		}
	}

	static void ViewTotalInventoryValue()
	{
		ConsoleUI.PrintHeader("TOTAL INVENTORY VALUE");
		double total = inventory.GetTotalInventoryValue();

		var products = inventory.GetAllProducts();
		ConsoleUI.PrintDivider();
		foreach (var p in products)
			ConsoleUI.PrintInfo($"{p.Name,-25} {p.StockQuantity,5} x {p.Price,10:C}  =  {p.TotalValue,12:C}");

		ConsoleUI.PrintDivider();
		Console.ForegroundColor = ConsoleColor.Green;
		Console.WriteLine($"\n  TOTAL INVENTORY VALUE:  {total:C}\n");
		Console.ResetColor();
	}

	// ── USER MANAGEMENT (Admin only) ──────────────────────────────────────────

	static void ManageUsers()
	{
		ConsoleUI.PrintHeader("MANAGE USERS (Admin)");
		Console.WriteLine("  [1] View All Users");
		Console.WriteLine("  [2] Add New User");
		ConsoleUI.PrintDivider();

		string choice = ConsoleUI.PromptString("Choice");
		switch (choice)
		{
			case "1":
				Console.WriteLine();
				foreach (var u in userManager.GetAllUsers())
					ConsoleUI.PrintInfo(u.ToString());
				break;
			case "2":
				string username = ConsoleUI.PromptString("New Username");
				Console.Write("  Password: ");
				string pass = ReadPassword();
				string fullName = ConsoleUI.PromptString("Full Name");
				Console.WriteLine("  Role: [1] Admin  [2] Staff");
				string roleChoice = ConsoleUI.PromptString("Role");
				UserRole role = roleChoice == "1" ? UserRole.Admin : UserRole.Staff;
				var newUser = userManager.RegisterUser(username, pass, fullName, role);
				ConsoleUI.PrintSuccess($"User registered: {newUser}");
				break;
			default:
				ConsoleUI.PrintError("Invalid choice.");
				break;
		}
	}

	// ── SEED DATA ─────────────────────────────────────────────────────────────

	static void SeedSampleData()
	{
		var admin = new User(0, "_seed", "seed", "System", UserRole.Admin);

		// Categories
		inventory.AddCategory("Electronics", "Electronic devices and accessories", admin);
		inventory.AddCategory("Office Supplies", "Stationery and office items", admin);
		inventory.AddCategory("Beverages", "Drinks and refreshments", admin);

		// Suppliers
		inventory.AddSupplier("TechHub PH", "Juan dela Cruz", "techub@email.com", "09171234567", admin);
		inventory.AddSupplier("OfficeWorld", "Maria Santos", "office@email.com", "09281234567", admin);
		inventory.AddSupplier("RefreshCo", "Pedro Reyes", "refresh@email.com", "09391234567", admin);

		// Products
		inventory.AddProduct("USB Flash Drive 32GB", "Samsung branded", 299.00, 50, 1, 1, 10, admin);
		inventory.AddProduct("Wireless Mouse", "Logitech M185", 799.00, 30, 1, 1, 5, admin);
		inventory.AddProduct("Bond Paper A4", "500 sheets/ream", 259.00, 100, 2, 2, 15, admin);
		inventory.AddProduct("Ballpen Blue (12pcs)", "Pilot brand", 85.00, 3, 2, 2, 5, admin); // low stock
		inventory.AddProduct("Mineral Water 500ml", "Wilkins", 15.00, 200, 3, 3, 20, admin);
	}
}