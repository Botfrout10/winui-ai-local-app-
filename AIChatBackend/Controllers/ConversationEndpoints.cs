using Microsoft.EntityFrameworkCore;
using AIChatBackend.Data;
using AIChatBackend.Models;
using AIChatBackend.Services;

namespace AIChatBackend.Controllers;

public static class ConversationEndpoints
{
    public static void MapConversationEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/conversations")
            .WithName("Conversations");

        group.MapGet("/", GetConversations)
            .WithName("GetConversations");

        group.MapPost("/", CreateConversation)
            .WithName("CreateConversation");

        group.MapGet("/{id}", GetConversation)
            .WithName("GetConversation");

        group.MapDelete("/{id}", DeleteConversation)
            .WithName("DeleteConversation");

        group.MapGet("/{id}/messages", GetMessages)
            .WithName("GetMessages");

        group.MapPost("/{id}/messages/send", SendMessage)
            .WithName("SendMessage");
    }

    private static async Task<IResult> GetConversations(AIChatDbContext db)
    {
        var conversations = await db.Conversations
            .OrderByDescending(c => c.UpdatedAt)
            .Select(c => new ConversationDto
            {
                Id = c.Id,
                Title = c.Title,
                CreatedAt = c.CreatedAt,
                UpdatedAt = c.UpdatedAt,
                Model = c.Model
            })
            .ToListAsync();

        return Results.Ok(conversations);
    }

    private static async Task<IResult> CreateConversation(CreateConversationRequest request, AIChatDbContext db)
    {
        var conversation = new Conversation
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Model = request.Model
        };

        db.Conversations.Add(conversation);
        await db.SaveChangesAsync();

        var dto = new ConversationDto
        {
            Id = conversation.Id,
            Title = conversation.Title,
            CreatedAt = conversation.CreatedAt,
            UpdatedAt = conversation.UpdatedAt,
            Model = conversation.Model
        };

        return Results.Created($"/api/conversations/{conversation.Id}", dto);
    }

    private static async Task<IResult> GetConversation(Guid id, AIChatDbContext db)
    {
        var conversation = await db.Conversations.FindAsync(id);
        if (conversation == null)
            return Results.NotFound();

        var dto = new ConversationDto
        {
            Id = conversation.Id,
            Title = conversation.Title,
            CreatedAt = conversation.CreatedAt,
            UpdatedAt = conversation.UpdatedAt,
            Model = conversation.Model
        };

        return Results.Ok(dto);
    }

    private static async Task<IResult> DeleteConversation(Guid id, AIChatDbContext db)
    {
        var conversation = await db.Conversations.FindAsync(id);
        if (conversation == null)
            return Results.NotFound();

        db.Conversations.Remove(conversation);
        await db.SaveChangesAsync();

        return Results.NoContent();
    }

    private static async Task<IResult> GetMessages(Guid id, AIChatDbContext db)
    {
        var messages = await db.Messages
            .Where(m => m.ConversationId == id)
            .OrderBy(m => m.CreatedAt)
            .Select(m => new MessageDto
            {
                Id = m.Id,
                ConversationId = m.ConversationId,
                Role = m.Role,
                Content = m.Content,
                CreatedAt = m.CreatedAt
            })
            .ToListAsync();

        return Results.Ok(messages);
    }

    private static async IAsyncEnumerable<string> SendMessage(
        Guid id,
        SendMessageRequest request,
        AIChatDbContext db,
        ILMStudioClient lmStudio,
        HttpContext context)
    {
        var conversation = await db.Conversations
            .Include(c => c.Messages)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (conversation == null)
        {
            context.Response.StatusCode = 404;
            yield break;
        }

        // Save user message
        var userMessage = new Message
        {
            Id = Guid.NewGuid(),
            ConversationId = id,
            Role = "user",
            Content = request.Content
        };

        db.Messages.Add(userMessage);
        await db.SaveChangesAsync();

        // Get previous messages
        var previousMessages = conversation.Messages
            .Select(m => new ChatMessage { Role = m.Role, Content = m.Content })
            .ToList();

        previousMessages.Add(new ChatMessage { Role = "user", Content = request.Content });

        // Stream response from LM Studio
        var assistantResponse = "";
        var hasError = false;
        var errorMessage = "";
        
        IAsyncEnumerable<string>? stream = null;
        try
        {
            stream = await lmStudio.ChatAsync(conversation.Model, previousMessages);
        }
        catch (Exception ex)
        {
            hasError = true;
            errorMessage = ex.Message;
            context.Response.StatusCode = 500;
        }

        if (hasError)
        {
            yield return $"Error: {errorMessage}";
            yield break;
        }

        if (stream == null)
        {
            yield break;
        }

        await foreach (var chunk in stream)
        {
            assistantResponse += chunk;
            yield return chunk;
        }

        // Save assistant message
        var assistantMessage = new Message
        {
            Id = Guid.NewGuid(),
            ConversationId = id,
            Role = "assistant",
            Content = assistantResponse
        };

        db.Messages.Add(assistantMessage);
        conversation.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
    }
}
