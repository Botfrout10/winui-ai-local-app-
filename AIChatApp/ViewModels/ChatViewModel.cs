using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AIChatApp.Models;
using AIChatApp.Services;
using System.Collections.ObjectModel;

namespace AIChatApp.ViewModels;

public partial class ChatViewModel : ObservableObject
{
    private readonly IBackendService _backendService;

    [ObservableProperty]
    private ObservableCollection<Conversation> conversations = new();

    [ObservableProperty]
    private ObservableCollection<Message> messages = new();

    [ObservableProperty]
    private Conversation? selectedConversation;

    [ObservableProperty]
    private string userInput = string.Empty;

    [ObservableProperty]
    private bool isLoading = false;

    [ObservableProperty]
    private string assistantMessage = string.Empty;

    public ChatViewModel()
    {
        _backendService = new BackendService();
    }

    [RelayCommand]
    public async Task LoadConversations()
    {
        IsLoading = true;
        try
        {
            var convos = await _backendService.GetConversationsAsync();
            Conversations.Clear();
            foreach (var c in convos)
            {
                Conversations.Add(c);
            }
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    public async Task CreateConversation()
    {
        IsLoading = true;
        try
        {
            var newConvo = await _backendService.CreateConversationAsync("New Conversation");
            Conversations.Insert(0, newConvo);
            SelectedConversation = newConvo;
            await LoadMessages();
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    public async Task SelectConversation(Conversation conversation)
    {
        SelectedConversation = conversation;
        await LoadMessages();
    }

    [RelayCommand]
    public async Task LoadMessages()
    {
        if (SelectedConversation == null) return;

        IsLoading = true;
        try
        {
            var msgs = await _backendService.GetMessagesAsync(SelectedConversation.Id);
            Messages.Clear();
            foreach (var m in msgs)
            {
                Messages.Add(m);
            }
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    public async Task SendMessage()
    {
        if (string.IsNullOrWhiteSpace(UserInput) || SelectedConversation == null)
            return;

        var userMsg = new Message
        {
            Id = Guid.NewGuid(),
            ConversationId = SelectedConversation.Id,
            Role = "user",
            Content = UserInput,
            CreatedAt = DateTime.UtcNow
        };

        Messages.Add(userMsg);
        var inputText = UserInput;
        UserInput = string.Empty;
        AssistantMessage = string.Empty;
        IsLoading = true;

        try
        {
            var stream = await _backendService.SendMessageAsync(SelectedConversation.Id, inputText);
            await foreach (var chunk in stream)
            {
                AssistantMessage += chunk;
            }

            // Reload messages to get the saved assistant message
            await LoadMessages();
        }
        catch (Exception ex)
        {
            AssistantMessage = $"Error: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    public async Task DeleteConversation()
    {
        if (SelectedConversation == null) return;

        IsLoading = true;
        try
        {
            await _backendService.DeleteConversationAsync(SelectedConversation.Id);
            Conversations.Remove(SelectedConversation);
            SelectedConversation = Conversations.FirstOrDefault();
            await LoadMessages();
        }
        finally
        {
            IsLoading = false;
        }
    }
}
