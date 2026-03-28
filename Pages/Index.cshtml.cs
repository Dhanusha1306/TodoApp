using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TodoApp.Models;
using TodoApp.Services;

namespace TodoApp.Pages;

public class IndexModel : PageModel
{
    private readonly TodoService _todoService;
    private readonly UserService _userService;

    public IndexModel(TodoService todoService, UserService userService)
    {
        _todoService = todoService;
        _userService = userService;
    }

    public List<TodoItem> Todos { get; set; } = new List<TodoItem>();
    public new User? User { get; set; }

    [BindProperty]
    public User? UserUpdate { get; set; }

    public void OnGet()
    {
        Todos = _todoService.GetAll();
        User = _userService.GetAll().FirstOrDefault();
        
        if (User != null)
        {
            User.TotalTodos = Todos.Count;
            User.CompletedTodos = Todos.Count(t => t.IsCompleted);
            _userService.UpdateTodoStats(User.Id, User.TotalTodos, User.CompletedTodos);
        }
    }

    public IActionResult OnPost(string title)
    {
        if (!string.IsNullOrEmpty(title))
        {
            var todo = new TodoItem { Title = title };
            _todoService.Create(todo);
        }
        return RedirectToPage();
    }

    public IActionResult OnPostToggle(int id)
    {
        var todo = _todoService.GetById(id);
        if (todo != null)
        {
            todo.IsCompleted = !todo.IsCompleted;
            _todoService.Update(id, todo);
        }
        return RedirectToPage();
    }

    public IActionResult OnPostDelete(int id)
    {
        _todoService.Delete(id);
        return RedirectToPage();
    }

    public IActionResult OnPostUpdateUser()
    {
        if (UserUpdate != null && ModelState.IsValid)
        {
            var updatedUser = _userService.Update(UserUpdate.Id, UserUpdate);
            if (updatedUser != null)
            {
                TempData["Success"] = "Profile updated successfully!";
            }
        }
        return RedirectToPage();
    }
}
