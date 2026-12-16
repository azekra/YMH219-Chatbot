namespace YMH219_Chatbot.Services
{
    /// <summary>
    /// Sohbet servisi sırasında oluşan, kullanıcıya gösterilebilecek (anlaşılır) hatalar için özel istisna.
    /// </summary>
    public sealed class ChatServiceException : Exception
    {
        public ChatServiceException(string message, Exception? innerException = null)
            : base(message, innerException)
        {
        }
    }
}
