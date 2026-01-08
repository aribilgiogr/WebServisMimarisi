using TodoList.Entities;

namespace TodoList.DTOs
{
    public class TodoListItemDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string Priority { get; set; } = null!;
        public bool IsCompleted { get; set; }
        public DateTime DueDate { get; set; }
    }
}
