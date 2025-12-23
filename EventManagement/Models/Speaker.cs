namespace EventManagement.Models
{
    public class Speaker
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Role { get; set; } = null!;
        public int EventId { get; set; }
        public Event Event { get; set; } = null!;

    }
}
