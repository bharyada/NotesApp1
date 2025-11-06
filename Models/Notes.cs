namespace NoteApp.Models
{

    public enum PriorityLevel
    {
        Low,
        Medium,
        High
    }

    public class Notes
    {

        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public PriorityLevel Priority { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;


    }
}
