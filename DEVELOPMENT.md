# Development Guide

This guide covers architecture, design patterns, and implementation details for developers working on the project.

## Architecture Overview

```
┌─────────────────────────────────────────────────────────────┐
│                    WinUI3 Frontend                          │
│  ┌──────────────────────────────────────────────────────┐   │
│  │ MainWindow.xaml (UI Layer)                           │   │
│  │ ├─ Conversations ListView                            │   │
│  │ ├─ Messages ScrollViewer                             │   │
│  │ └─ MessageInput TextBox                              │   │
│  └──────────────────────────────────────────────────────┘   │
│  ┌──────────────────────────────────────────────────────┐   │
│  │ MainWindow.xaml.cs (CodeBehind)                       │   │
│  │ ├─ LoadConversationsAsync()                           │   │
│  │ ├─ LoadMessagesAsync()                               │   │
│  │ ├─ SendMessageAsync()                                │   │
│  │ └─ Event Handlers                                    │   │
│  └──────────────────────────────────────────────────────┘   │
│  ┌──────────────────────────────────────────────────────┐   │
│  │ Services (HTTP Communication)                         │   │
│  │ ├─ BackendService                                    │   │
│  │ └─ HTTP client to backend API                        │   │
│  └──────────────────────────────────────────────────────┘   │
│  ┌──────────────────────────────────────────────────────┐   │
│  │ Models (Data Transfer)                                │   │
│  │ ├─ Conversation                                      │   │
│  │ └─ Message                                           │   │
│  └──────────────────────────────────────────────────────┘   │
└─────────────────────────────────────────────────────────────┘
                          ↓ HTTP API
┌─────────────────────────────────────────────────────────────┐
│                   ASP.NET Core Backend                       │
│  ┌──────────────────────────────────────────────────────┐   │
│  │ Controllers/Endpoints (API Layer)                     │   │
│  │ ├─ GET /api/conversations                            │   │
│  │ ├─ POST /api/conversations                           │   │
│  │ ├─ POST /api/conversations/{id}/messages/send        │   │
│  │ └─ DELETE /api/conversations/{id}                    │   │
│  └──────────────────────────────────────────────────────┘   │
│  ┌──────────────────────────────────────────────────────┐   │
│  │ Services (Business Logic)                             │   │
│  │ ├─ LMStudioClient (AI Integration)                   │   │
│  │ │  └─ ParseStreamAsync() [SSE parsing]               │   │
│  │ └─ MessageService (future)                           │   │
│  └──────────────────────────────────────────────────────┘   │
│  ┌──────────────────────────────────────────────────────┐   │
│  │ Data (Database Layer)                                 │   │
│  │ ├─ AIChatDbContext (EF Core)                         │   │
│  │ ├─ Models: Conversation, Message                     │   │
│  │ └─ Migrations                                        │   │
│  └──────────────────────────────────────────────────────┘   │
└─────────────────────────────────────────────────────────────┘
                          ↓ SQLite
┌─────────────────────────────────────────────────────────────┐
│                   SQLite Database                            │
│  ├─ Conversations Table                                      │
│  └─ Messages Table                                           │
└─────────────────────────────────────────────────────────────┘
```

## Key Design Patterns

### 1. Separation of Concerns

Each layer has a specific responsibility:

- **UI Layer (XAML)** - Display and user interaction
- **CodeBehind/ViewModel** - UI logic and state management
- **Service Layer** - HTTP communication and business logic
- **Data Layer** - Database access and ORM
- **External API** - LM Studio integration

### 2. Async/Await Pattern

All I/O operations use async/await for responsiveness:

```csharp
// ✓ Correct
public async Task LoadConversationsAsync()
{
    var conversations = await _backendService.GetConversationsAsync();
}

// ✗ Avoid blocking calls
var conversations = _backendService.GetConversationsAsync().Result;
```

### 3. Streaming Responses

SSE (Server-Sent Events) used for token-by-token streaming:

```
Backend         →        Frontend
LM Studio sends tokens
→ Backend parses SSE
  → Sends each token as "data: token"
    → Frontend accumulates into full message
      → Displays in UI
```

### 4. Dependency Injection

Backend uses DI for testability:

```csharp
// In Program.cs
builder.Services.AddScoped<AIChatDbContext>();
builder.Services.AddScoped<LMStudioClient>();

// In endpoints
app.MapPost("/api/conversations", async (AIChatDbContext db, LMStudioClient llm) => 
{
    // Use injected dependencies
});
```

## Project Structure

### Frontend - `AIChatApp/`

