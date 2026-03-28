namespace TodoApp.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string? Bio { get; set; }
        public int TotalTodos { get; set; }
        public int CompletedTodos { get; set; }
    }
}
