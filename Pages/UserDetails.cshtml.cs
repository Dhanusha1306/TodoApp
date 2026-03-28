using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TodoApp.Models;
using TodoApp.Services;

namespace TodoApp.Pages
{
    public class UserDetailsModel : PageModel
    {
        private readonly UserService _userService;
        private readonly TodoService _todoService;

        public UserDetailsModel(UserService userService, TodoService todoService)
        {
            _userService = userService;
            _todoService = todoService;
        }

        [BindProperty]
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

        public IActionResult OnPost()
        {
            if (User != null && ModelState.IsValid)
            {
                var updatedUser = _userService.Update(User.Id, User);
                if (updatedUser != null)
                {
                    // Recalculate todo stats
                    var todos = _todoService.GetAll();
                    updatedUser.TotalTodos = todos.Count;
                    updatedUser.CompletedTodos = todos.Count(t => t.IsCompleted);
                    _userService.UpdateTodoStats(updatedUser.Id, updatedUser.TotalTodos, updatedUser.CompletedTodos);
                    
                    User = updatedUser;
                    TempData["Success"] = "Profile updated successfully!";
                }
            }
            return Page();
        }
    }
}
