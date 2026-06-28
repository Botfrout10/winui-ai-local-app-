# API Documentation

Complete REST API reference for the WinUI3 AI Chat backend service.

## Base URL

```
http://localhost:5000/api
```

## Authentication

Currently no authentication is required (localhost only). In production, add JWT or API key authentication.

---

## Conversations

### List All Conversations

Get all conversations for the user.

**Endpoint:**
```
GET /api/conversations
```

**Response:**
```json
{
  "data": [
    {
      "id": "550e8400-e29b-41d4-a716-446655440000",
      "title": "How to learn Rust",
      "model": "mistral-7b",
      "createdAt": "2026-01-15T10:30:00Z",
      "updatedAt": "2026-01-15T11:45:00Z"
    },
    {
      "id": "6ba7b810-9dad-11d1-80b4-00c04fd430c8",
      "title": "Python debugging tips",
      "model": "mistral-7b",
      "createdAt": "2026-01-14T09:00:00Z",
      "updatedAt": "2026-01-14T09:30:00Z"
    }
  ]
}
```

**Status Codes:**
- `200 OK` - Success

---

### Create New Conversation

Start a new conversation with optional title.

**Endpoint:**
```
POST /api/conversations
```

**Request Body:**
```json
{
  "title": "My new chat",
  "model": "mistral-7b"
}
```

**Response:**
```json
{
  "data": {
    "id": "550e8400-e29b-41d4-a716-446655440000",
    "title": "My new chat",
    "model": "mistral-7b",
    "createdAt": "2026-01-15T10:30:00Z",
    "updatedAt": "2026-01-15T10:30:00Z"
  }
}
```

**Status Codes:**
- `201 Created` - Conversation created
- `400 Bad Request` - Invalid request body

---

### Get Conversation Details

Retrieve a specific conversation with all its messages.

**Endpoint:**
```
GET /api/conversations/{id}
```

**Path Parameters:**
- `id` (UUID) - Conversation ID

**Response:**
```json
{
  "data": {
    "id": "550e8400-e29b-41d4-a716-446655440000",
    "title": "How to learn Rust",
    "model": "mistral-7b",
    "createdAt": "2026-01-15T10:30:00Z",
    "updatedAt": "2026-01-15T11:45:00Z",
    "messages": [
      {
        "id": "550e8400-e29b-41d4-a716-446655440001",
        "role": "user",
        "content": "How do I get started with Rust?",
        "createdAt": "2026-01-15T10:31:00Z"
      },
      {
        "id": "550e8400-e29b-41d4-a716-446655440002",
        "role": "assistant",
        "content": "Rust is a systems programming language...",
        "createdAt": "2026-01-15T10:32:00Z"
      }
    ]
  }
}
```

**Status Codes:**
- `200 OK` - Success
- `404 Not Found` - Conversation not found

---

### Delete Conversation

Permanently delete a conversation and all its messages.

**Endpoint:**
```
DELETE /api/conversations/{id}
```

**Path Parameters:**
- `id` (UUID) - Conversation ID

**Response:**
```json
{
  "success": true,
  "message": "Conversation deleted successfully"
}
```

**Status Codes:**
- `200 OK` - Successfully deleted
- `404 Not Found` - Conversation not found

---

## Messages

### Get Conversation Messages

Retrieve all messages in a conversation.

**Endpoint:**
```
GET /api/conversations/{id}/messages
```

**Path Parameters:**
- `id` (UUID) - Conversation ID

**Query Parameters:**
- `limit` (int, optional) - Limit number of messages (default: all)
- `skip` (int, optional) - Skip N messages for pagination (default: 0)

**Response:**
```json
{
  "data": [
    {
      "id": "550e8400-e29b-41d4-a716-446655440001",
      "conversationId": "550e8400-e29b-41d4-a716-446655440000",
      "role": "user",
      "content": "Hello, how are you?",
      "createdAt": "2026-01-15T10:31:00Z"
    },
    {
      "id": "550e8400-e29b-41d4-a716-446655440002",
      "conversationId": "550e8400-e29b-41d4-a716-446655440000",
      "role": "assistant",
      "content": "I'm doing well, thanks for asking!",
      "createdAt": "2026-01-15T10:32:00Z"
    }
  ]
}
```

**Status Codes:**
- `200 OK` - Success
- `404 Not Found` - Conversation not found

---

### Send Message and Stream Response

Send a user message and receive streaming AI response.

**Endpoint:**
```
POST /api/conversations/{id}/messages/send
```

**Path Parameters:**
- `id` (UUID) - Conversation ID

**Request Body:**
```json
{
  "message": "What is machine learning?"
}
```

**Response - Server-Sent Events (SSE):**

The response uses Server-Sent Events streaming. Each token is sent as it's generated.

```
event: token
data: What

event: token
data:  is

event: token
data:  machine

event: token
data:  learning

event: done
data: {"id": "550e8400...", "role": "assistant", "content": "What is machine learning...", "createdAt": "..."}
```

**Event Types:**
- `token` - A single token from the model response
- `done` - Final complete message object
- `error` - Error during processing

**Example Token Stream:**
```
data: Machine
data:  learning
data:  is
data:  a
data:  subset
data:  of
data:  AI
...
```

**Complete Message Response:**
```json
{
  "id": "550e8400-e29b-41d4-a716-446655440003",
  "conversationId": "550e8400-e29b-41d4-a716-446655440000",
  "role": "assistant",
  "content": "Machine learning is a subset of artificial intelligence...",
  "createdAt": "2026-01-15T10:35:00Z"
}
```

