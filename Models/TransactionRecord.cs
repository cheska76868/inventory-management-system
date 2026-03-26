namespace InventorySystem.Models
{
    public enum TransactionType
    {
        Restock,
        Deduction,
        AddProduct,
        UpdateProduct,
        DeleteProduct
    }

    public class TransactionRecord
    {
        private int _transactionId;
        private int _productId;
        private string _productName;
        private int _userId;
        private string _username;
        private TransactionType _type;
        private int _quantityChanged;
        private string _notes;
        private DateTime _timestamp;

        public int TransactionId
        {
            get { return _transactionId; }
            private set { _transactionId = value; }
        }

        public int ProductId
        {
            get { return _productId; }
            private set { _productId = value; }
        }

        public string ProductName
        {
            get { return _productName; }
            private set { _productName = value; }
        }

        public int UserId
        {
            get { return _userId; }
            private set { _userId = value; }
        }

        public string Username
        {
            get { return _username; }
            private set { _username = value; }
        }

        public TransactionType Type
        {
            get { return _type; }
            private set { _type = value; }
        }

        public int QuantityChanged
        {
            get { return _quantityChanged; }
            private set { _quantityChanged = value; }
        }

        public string Notes
        {
            get { return _notes; }
            private set { _notes = value ?? ""; }
        }

        public DateTime Timestamp
        {
            get { return _timestamp; }
            private set { _timestamp = value; }
        }

        public TransactionRecord(int transactionId, int productId, string productName,
                                  int userId, string username, TransactionType type,
                                  int quantityChanged = 0, string notes = "")
        {
            TransactionId = transactionId;
            ProductId = productId;
            ProductName = productName;
            UserId = userId;
            Username = username;
            Type = type;
            QuantityChanged = quantityChanged;
            Notes = notes;
            Timestamp = DateTime.Now;
        }

        public override string ToString()
        {
            string qtyInfo = QuantityChanged != 0 ? $" | Qty Change: {(QuantityChanged > 0 ? "+" : "")}{QuantityChanged}" : "";
            return $"[#{TransactionId}] {Timestamp:yyyy-MM-dd HH:mm:ss} | {Type,-15} | Product: {ProductName} (ID:{ProductId}){qtyInfo} | By: {Username} | {Notes}";
        }
    }
}
