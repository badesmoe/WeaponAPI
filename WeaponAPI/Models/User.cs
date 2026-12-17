using Microsoft.AspNetCore.Identity;

namespace WeaponAPI.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public Role Role { get; set; } = Role.User;

        public User(string username, string password, Role role = Role.User)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                throw new ArgumentException("Username cannot be empty.");
            }
            if (string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentException("Password cannot be empty.");
            }
            Username = username;
            Password = password;
            Role = role;
        }
        public User() { }
        public override string ToString()
        {
            return $"User(Id={Id}, Username={Username}, Role={Role})";
        }
    }
}
