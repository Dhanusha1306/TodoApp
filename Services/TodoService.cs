using TodoApp.Models;

namespace TodoApp.Services
{
    public class TodoService
    {
        private static List<TodoItem> _todos = new List<TodoItem>();
        private static int _nextId = 1;

        public List<TodoItem> GetAll()
        {
            return _todos.OrderBy(t => t.IsCompleted).ThenBy(t => t.CreatedAt).ToList();
        }

        public TodoItem? GetById(int id)
        {
            return _todos.FirstOrDefault(t => t.Id == id);
        }

        public TodoItem Create(TodoItem todo)
        {
            todo.Id = _nextId++;
            todo.CreatedAt = DateTime.Now;
            todo.IsCompleted = false;
            _todos.Add(todo);
            return todo;
        }

        public TodoItem? Update(int id, TodoItem updatedTodo)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo == null) return null;

            todo.Title = updatedTodo.Title;
            todo.IsCompleted = updatedTodo.IsCompleted;
            
            if (updatedTodo.IsCompleted && !todo.IsCompleted)
            {
                todo.CompletedAt = DateTime.Now;
            }
            else if (!updatedTodo.IsCompleted)
            {
                todo.CompletedAt = null;
            }

            return todo;
        }

        public bool Delete(int id)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo == null) return false;

            return _todos.Remove(todo);
        }
    }
}
