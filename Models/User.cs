namespace InventorySystem.Models
{
    public enum UserRole
    {
        Admin,
        Staff
    }

    public class User
    {
        private int _userId;
        private string _username;
        private string _passwordHash;
        private string _fullName;
        private UserRole _role;

        public int UserId
        {
            get { return _userId; }
            private set { _userId = value; }
        }

        public string Username
        {
            get { return _username; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Username cannot be empty.");
                _username = value.Trim().ToLower();
            }
        }

        public string PasswordHash
        {
            get { return _passwordHash; }
            private set { _passwordHash = value; }
        }

        public string FullName
        {
            get { return _fullName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Full name cannot be empty.");
                _fullName = value.Trim();
            }
        }

        public UserRole Role
        {
            get { return _role; }
            set { _role = value; }
        }

        public User(int userId, string username, string password, string fullName, UserRole role = UserRole.Staff)
        {
            UserId = userId;
            Username = username;
            PasswordHash = HashPassword(password);
            FullName = fullName;
            Role = role;
        }

        // Simple hash using built-in GetHashCode (for demo purposes)
        private string HashPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password cannot be empty.");
            return password.GetHashCode().ToString();
        }

        public bool ValidatePassword(string password)
        {
            return HashPassword(password) == PasswordHash;
        }

        public override string ToString()
        {
            return $"[ID: {UserId}] {FullName} (@{Username}) | Role: {Role}";
        }
    }
}
