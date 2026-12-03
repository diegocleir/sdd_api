namespace MiniCfp.Api.Models;

public class Talk
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string SpeakerName { get; set; } = string.Empty;
    public TalkStatus Status { get; set; } = TalkStatus.Pending;
    public int EventId { get; set; }
    public Event Event { get; set; } = null!;
}