**Status Codes:**
- `200 OK` - Streaming started successfully
- `400 Bad Request` - Invalid message format
- `404 Not Found` - Conversation not found
- `500 Internal Server Error` - LM Studio connection error

**Error Response:**
```json
{
  "error": "Unable to connect to LM Studio",
  "details": "Connection refused on localhost:1234"
}
```

---

## Request/Response Format

### Common Response Structure

All responses follow this structure:

**Success Response:**
```json
{
  "data": { /* response data */ },
  "success": true
}
```

**Error Response:**
```json
{
  "error": "Error message",
  "details": "Additional details",
  "statusCode": 400
}
```

---

## Data Models

### Conversation

```typescript
interface Conversation {
  id: string;                    // UUID v4
  title: string;                 // Conversation title
  model: string;                 // Model name (e.g., "mistral-7b")
  createdAt: string;             // ISO 8601 timestamp
  updatedAt: string;             // ISO 8601 timestamp
  messages?: Message[];          // Messages in conversation (optional)
}
```

### Message

```typescript
interface Message {
  id: string;                    // UUID v4
  conversationId: string;        // FK to Conversation
  role: "user" | "assistant";    // Message sender
  content: string;               // Message text
  createdAt: string;             // ISO 8601 timestamp
}
```

### CreateConversationRequest

```typescript
interface CreateConversationRequest {
  title?: string;                // Optional conversation title
  model?: string;                // Optional model name (defaults to configured model)
}
```

### SendMessageRequest

```typescript
interface SendMessageRequest {
  message: string;               // User message text
}
```

---

## LM Studio Integration

The backend communicates with LM Studio's OpenAI-compatible API.

**LM Studio Endpoint:**
```
http://localhost:1234/v1/chat/completions
```

**Configuration:**
- Set in `appsettings.json` under `LMStudio.ApiUrl`
- Default: `http://localhost:1234/v1`

**Request Format:**
```json
{
  "model": "mistral-7b",
  "messages": [
    {"role": "system", "content": "You are a helpful assistant."},
    {"role": "user", "content": "What is 2+2?"},
    {"role": "assistant", "content": "2+2 equals 4."},
    {"role": "user", "content": "And what about 3+3?"}
  ],
  "temperature": 0.7,
  "stream": true
}
```

**Response Format:**
```
data: {"choices":[{"delta":{"role":"assistant","content":" 3"}}]}
data: {"choices":[{"delta":{"role":"assistant","content":"+3"}}]}
data: {"choices":[{"delta":{"role":"assistant","content":" equals"}}]}
data: {"choices":[{"delta":{"role":"assistant","content":" 6"}}]}
data: [DONE]
```

---

## Error Handling

### Common HTTP Status Codes

| Code | Meaning | Example |
|------|---------|---------|
| 200 | OK | Request successful |
| 201 | Created | New resource created |
| 400 | Bad Request | Invalid parameters |
| 404 | Not Found | Resource doesn't exist |
| 500 | Server Error | Backend crashed |
| 503 | Unavailable | LM Studio not responding |

### Error Response Format

```json
{
  "statusCode": 500,
  "error": "Internal Server Error",
  "details": "Unable to connect to LM Studio at http://localhost:1234/v1"
}
```

---

## Rate Limiting

Currently no rate limiting. Consider adding in production:
- Per-IP rate limiting
- Per-conversation message limits
- Token counting for billing

---

## Security Considerations

### Current (Development)
- ❌ No authentication
- ❌ No authorization
- ⚠️ CORS open to all origins

### Recommended (Production)
- ✅ JWT token authentication
- ✅ API key validation
- ✅ CORS restricted to frontend origin
- ✅ HTTPS only
- ✅ Rate limiting
- ✅ Input validation/sanitization
- ✅ SQL injection prevention (EF Core handles this)

---

## Examples

### cURL

**Create Conversation:**
```bash
curl -X POST http://localhost:5000/api/conversations \
  -H "Content-Type: application/json" \
  -d '{"title":"My Chat","model":"mistral-7b"}'
```

**Send Message:**
```bash
curl -X POST "http://localhost:5000/api/conversations/550e8400-e29b-41d4-a716-446655440000/messages/send" \
  -H "Content-Type: application/json" \
  -d '{"message":"Hello!"}' \
  -N  # Disable buffering for streaming
```

### JavaScript/Fetch

**List Conversations:**
```javascript
const response = await fetch('http://localhost:5000/api/conversations');
const { data } = await response.json();
console.log(data);
```

**Send Message with Streaming:**
```javascript
const response = await fetch(
  'http://localhost:5000/api/conversations/550e8400-e29b-41d4-a716-446655440000/messages/send',
  {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ message: 'Hello!' })
  }
);

const reader = response.body.getReader();
while (true) {
  const { done, value } = await reader.read();
  if (done) break;
  console.log(new TextDecoder().decode(value));
}
```

### C# / HttpClient

**Send Message with Streaming:**
```csharp
using var client = new HttpClient();
using var response = await client.PostAsync(
  "http://localhost:5000/api/conversations/{id}/messages/send",
  new StringContent(JsonSerializer.Serialize(new { message = "Hello!" }))
);

using var stream = await response.Content.ReadAsStreamAsync();
using var reader = new StreamReader(stream);
string line;
while ((line = await reader.ReadLineAsync()) != null) {
    Console.WriteLine(line);
}
```

---

## Version History

| Version | Date | Changes |
|---------|------|---------|
| 1.0 | June 2026 | Initial API |

---

**Last Updated**: June 2026
