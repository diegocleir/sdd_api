using Microsoft.EntityFrameworkCore;
using MiniCfp.Api.Contracts;
using Microsoft.AspNetCore.Http.HttpResults;
using MiniCfp.Api.Data;
using MiniCfp.Api.Models;

namespace MiniCfp.Api.Endpoints;

public static class TalkEndpoints
{
    public static void MapTalkEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/talks");

        group.MapGet("/", async (AppDbContext db) =>
        {
            var talks = await db.Talks
                .AsNoTracking()
                .OrderByDescending(t => t.Id)
                .Select(t => new TalkResponse(t.Id, t.Title, t.SpeakerName, t.Status, t.EventId, t.Event.Name))
                .ToListAsync();

            return Results.Ok(talks);
        });

        group.MapPost("/", async Task<Results<Created<TalkResponse>, ValidationProblem>> (CreateTalkRequest request, AppDbContext db) =>
        {
            var ev = await db.Events
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == request.EventId && e.IsActive);

            if (ev is null)
            {
                return TypedResults.ValidationProblem(new Dictionary<string, string[]>
                {
                    ["eventId"] = ["O evento não existe ou não está ativo."]
                });
            }

            var talk = new Talk
            {
                Title = request.Title,
                SpeakerName = request.SpeakerName,
                EventId = ev.Id,
                Status = TalkStatus.Pending
            };
            db.Talks.Add(talk);
            await db.SaveChangesAsync();

            return TypedResults.Created(
                $"/api/talks/{talk.Id}",
                new TalkResponse(talk.Id, talk.Title, talk.SpeakerName, talk.Status, talk.EventId, ev.Name));
        });

        group.MapPatch("/{id:int}/status", async Task<Results<NoContent, NotFound, ValidationProblem>> (int id, UpdateTalkStatusRequest request, AppDbContext db) =>
        {
            var talk = await db.Talks.FirstOrDefaultAsync(t => t.Id == id);

            if (talk is null)
            {
                return TypedResults.NotFound();
            }

            if (request.Status == TalkStatus.Pending)
            {
                return TypedResults.ValidationProblem(new Dictionary<string, string[]>
                {
                    ["status"] = ["O status deve ser Approved ou Rejected."]
                });
            }

            if (talk.Status != TalkStatus.Pending)
            {
                return TypedResults.ValidationProblem(new Dictionary<string, string[]>
                {
                    ["status"] = ["Somente palestras pendentes podem ser avaliadas."]
                });
            }

            talk.Status = request.Status;
            await db.SaveChangesAsync();

            return TypedResults.NoContent();
        });
    }
}
