using System.Net.Http;
using System.Text;
using System.Text.Json;
using YMH219_Chatbot.Models;

namespace YMH219_Chatbot.Services
{
    /// <summary>
    /// Sohbet mantığını kapsülleyen servis sınıfı.
    /// HttpClient ile POST isteği gönderir, JSON gövdeyi hazırlar/çözer ve
    /// konuşma geçmişini tutarak bağlamı korur.
    /// Yerel (Ollama) ve bulut (OpenAI uyumlu) sağlayıcıları destekler.
    /// </summary>
    public sealed class ChatService : IDisposable
    {
        private readonly AppSettings _settings;
        private readonly HttpClient _httpClient;
        private readonly List<ChatMessage> _history = new();

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public ChatService(AppSettings settings)
        {
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
            _httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(_settings.TimeoutSeconds)
            };
        }

        /// <summary>Geçerli konuşma geçmişi (bağlam yönetimi için).</summary>
        public IReadOnlyList<ChatMessage> History => _history;

        /// <summary>Konuşma geçmişini temizler.</summary>
        public void ClearHistory() => _history.Clear();

        /// <summary>
        /// Kullanıcı mesajını geçmişe ekler, servise gönderir ve asistanın yanıtını döndürür.
        /// </summary>
        public async Task<string> SendMessageAsync(string userMessage, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(userMessage))
            {
                return string.Empty;
            }

            _history.Add(new ChatMessage(ChatRoles.User, userMessage.Trim()));

            try
            {
                var reply = _settings.IsOllama
                    ? await SendToOllamaAsync(cancellationToken)
                    : await SendToOpenAiAsync(cancellationToken);

                _history.Add(new ChatMessage(ChatRoles.Assistant, reply));
                return reply;
            }
            catch (ChatServiceException)
            {
                throw;
            }
            catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
            {
                throw new ChatServiceException(
                    "İstek zaman aşımına uğradı. Model yanıt vermedi (yerel model yüklü olmayabilir).", ex);
            }
            catch (HttpRequestException ex)
            {
                throw new ChatServiceException(
                    $"Servise ulaşılamadı ({_settings.BaseUrl}). Servisin çalıştığından emin olun.", ex);
            }
            catch (Exception ex)
            {
                throw new ChatServiceException("Beklenmeyen bir hata oluştu: " + ex.Message, ex);
            }
        }

        /// <summary>Konuşma geçmişini sistem talimatıyla birlikte istek gövdesine çevirir.</summary>
        private List<object> BuildMessages()
        {
            var messages = new List<object>();

            if (!string.IsNullOrWhiteSpace(_settings.SystemPrompt))
            {
                messages.Add(new { role = ChatRoles.System, content = _settings.SystemPrompt });
            }

            foreach (var message in _history)
            {
                messages.Add(new { role = message.Role, content = message.Content });
            }

            return messages;
        }

        private async Task<string> SendToOllamaAsync(CancellationToken cancellationToken)
        {
            var payload = new
            {
                model = _settings.Model,
                messages = BuildMessages(),
                stream = false
            };

            var json = JsonSerializer.Serialize(payload);
            using var content = new StringContent(json, Encoding.UTF8, "application/json");

            var url = $"{_settings.BaseUrl.TrimEnd('/')}/api/chat";
            using var response = await _httpClient.PostAsync(url, content, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                throw new ChatServiceException($"Ollama hata döndürdü ({(int)response.StatusCode}): {body}");
            }

            var result = JsonSerializer.Deserialize<OllamaResponse>(body, JsonOptions);
            var reply = result?.Message?.Content;

            if (string.IsNullOrWhiteSpace(reply))
            {
                throw new ChatServiceException("Ollama boş bir yanıt döndürdü.");
            }

            return reply.Trim();
        }

        private async Task<string> SendToOpenAiAsync(CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(_settings.ApiKey))
            {
                throw new ChatServiceException(
                    "API anahtarı bulunamadı. appsettings.json içine 'apiKey' ekleyin veya CHATBOT_API_KEY ortam değişkenini tanımlayın.");
            }

            var payload = new
            {
                model = _settings.Model,
                messages = BuildMessages(),
                temperature = _settings.Temperature
            };

            var json = JsonSerializer.Serialize(payload);
            using var request = new HttpRequestMessage(HttpMethod.Post, $"{_settings.BaseUrl.TrimEnd('/')}/chat/completions")
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
            request.Headers.Add("Authorization", $"Bearer {_settings.ApiKey}");

            using var response = await _httpClient.SendAsync(request, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                throw new ChatServiceException($"API hata döndürdü ({(int)response.StatusCode}): {body}");
            }

            var result = JsonSerializer.Deserialize<OpenAiResponse>(body, JsonOptions);
            var reply = result?.Choices?.FirstOrDefault()?.Message?.Content;

            if (string.IsNullOrWhiteSpace(reply))
            {
                throw new ChatServiceException("API boş bir yanıt döndürdü.");
            }

            return reply.Trim();
        }

        public void Dispose() => _httpClient.Dispose();

        // ---- Yanıt modelleri (JSON çözümleme için) ----

        private sealed class OllamaResponse
        {
            public OllamaMessage? Message { get; set; }
        }

        private sealed class OllamaMessage
        {
            public string? Role { get; set; }
            public string? Content { get; set; }
        }

        private sealed class OpenAiResponse
        {
            public List<OpenAiChoice>? Choices { get; set; }
        }

        private sealed class OpenAiChoice
        {
            public OpenAiMessage? Message { get; set; }
        }

        private sealed class OpenAiMessage
        {
            public string? Role { get; set; }
            public string? Content { get; set; }
        }
    }
}
