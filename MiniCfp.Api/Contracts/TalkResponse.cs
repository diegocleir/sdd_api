using MiniCfp.Api.Models;

namespace MiniCfp.Api.Contracts;

public record TalkResponse(int Id, string Title, string SpeakerName, TalkStatus Status, int EventId, string EventName);
