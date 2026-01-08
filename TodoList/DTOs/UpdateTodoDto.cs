namespace TodoList.DTOs
{
    public class UpdateTodoDto
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? ExpireDate { get; set; }
        public string? Priority { get; set; }
        public bool? IsCompleted { get; set; }
    }
}
