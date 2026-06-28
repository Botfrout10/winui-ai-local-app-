namespace AIChatBackend.Models;

public class Conversation
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public string Model { get; set; } = "default";

    public ICollection<Message> Messages { get; set; } = new List<Message>();
}
