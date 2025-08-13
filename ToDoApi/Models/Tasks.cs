namespace ToDoApi.Models
{
    public class Tasks
    {
        public int Id { get; set; }               // Maps to Id column
        public string Text { get; set; } = null!; // Maps to Text column
        public bool IsCompleted { get; set; }     // Maps to IsCompleted column
        public int UserId { get; set; }           // Maps to UserId column (optional for multi-user)
    }
}
