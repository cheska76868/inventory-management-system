namespace InventorySystem.Models
{
    public class Product
    {
        private int _productId;
        private string _name;
        private string _description;
        private double _price;
        private int _stockQuantity;
        private int _lowStockThreshold;
        private int _categoryId;
        private int _supplierId;

        public int ProductId
        {
            get { return _productId; }
            private set { _productId = value; }
        }

        public string Name
        {
            get { return _name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Product name cannot be empty.");
                _name = value.Trim();
            }
        }

        public string Description
        {
            get { return _description; }
            set { _description = value?.Trim() ?? "N/A"; }
        }

        public double Price
        {
            get { return _price; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Price cannot be negative.");
                _price = value;
            }
        }

        public int StockQuantity
        {
            get { return _stockQuantity; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Stock quantity cannot be negative.");
                _stockQuantity = value;
            }
        }

        public int LowStockThreshold
        {
            get { return _lowStockThreshold; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Low stock threshold cannot be negative.");
                _lowStockThreshold = value;
            }
        }

        public int CategoryId
        {
            get { return _categoryId; }
            set { _categoryId = value; }
        }

        public int SupplierId
        {
            get { return _supplierId; }
            set { _supplierId = value; }
        }

        public bool IsLowStock => _stockQuantity <= _lowStockThreshold;

        public double TotalValue => _price * _stockQuantity;

        public Product(int productId, string name, string description, double price,
                       int stockQuantity, int categoryId, int supplierId, int lowStockThreshold = 5)
        {
            ProductId = productId;
            Name = name;
            Description = description;
            Price = price;
            StockQuantity = stockQuantity;
            CategoryId = categoryId;
            SupplierId = supplierId;
            LowStockThreshold = lowStockThreshold;
        }

        public override string ToString()
        {
            return $"[ID: {ProductId}] {Name} | Price: {Price:C} | Stock: {StockQuantity} | Category ID: {CategoryId} | Supplier ID: {SupplierId}";
        }
    }
}
