using System.Text.Json;

namespace YMH219_Chatbot.Models
{
    /// <summary>
    /// Uygulama yapılandırması. appsettings.json dosyasından okunur.
    /// API anahtarı bu dosyada tutulmaz/kod içine gömülmez; .gitignore ile hariç tutulur
    /// veya CHATBOT_API_KEY ortam değişkeni ile verilir.
    /// </summary>
    public sealed class AppSettings
    {
        /// <summary>Kullanılacak sağlayıcı: "ollama" (yerel) veya "openai" (bulut / uyumlu API).</summary>
        public string Provider { get; set; } = "ollama";

        /// <summary>Servis adresi. Ollama: http://localhost:11434  •  Bulut: https://api.openai.com/v1</summary>
        public string BaseUrl { get; set; } = "http://localhost:11434";

        /// <summary>Kullanılacak model adı (ör. llama3.1, gpt-4o-mini).</summary>
        public string Model { get; set; } = "llama3.1";

        /// <summary>Yalnızca bulut sağlayıcılar için geçerlidir.</summary>
        public string ApiKey { get; set; } = string.Empty;

        /// <summary>Bota verilen rol / sistem talimatı.</summary>
        public string SystemPrompt { get; set; } = "Sen YMH219 Nesne Tabanlı Programlama dersi için yardımcı bir asistansın. Kısa ve net yanıt ver.";

        /// <summary>Yanıtın yaratıcılığı (0.0 - 1.0).</summary>
        public double Temperature { get; set; } = 0.7;

        /// <summary>İstek zaman aşımı (saniye).</summary>
        public int TimeoutSeconds { get; set; } = 120;

        public bool IsOllama => string.Equals(Provider, "ollama", StringComparison.OrdinalIgnoreCase);

        private static readonly JsonSerializerOptions Options = new()
        {
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true
        };

        /// <summary>
        /// Yapılandırmayı uygulama klasöründeki JSON dosyasından yükler.
        /// Dosya yoksa varsayılan değerler kullanılır. API anahtarı ortam değişkeninden
        /// (CHATBOT_API_KEY) okunarak geçersiz kılınabilir.
        /// </summary>
        public static AppSettings Load(string fileName = "appsettings.json")
        {
            var settings = new AppSettings();
            var path = Path.Combine(AppContext.BaseDirectory, fileName);

            if (File.Exists(path))
            {
                var json = File.ReadAllText(path);
                settings = JsonSerializer.Deserialize<AppSettings>(json, Options) ?? new AppSettings();
            }

            var envKey = Environment.GetEnvironmentVariable("CHATBOT_API_KEY");
            if (!string.IsNullOrWhiteSpace(envKey))
            {
                settings.ApiKey = envKey;
            }

            return settings;
        }
    }
}
