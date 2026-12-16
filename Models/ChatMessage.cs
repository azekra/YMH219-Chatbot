namespace YMH219_Chatbot.Models
{
    /// <summary>
    /// Konuşmadaki roller (istemci, asistan, sistem).
    /// </summary>
    public static class ChatRoles
    {
        public const string System = "system";
        public const string User = "user";
        public const string Assistant = "assistant";
    }

    /// <summary>
    /// Tek bir sohbet mesajını temsil eder (rol + içerik + zaman damgası).
    /// </summary>
    public sealed record ChatMessage(string Role, string Content)
    {
        public DateTime Timestamp { get; init; } = DateTime.Now;
    }
}
