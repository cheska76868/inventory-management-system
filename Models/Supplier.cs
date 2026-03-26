namespace InventorySystem.Models
{
    public class Supplier
    {
        private int _supplierId;
        private string _name;
        private string _contactPerson;
        private string _email;
        private string _phone;

        public int SupplierId
        {
            get { return _supplierId; }
            private set { _supplierId = value; }
        }

        public string Name
        {
            get { return _name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Supplier name cannot be empty.");
                _name = value.Trim();
            }
        }

        public string ContactPerson
        {
            get { return _contactPerson; }
            set { _contactPerson = value?.Trim() ?? "N/A"; }
        }

        public string Email
        {
            get { return _email; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value) && !value.Contains("@"))
                    throw new ArgumentException("Invalid email format.");
                _email = value?.Trim() ?? "N/A";
            }
        }

        public string Phone
        {
            get { return _phone; }
            set { _phone = value?.Trim() ?? "N/A"; }
        }

        public Supplier(int supplierId, string name, string contactPerson = "N/A",
                        string email = "N/A", string phone = "N/A")
        {
            SupplierId = supplierId;
            Name = name;
            ContactPerson = contactPerson;
            Email = email;
            Phone = phone;
        }

        public override string ToString()
        {
            return $"[ID: {SupplierId}] {Name} | Contact: {ContactPerson} | Email: {Email} | Phone: {Phone}";
        }
    }
}
