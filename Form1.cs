using YMH219_Chatbot.Models;
using YMH219_Chatbot.Services;

namespace YMH219_Chatbot
{
    public partial class Form1 : Form
    {
        // Renk paleti (koyu lacivert tema)
        private static readonly Color UserColor = Color.FromArgb(96, 165, 250);    // mavi
        private static readonly Color BotColor = Color.FromArgb(52, 211, 153);     // yeşil
        private static readonly Color SystemColor = Color.FromArgb(248, 113, 113); // kırmızı
        private static readonly Color BodyColor = Color.FromArgb(226, 232, 240);   // açık gri

        private readonly ChatService _chatService;
        private readonly string _statusBase;
        private bool _isBusy;

        public Form1()
        {
            InitializeComponent();

            var settings = AppSettings.Load();
            _chatService = new ChatService(settings);

            _statusBase = $"{settings.Provider}  •  {settings.Model}";
            statusLabel.Text = _statusBase;

            AppendMessage("Bot", "Merhaba! Ben YMH219 ders asistanıyım. Sorunu yazabilirsin.", BotColor);
        }

        private async void sendButton_Click(object sender, EventArgs e)
        {
            await SendAsync();
        }

        private async void inputBox_KeyDown(object sender, KeyEventArgs e)
        {
            // Enter = gönder, Shift+Enter = yeni satır
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                await SendAsync();
            }
        }

        private async Task SendAsync()
        {
            if (_isBusy)
            {
                return;
            }

            var text = inputBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(text))
            {
                return;
            }

            inputBox.Clear();
            AppendMessage("Sen", text, UserColor);
            SetBusy(true);

            try
            {
                var reply = await _chatService.SendMessageAsync(text);
                AppendMessage("Bot", reply, BotColor);
            }
            catch (ChatServiceException ex)
            {
                AppendMessage("Sistem", ex.Message, SystemColor);
            }
            catch (Exception ex)
            {
                AppendMessage("Sistem", "Beklenmeyen hata: " + ex.Message, SystemColor);
            }
            finally
            {
                SetBusy(false);
            }
        }

        /// <summary>İstek sürerken giriş alanını kilitler ve durum metnini güncelleler.</summary>
        private void SetBusy(bool busy)
        {
            _isBusy = busy;
            sendButton.Enabled = !busy;
            inputBox.Enabled = !busy;
            sendButton.Text = busy ? "Bekleniyor..." : "Gönder";
            statusLabel.Text = busy ? "Asistan yanıtlıyor..." : _statusBase;

            if (!busy)
            {
                inputBox.Focus();
            }
        }

        /// <summary>Sohbet alanına biçimlendirilmiş bir mesaj ekler ve en alta kaydırır.</summary>
        private void AppendMessage(string sender, string message, Color senderColor)
        {
            chatBox.SelectionStart = chatBox.TextLength;
            chatBox.SelectionLength = 0;

            chatBox.SelectionFont = new Font("Segoe UI", 9F, FontStyle.Bold);
            chatBox.SelectionColor = senderColor;
            chatBox.AppendText($"{sender}  {DateTime.Now:HH:mm}\n");

            chatBox.SelectionFont = new Font("Segoe UI", 10F, FontStyle.Regular);
            chatBox.SelectionColor = BodyColor;
            chatBox.AppendText(message + "\n\n");

            chatBox.SelectionStart = chatBox.TextLength;
            chatBox.ScrollToCaret();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _chatService.Dispose();
            base.OnFormClosed(e);
        }
    }
}
