using Microsoft.EntityFrameworkCore;
using AIChatBackend.Data;
using AIChatBackend.Services;
using AIChatBackend.Controllers;

namespace AIChatBackend;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        var dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "aichat.db");
        var connectionString = $"Data Source={dbPath}";

        builder.Services.AddDbContext<AIChatDbContext>(options =>
            options.UseSqlite(connectionString));

        builder.Services.AddAuthorization();
        builder.Services.AddOpenApi();
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowLocalApp", policy =>
            {
                policy.AllowAnyOrigin()
                      .AllowAnyMethod()
                      .AllowAnyHeader();
            });
        });

        builder.Services.AddHttpClient<ILMStudioClient, LMStudioClient>();

        var app = builder.Build();

        // Apply migrations at startup
        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AIChatDbContext>();
            db.Database.Migrate();
        }

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.UseHttpsRedirection();
        app.UseCors("AllowLocalApp");
        app.UseAuthorization();

        app.MapConversationEndpoints();

        app.Run();
    }
}
