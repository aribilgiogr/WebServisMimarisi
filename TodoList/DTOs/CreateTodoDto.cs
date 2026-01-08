namespace TodoList.DTOs
{
    public class CreateTodoDto
    {
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public DateTime DueDate { get; set; } = DateTime.Now;
        public DateTime? ExpireDate { get; set; }
        public string Priority { get; set; } = "Medium";
    }
}
