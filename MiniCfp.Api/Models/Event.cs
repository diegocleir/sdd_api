namespace MiniCfp.Api.Models;

public class Event
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateOnly EventDate { get; set; }
    public bool IsActive { get; set; }
    public List<Talk> Talks { get; set; } = [];
}
