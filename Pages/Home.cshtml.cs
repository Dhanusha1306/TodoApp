using Microsoft.AspNetCore.Mvc.RazorPages;
using TodoApp.Models;
using TodoApp.Services;

namespace TodoApp.Pages
{
    public class HomeModel : PageModel
    {
        private readonly UserService _userService;
        private readonly TodoService _todoService;

        public HomeModel(UserService userService, TodoService todoService)
        {
            _userService = userService;
            _todoService = todoService;
        }

        public new User? User { get; set; }

        public void OnGet()
        {
            // Get the first user (for demo purposes)
            User = _userService.GetAll().FirstOrDefault();
            
            if (User != null)
            {
                var todos = _todoService.GetAll();
                User.TotalTodos = todos.Count;
                User.CompletedTodos = todos.Count(t => t.IsCompleted);
                _userService.UpdateTodoStats(User.Id, User.TotalTodos, User.CompletedTodos);
            }
        }
    }
}
