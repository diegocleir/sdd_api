using Microsoft.AspNetCore.Http.Json;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;
using MiniCfp.Api.Data;
using MiniCfp.Api.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("Default"),
        npgsql => npgsql.EnableRetryOnFailure()));

builder.Services.AddCors(o => o.AddPolicy("Web", p => p
    .WithOrigins("http://localhost:5200")
    .AllowAnyHeader()
    .AllowAnyMethod()));

builder.Services.AddProblemDetails(o => o.CustomizeProblemDetails = ctx =>
{
    // Chaves de erro de validação em camelCase, conforme o contrato (title, speakerName, eventId).
    if (ctx.ProblemDetails is HttpValidationProblemDetails vp)
    {
        var camel = vp.Errors.ToDictionary(e => JsonNamingPolicy.CamelCase.ConvertName(e.Key), e => e.Value);
        vp.Errors.Clear();
        foreach (var e in camel) vp.Errors[e.Key] = e.Value;
    }
});
builder.Services.AddValidation();
builder.Services.Configure<JsonOptions>(o =>
    o.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

app.UseCors("Web");

app.MapEventEndpoints();
app.MapTalkEndpoints();

app.Run();
