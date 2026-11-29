using System.Text.Json;

namespace YMH219_ChatApp.Models;

public enum ChatMessageType
{
    Join,
    Public,
    Private,
    System
}

public class ChatMessage
{
    public ChatMessageType Type { get; set; }
    public string Sender { get; set; } = string.Empty;
    public string Recipient { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.Now;

    public string Serialize()
    {
        return JsonSerializer.Serialize(this);
    }

    public static ChatMessage? Deserialize(string line)
    {
        try
        {
            return JsonSerializer.Deserialize<ChatMessage>(line);
        }
        catch
        {
            return null;
        }
    }

    public string ToDisplayLine()
    {
        string time = Timestamp.ToString("HH:mm:ss");
        return Type switch
        {
            ChatMessageType.System => $"[{time}] [SİSTEM] {Content}",
            ChatMessageType.Private => $"[{time}] [ÖZEL: {Sender} -> {Recipient}] {Content}",
            _ => $"[{time}] {Sender}: {Content}"
        };
    }
}
