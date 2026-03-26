namespace InventorySystem.Models
{
    public class Category
    {
        private int _categoryId;
        private string _name;
        private string _description;

        public int CategoryId
        {
            get { return _categoryId; }
            private set { _categoryId = value; }
        }

        public string Name
        {
            get { return _name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Category name cannot be empty.");
                _name = value.Trim();
            }
        }

        public string Description
        {
            get { return _description; }
            set { _description = value?.Trim() ?? "N/A"; }
        }

        public Category(int categoryId, string name, string description = "N/A")
        {
            CategoryId = categoryId;
            Name = name;
            Description = description;
        }

        public override string ToString()
        {
            return $"[ID: {CategoryId}] {Name} — {Description}";
        }
    }
}