```
AIChatApp/
├── Models/
│   └── ChatModels.cs              # Conversation, Message DTOs
├── Services/
│   └── BackendService.cs          # HTTP client for backend
├── ViewModels/
│   └── ChatViewModel.cs           # (Currently unused, for MVVM)
├── MainWindow.xaml                # Main UI layout
├── MainWindow.xaml.cs             # Event handlers and logic
├── App.xaml                       # Application configuration
├── App.xaml.cs                    # App lifecycle
└── AIChatApp.csproj               # Project configuration
```

### Backend - `AIChatBackend/`

```
AIChatBackend/
├── Models/
│   ├── Conversation.cs            # EF Core entity
│   └── Message.cs                 # EF Core entity
├── Services/
│   ├── LMStudioModels.cs          # Request/Response DTOs
│   └── LMStudioClient.cs          # LM Studio HTTP client
├── Controllers/
│   ├── ConversationEndpoints.cs   # REST endpoints
│   └── Dtos.cs                    # API request/response DTOs
├── Data/
│   ├── AIChatDbContext.cs         # EF Core context
│   └── Migrations/
│       └── [timestamp]_InitialCreate.cs
├── Program.cs                     # Startup configuration
├── appsettings.json               # Configuration
└── AIChatBackend.csproj           # Project configuration
```

## Important Code Paths

### Send Message Flow

1. **Frontend** - User types message, clicks Send
   ```csharp
   // MainWindow.xaml.cs
   private async void SendMessage()
   {
       var message = MessageInput.Text;
       // Call backend...
   }
   ```

2. **Frontend Service** - Send HTTP request
   ```csharp
   // BackendService.cs
   public async IAsyncEnumerable<string> SendMessageAsync(Guid conversationId, string message)
   {
       var request = new { message };
       using var response = await _client.PostAsJsonAsync($"{_baseUrl}/{conversationId}/messages/send", request);
       using var stream = await response.Content.ReadAsStreamAsync();
       // Yield tokens as they arrive...
   }
   ```

3. **Backend Endpoint** - Handle request
   ```csharp
   // ConversationEndpoints.cs
   app.MapPost("/{id}/messages/send", SendMessage);
   
   private static async Task SendMessage(Guid id, SendMessageRequest request, AIChatDbContext db, LMStudioClient llm)
   {
       // Save user message
       // Call LM Studio
       // Return SSE stream
   }
   ```

4. **LM Studio Client** - Stream from LM Studio
   ```csharp
   // LMStudioClient.cs
   public async IAsyncEnumerable<string> StreamAsync(List<ChatMessage> messages)
   {
       // Call LM Studio API with stream: true
       // Parse SSE response
       // Yield each token
   }
   ```

5. **LM Studio** - Generate response
   - Model inference
   - Sends tokens as Server-Sent Events

## Common Tasks

### Adding a New API Endpoint

1. **Define DTO** in `Controllers/Dtos.cs`:
   ```csharp
   public class MyNewRequest
   {
       public string Field { get; set; }
   }
   ```

2. **Add endpoint** in `Controllers/ConversationEndpoints.cs`:
   ```csharp
   app.MapPost("/my-endpoint", MyHandler);
   
   private static async Task<IResult> MyHandler(MyNewRequest request, AIChatDbContext db)
   {
       // Implement logic
       return Results.Ok(result);
   }
   ```

3. **Add service method** in `Services/BackendService.cs`:
   ```csharp
   public async Task<T> MyNewMethodAsync()
   {
       var response = await _client.PostAsync(...);
       return await response.Content.ReadAsAsync<T>();
   }
   ```

4. **Call from UI** in `MainWindow.xaml.cs`:
   ```csharp
   var result = await _backendService.MyNewMethodAsync();
   ```

### Adding Database Migration

```bash
cd AIChatBackend

# If you modified Models/Conversation.cs or Models/Message.cs:
dotnet ef migrations add DescriptiveNameOfChange

# Check generated migration
dotnet ef migrations list

# Apply migration (automatic on startup, or manual):
dotnet ef database update
```

### Debugging

#### Frontend Debugging

- **Visual Studio**: F5 to debug
- **Visual Studio Code**: Install C# extension, set breakpoints
- **Console Output**: Use `Debug.WriteLine()` in code

#### Backend Debugging

- **Visual Studio**: F5 to debug
- **Direct**: `dotnet run` shows console output
- **Logging**: Add to `Program.cs`:
  ```csharp
  builder.Logging.SetMinimumLevel(LogLevel.Debug);
  ```

### Testing Backend Endpoints

```powershell
# List conversations
curl http://localhost:5000/api/conversations

# Create conversation
curl -X POST http://localhost:5000/api/conversations `
  -H "Content-Type: application/json" `
  -d '{\"title\":\"Test\"}'

# Send message (with streaming)
curl -X POST http://localhost:5000/api/conversations/550e8400-e29b-41d4-a716-446655440000/messages/send `
  -H "Content-Type: application/json" `
  -d '{\"message\":\"Hello\"}' `
  -N
