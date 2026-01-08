namespace TodoList.DTOs
{
    public class TodoDetailDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public string Priority { get; set; } = null!;
        public bool IsCompleted { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ExpireDate { get; set; }
        public DateTime? CompleteDate { get; set; }
        public int DaysRemaining => (ExpireDate.HasValue) ? (ExpireDate.Value - DateTime.Now).Days : int.MaxValue;
        public bool IsOverdue => !IsCompleted && ExpireDate.HasValue && ExpireDate.Value < DateTime.Now;
    }
}
