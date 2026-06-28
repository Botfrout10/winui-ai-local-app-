using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using AIChatApp.Models;
using AIChatApp.Services;
using System.Collections.ObjectModel;

namespace AIChatApp;

public sealed partial class MainWindow : Window
{
    private readonly IBackendService _backendService;
    private Conversation? _selectedConversation;

    public ObservableCollection<Conversation> Conversations { get; } = new();
    public ObservableCollection<Message> Messages { get; } = new();

    public MainWindow()
    {
        InitializeComponent();

        ExtendsContentIntoTitleBar = true;
        SetTitleBar(AppTitleBar);
        AppWindow.SetIcon("Assets/AppIcon.ico");

        _backendService = new BackendService();

        // Set data sources
        ConversationList.ItemsSource = Conversations;
        MessageList.ItemsSource = Messages;

        // Bind events
        ConversationList.SelectionChanged += ConversationList_SelectionChanged;
        MessagesScroll.Loaded += MessagesScroll_Loaded;

        // Load conversations on startup
        _ = LoadConversationsAsync();
    }

    private async void ConversationList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ConversationList.SelectedItem is Conversation conversation)
        {
            _selectedConversation = conversation;
            await LoadMessagesAsync();
        }
    }

    private void MessagesScroll_Loaded(object sender, RoutedEventArgs e)
    {
        ScrollToBottom();
    }

    private void ScrollToBottom()
    {
        if (MessagesScroll != null && Messages.Count > 0)
        {
            MessagesScroll.ChangeView(null, MessagesScroll.ScrollableHeight, null, false);
        }
    }

    private async void CreateNewConversation(object sender, RoutedEventArgs e)
    {
        try
        {
            var newConversation = await _backendService.CreateConversationAsync("New Conversation");
            Conversations.Insert(0, newConversation);
            ConversationList.SelectedItem = newConversation;
        }
        catch (Exception ex)
        {
            _ = new ContentDialog
            {
                Title = "Error",
                Content = $"Failed to create conversation: {ex.Message}",
                CloseButtonText = "OK",
                XamlRoot = Content.XamlRoot
            }.ShowAsync();
        }
    }

    private async void SendMessage(object sender, RoutedEventArgs e)
    {
        if (_selectedConversation == null || string.IsNullOrWhiteSpace(InputBox.Text))
            return;

        var messageText = InputBox.Text;
        InputBox.Text = string.Empty;

        // Add user message
        var userMessage = new Message
        {
            Id = Guid.NewGuid(),
            ConversationId = _selectedConversation.Id,
            Role = "user",
            Content = messageText,
            CreatedAt = DateTime.UtcNow
        };
        Messages.Add(userMessage);
        ScrollToBottom();

        try
        {
            // Stream response
            var stream = await _backendService.SendMessageAsync(_selectedConversation.Id, messageText);
            var assistantContent = "";
            await foreach (var chunk in stream)
            {
                assistantContent += chunk;
            }

            // Reload to get persisted message
            await LoadMessagesAsync();
        }
        catch (Exception ex)
        {
            var errorMessage = new Message
            {
                Id = Guid.NewGuid(),
                ConversationId = _selectedConversation.Id,
                Role = "error",
                Content = $"Error: {ex.Message}",
                CreatedAt = DateTime.UtcNow
            };
            Messages.Add(errorMessage);
        }
    }

    private async Task LoadConversationsAsync()
    {
        try
        {
            var conversations = await _backendService.GetConversationsAsync();
            Conversations.Clear();
            foreach (var c in conversations)
            {
                Conversations.Add(c);
            }

            // Select first conversation if available
            if (Conversations.Count > 0)
            {
                ConversationList.SelectedItem = Conversations[0];
            }
        }
        catch (Exception ex)
        {
            var dialog = new ContentDialog
            {
                Title = "Error Loading Conversations",
                Content = $"Failed to load conversations: {ex.Message}",
                CloseButtonText = "OK",
                XamlRoot = Content.XamlRoot
            };
            _ = dialog.ShowAsync();
        }
    }

    private async Task LoadMessagesAsync()
    {
        if (_selectedConversation == null)
            return;

        try
        {
            var messages = await _backendService.GetMessagesAsync(_selectedConversation.Id);
            Messages.Clear();
            foreach (var m in messages)
            {
                Messages.Add(m);
            }
            ScrollToBottom();
        }
        catch (Exception ex)
        {
            var dialog = new ContentDialog
            {
                Title = "Error Loading Messages",
                Content = $"Failed to load messages: {ex.Message}",
                CloseButtonText = "OK",
                XamlRoot = Content.XamlRoot
            };
            _ = dialog.ShowAsync();
        }
    }

    public static string FormatDate(DateTime date)
    {
        var now = DateTime.Now;
        var diff = now - date;

        if (diff.TotalMinutes < 1)
            return "just now";
        if (diff.TotalMinutes < 60)
            return $"{(int)diff.TotalMinutes}m ago";
        if (diff.TotalHours < 24)
            return $"{(int)diff.TotalHours}h ago";
        
        return date.ToString("MMM d");
    }
}