```

## Performance Considerations

### Frontend

- **Avoid blocking UI thread**
  ```csharp
  // ✓ Good - async
  var result = await LoadDataAsync();
  
  // ✗ Bad - blocks UI
  var result = LoadDataAsync().Result;
  ```

- **Efficient message rendering**
  - Use `ScrollViewer` for large lists
  - Consider virtualizing if 1000+ messages
  - Don't rebuild entire UI on each update

### Backend

- **Connection pooling**
  ```csharp
  // ✓ Good - reuse HttpClient
  private static readonly HttpClient _client = new HttpClient();
  
  // ✗ Bad - new client per request
  using var client = new HttpClient();
  ```

- **Stream responses** for large data
  - Don't accumulate entire response in memory
  - Parse and yield tokens as they arrive

- **Database indexing**
  - Currently basic schema
  - Consider indexes on `ConversationId` if query performance degrades

### Database

- **Connection pooling** - EF Core handles automatically
- **Query optimization** - Use `.ToListAsync()` not `.ToList()`
- **Pagination** - Add limits for large result sets

## Security

### Current State (Development)

- ✅ HTTPS not required (localhost only)
- ✅ No authentication needed
- ⚠️ CORS open to all origins
- ⚠️ No input validation

### Production Hardening

1. **Authentication**
   ```csharp
   builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
       .AddJwtBearer(options => { /* configure */ });
   ```

2. **CORS Restriction**
   ```csharp
   builder.Services.AddCors(options =>
   {
       options.AddDefaultPolicy(builder =>
       {
           builder.WithOrigins("https://yourdomain.com")
               .AllowAnyMethod()
               .AllowAnyHeader();
       });
   });
   ```

3. **Input Validation**
   ```csharp
   if (string.IsNullOrWhiteSpace(request.Message))
       return Results.BadRequest("Message cannot be empty");
   ```

4. **Rate Limiting**
   ```csharp
   builder.Services.AddRateLimiter(options =>
   {
       options.AddFixedWindowLimiter("api", policy =>
       {
           policy.PermitLimit = 100;
           policy.Window = TimeSpan.FromMinutes(1);
       });
   });
   ```

## Testing Strategy

### Manual Testing Checklist

- [ ] Create new conversation
- [ ] Send simple message
- [ ] Watch response stream
- [ ] Send multiple messages in one conversation
- [ ] Switch between conversations
- [ ] Verify messages persist (close/reopen app)
- [ ] Test error cases (LM Studio offline, etc.)

### Automated Testing (Future)

```csharp
[TestClass]
public class ConversationApiTests
{
    [TestMethod]
    public async Task CreateConversation_WithValidTitle_ReturnsOk()
    {
        // Arrange
        var client = new HttpClient { BaseAddress = new Uri("http://localhost:5000") };
        
        // Act
        var response = await client.PostAsJsonAsync("/api/conversations", 
            new { title = "Test" });
        
        // Assert
        Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
    }
}
```

## Git Workflow

### Committing Changes

```bash
# Regular commits during development
git add .
git commit -m "feat: description of feature"

# Push regularly
git push origin main
```

### Commit Message Format

```
feat: add new feature
fix: fix a bug
docs: update documentation
refactor: reorganize code
test: add tests
chore: update dependencies

Example:
feat: implement markdown rendering for responses
docs: add API documentation
```

## Deployment

### Local Testing

```bash
# Build release version
dotnet publish -c Release

# Run release build
./bin/Release/net10.0/AIChatApp.exe
```

### Future: GitHub Actions

Create `.github/workflows/build.yml` for CI/CD pipeline.

## Roadmap

### Phase 2
- [ ] Markdown rendering
- [ ] Code syntax highlighting
- [ ] Delete/rename conversations
- [ ] Copy to clipboard

### Phase 3
- [ ] Settings UI
- [ ] Message regeneration
- [ ] Search conversations
- [ ] Dark/light theme

### Phase 4
- [ ] Copilot Agents integration
- [ ] Multi-model support
- [ ] Token counting

## Resources

- **WinUI3 Docs**: [microsoft.com/winui](https://microsoft.com/winui)
- **ASP.NET Core**: [docs.microsoft.com](https://docs.microsoft.com)
- **Entity Framework**: [docs.microsoft.com/ef](https://docs.microsoft.com/ef)
- **LM Studio API**: OpenAI-compatible API format
- **.NET Best Practices**: [microsoft.com/dotnet](https://microsoft.com/dotnet)

---

**Last Updated**: June 2026
