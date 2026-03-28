using TodoApp.Models;

namespace TodoApp.Services
{
    public class UserService
    {
        private static List<User> _users = new List<User>();
        private static int _nextId = 1;

        static UserService()
        {
            // Add sample user
            _users.Add(new User
            {
                Id = _nextId++,
                Name = "John Doe",
                Email = "john.doe@example.com",
                Phone = "555-1234",
                Bio = "Passionate developer and todo list enthusiast.",
                TotalTodos = 0,
                CompletedTodos = 0
            });
        }

        public List<User> GetAll()
        {
            return _users.ToList();
        }

        public User? GetById(int id)
        {
            return _users.FirstOrDefault(u => u.Id == id);
        }

        public User Create(User user)
        {
            user.Id = _nextId++;
            user.CreatedAt = DateTime.Now;
            _users.Add(user);
            return user;
        }

        public User? Update(int id, User updatedUser)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user == null) return null;

            user.Name = updatedUser.Name;
            user.Email = updatedUser.Email;
            user.Phone = updatedUser.Phone;
            user.Bio = updatedUser.Bio;

            return user;
        }

        public bool Delete(int id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user == null) return false;

            return _users.Remove(user);
        }

        public void UpdateTodoStats(int userId, int totalTodos, int completedTodos)
        {
            var user = _users.FirstOrDefault(u => u.Id == userId);
            if (user != null)
            {
                user.TotalTodos = totalTodos;
                user.CompletedTodos = completedTodos;
            }
        }
    }
}
