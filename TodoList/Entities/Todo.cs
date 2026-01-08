namespace TodoList.Entities
{
    public class Todo
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime DueDate { get; set; } = DateTime.Now;
        public DateTime? ExpireDate { get; set; }
        public DateTime? CompleteDate { get; set; }
        public Priority Priority { get; set; }
    }

    public enum Priority { Low, Medium, High }
}
