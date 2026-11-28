namespace Todo.Api.Entities
{
    public class Task
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public DateTime DueDate {  get; set; }
        public DateTime? CompletedAt {  get; set; }
        public DateTime CreatedAt {  get; set; }
        public DateTime UpdatedAt {  get; set; }
        public int UserId { get; set; }
        public int? CategoryId { get; set; }
    }
}
