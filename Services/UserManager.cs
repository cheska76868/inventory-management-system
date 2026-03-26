using InventorySystem.Models;

namespace InventorySystem.Services
{
    public class UserManager
    {
        private List<User> _users;
        private int _nextUserId = 1;

        public UserManager()
        {
            _users = new List<User>();
            // Seed a default admin account
            _users.Add(new User(_nextUserId++, "admin", "admin123", "System Administrator", UserRole.Admin));
        }

        public User? Login(string username, string password)
        {
            var user = _users.Find(u => u.Username == username.Trim().ToLower());
            if (user == null || !user.ValidatePassword(password))
                return null;
            return user;
        }

        public User RegisterUser(string username, string password, string fullName, UserRole role)
        {
            if (_users.Exists(u => u.Username == username.Trim().ToLower()))
                throw new InvalidOperationException($"Username '{username}' is already taken.");
            if (password.Length < 6)
                throw new ArgumentException("Password must be at least 6 characters.");

            var user = new User(_nextUserId++, username, password, fullName, role);
            _users.Add(user);
            return user;
        }

        public IReadOnlyList<User> GetAllUsers() => _users.AsReadOnly();
    }
}
