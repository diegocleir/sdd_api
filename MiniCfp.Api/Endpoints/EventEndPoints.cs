using Microsoft.EntityFrameworkCore;
using MiniCfp.Api.Contracts;
using MiniCfp.Api.Data;

namespace MiniCfp.Api.Endpoints;

public static class EventEndPoints
{
    public static void MapEventEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/events");

        group.MapGet("/", async (AppDbContext db) =>
        {
            var events = await db.Events
                .AsNoTracking()
                .Where(e => e.IsActive)
                .OrderBy(e => e.EventDate)
                .ThenBy(e => e.Id)
                .Select(e => new EventResponse(e.Id, e.Name, e.EventDate))
                .ToListAsync();

            return Results.Ok(events);
        });
    }
}
