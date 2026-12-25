using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using voice_notes_dotnet.Data;
using voice_notes_dotnet.Exceptions;
using voice_notes_dotnet.Mappers;
using voice_notes_dotnet.Repositories;
using voice_notes_dotnet.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<VoiceNotesDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DatabaseDefaultConnection")));

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IRecordingRepository, RecordingRepository>();
builder.Services.AddScoped<IRecordingService, RecordingService>();
builder.Services.AddSingleton<RecordingMapper>();

var app = builder.Build();

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;
        if (exception is RecordingNotFoundException notFound)
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            await context.Response.WriteAsJsonAsync(new { error = notFound.Message });
            return;
        }

        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await context.Response.WriteAsJsonAsync(new { error = "An unexpected error occurred." });
    });
});

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
