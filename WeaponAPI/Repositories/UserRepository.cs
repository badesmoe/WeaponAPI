using WeaponAPI.Models;

namespace WeaponAPI.Repositories
{
    public class UserRepository
    {
        private readonly List<User> _users;
        private int _nextId;
        public UserRepository()
        {
            _users = new List<User>();
            _nextId = 1;
        }
        public IEnumerable<User> GetAll()
        {
            return new List<User>(_users);
        }
        public User? GetById(int id)
        {
            return _users.FirstOrDefault(u => u.Id == id);
        }
        public User? GetByUsername(string username)
        {
            return _users.FirstOrDefault(u => u.Username == username);
        }
        public User Add(User user)
        {
            if (GetByUsername(user.Username) != null)
                throw new ArgumentException("Brugernavnet findes allerede");
            user.Id = _nextId++;
            _users.Add(user);
            return user;
        }

        public User? Delete(int id)
        {
            var user = GetById(id);
            if (user == null)
            {
                return null;
            }
            _users.Remove(user);
            return user;
        }
        public User? ValidateUser(string username, string password)
        {
            User? user = GetByUsername(username);
            if (user == null || user.Password != password)
            {
                return null;
            }
            return user;
        }
    }
}
