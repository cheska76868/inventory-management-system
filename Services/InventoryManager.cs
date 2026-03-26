using InventorySystem.Models;

namespace InventorySystem.Services
{
    public class InventoryManager
    {
        private List<Product> _products;
        private List<Category> _categories;
        private List<Supplier> _suppliers;
        private List<TransactionRecord> _transactions;

        private int _nextProductId = 1;
        private int _nextCategoryId = 1;
        private int _nextSupplierId = 1;
        private int _nextTransactionId = 1;

        public IReadOnlyList<Product> Products => _products.AsReadOnly();
        public IReadOnlyList<Category> Categories => _categories.AsReadOnly();
        public IReadOnlyList<Supplier> Suppliers => _suppliers.AsReadOnly();
        public IReadOnlyList<TransactionRecord> Transactions => _transactions.AsReadOnly();

        public InventoryManager()
        {
            _products = new List<Product>();
            _categories = new List<Category>();
            _suppliers = new List<Supplier>();
            _transactions = new List<TransactionRecord>();
        }

        // ── CATEGORY METHODS ─────────────────────────────────────────────────

        public Category AddCategory(string name, string description, User actor)
        {
            if (_categories.Exists(c => c.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Category '{name}' already exists.");

            var category = new Category(_nextCategoryId++, name, description);
            _categories.Add(category);
            return category;
        }

        public Category? GetCategoryById(int id) =>
            _categories.Find(c => c.CategoryId == id);

        // ── SUPPLIER METHODS ─────────────────────────────────────────────────

        public Supplier AddSupplier(string name, string contact, string email, string phone, User actor)
        {
            if (_suppliers.Exists(s => s.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Supplier '{name}' already exists.");

            var supplier = new Supplier(_nextSupplierId++, name, contact, email, phone);
            _suppliers.Add(supplier);
            return supplier;
        }

        public Supplier? GetSupplierById(int id) =>
            _suppliers.Find(s => s.SupplierId == id);

        // ── PRODUCT METHODS ──────────────────────────────────────────────────

        public Product AddProduct(string name, string description, double price,
                                   int stock, int categoryId, int supplierId,
                                   int lowStockThreshold, User actor)
        {
            if (GetCategoryById(categoryId) == null)
                throw new InvalidOperationException($"Category ID {categoryId} does not exist.");
            if (GetSupplierById(supplierId) == null)
                throw new InvalidOperationException($"Supplier ID {supplierId} does not exist.");
            if (_products.Exists(p => p.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Product '{name}' already exists.");

            var product = new Product(_nextProductId++, name, description, price,
                                       stock, categoryId, supplierId, lowStockThreshold);
            _products.Add(product);

            LogTransaction(product.ProductId, product.Name, actor,
                           TransactionType.AddProduct, 0, $"Product added with stock: {stock}");
            return product;
        }

        public List<Product> GetAllProducts() => new List<Product>(_products);

        public Product? GetProductById(int id) =>
            _products.Find(p => p.ProductId == id);

        public List<Product> SearchProducts(string keyword)
        {
            string kw = keyword.Trim().ToLower();
            return _products.FindAll(p =>
                p.Name.ToLower().Contains(kw) ||
                p.Description.ToLower().Contains(kw));
        }

        public void UpdateProduct(int productId, string name, string description,
                                   double price, int categoryId, int supplierId,
                                   int lowStockThreshold, User actor)
        {
            var product = GetProductById(productId)
                ?? throw new KeyNotFoundException($"Product ID {productId} not found.");
            if (GetCategoryById(categoryId) == null)
                throw new InvalidOperationException($"Category ID {categoryId} does not exist.");
            if (GetSupplierById(supplierId) == null)
                throw new InvalidOperationException($"Supplier ID {supplierId} does not exist.");

            product.Name = name;
            product.Description = description;
            product.Price = price;
            product.CategoryId = categoryId;
            product.SupplierId = supplierId;
            product.LowStockThreshold = lowStockThreshold;

            LogTransaction(product.ProductId, product.Name, actor,
                           TransactionType.UpdateProduct, 0, "Product details updated.");
        }

        public void DeleteProduct(int productId, User actor)
        {
            var product = GetProductById(productId)
                ?? throw new KeyNotFoundException($"Product ID {productId} not found.");

            LogTransaction(product.ProductId, product.Name, actor,
                           TransactionType.DeleteProduct, 0, "Product removed from inventory.");
            _products.Remove(product);
        }

        public void RestockProduct(int productId, int quantity, User actor)
        {
            if (quantity <= 0)
                throw new ArgumentException("Restock quantity must be greater than zero.");

            var product = GetProductById(productId)
                ?? throw new KeyNotFoundException($"Product ID {productId} not found.");

            product.StockQuantity += quantity;
            LogTransaction(product.ProductId, product.Name, actor,
                           TransactionType.Restock, quantity, $"Restocked. New stock: {product.StockQuantity}");
        }

        public void DeductStock(int productId, int quantity, User actor)
        {
            if (quantity <= 0)
                throw new ArgumentException("Deduction quantity must be greater than zero.");

            var product = GetProductById(productId)
                ?? throw new KeyNotFoundException($"Product ID {productId} not found.");

            if (quantity > product.StockQuantity)
                throw new InvalidOperationException(
                    $"Insufficient stock. Available: {product.StockQuantity}, Requested: {quantity}");

            product.StockQuantity -= quantity;
            LogTransaction(product.ProductId, product.Name, actor,
                           TransactionType.Deduction, -quantity, $"Stock deducted. Remaining: {product.StockQuantity}");
        }

        // ── INVENTORY REPORTS ────────────────────────────────────────────────

        public List<Product> GetLowStockProducts() =>
            _products.FindAll(p => p.IsLowStock);

        public double GetTotalInventoryValue() =>
            _products.Sum(p => p.TotalValue);

        // ── TRANSACTION LOGGING ──────────────────────────────────────────────

        private void LogTransaction(int productId, string productName, User actor,
                                     TransactionType type, int qtyChanged, string notes)
        {
            var record = new TransactionRecord(
                _nextTransactionId++, productId, productName,
                actor.UserId, actor.Username, type, qtyChanged, notes);
            _transactions.Add(record);
        }
    }
}
