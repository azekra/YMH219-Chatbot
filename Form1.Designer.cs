namespace YMH219_Chatbot
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private TableLayoutPanel rootLayout;
        private Panel headerPanel;
        private Label titleLabel;
        private Label statusLabel;
        private Panel chatPanel;
        private RichTextBox chatBox;
        private Panel inputPanel;
        private TableLayoutPanel inputLayout;
        private TextBox inputBox;
        private Button sendButton;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            rootLayout = new TableLayoutPanel();
            headerPanel = new Panel();
            titleLabel = new Label();
            statusLabel = new Label();
            chatPanel = new Panel();
            chatBox = new RichTextBox();
            inputPanel = new Panel();
            inputLayout = new TableLayoutPanel();
            inputBox = new TextBox();
            sendButton = new Button();

            rootLayout.SuspendLayout();
            headerPanel.SuspendLayout();
            chatPanel.SuspendLayout();
            inputPanel.SuspendLayout();
            inputLayout.SuspendLayout();
            SuspendLayout();

            // ---- rootLayout: 3 satır (başlık / sohbet / giriş) ----
            rootLayout.Dock = DockStyle.Fill;
            rootLayout.ColumnCount = 1;
            rootLayout.RowCount = 3;
            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));
            rootLayout.Controls.Add(headerPanel, 0, 0);
            rootLayout.Controls.Add(chatPanel, 0, 1);
            rootLayout.Controls.Add(inputPanel, 0, 2);

            // ---- headerPanel ----
            headerPanel.Dock = DockStyle.Fill;
            headerPanel.BackColor = Color.FromArgb(30, 41, 59);
            headerPanel.Padding = new Padding(16, 10, 16, 10);
            headerPanel.Controls.Add(titleLabel);
            headerPanel.Controls.Add(statusLabel);

            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(16, 10);
            titleLabel.Text = "YMH219 Chatbot";
            titleLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            titleLabel.ForeColor = Color.White;

            statusLabel.AutoSize = true;
            statusLabel.Location = new Point(18, 38);
            statusLabel.Text = "Bağlantı kuruluyor...";
            statusLabel.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            statusLabel.ForeColor = Color.FromArgb(148, 163, 184);

            // ---- chatPanel + chatBox ----
            chatPanel.Dock = DockStyle.Fill;
            chatPanel.BackColor = Color.FromArgb(15, 23, 42);
            chatPanel.Padding = new Padding(10);
            chatPanel.Controls.Add(chatBox);

            chatBox.Dock = DockStyle.Fill;
            chatBox.ReadOnly = true;
            chatBox.BorderStyle = BorderStyle.None;
            chatBox.BackColor = Color.FromArgb(15, 23, 42);
            chatBox.ForeColor = Color.FromArgb(226, 232, 240);
            chatBox.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            chatBox.ScrollBars = RichTextBoxScrollBars.Vertical;
            chatBox.TabStop = false;
            chatBox.DetectUrls = true;

            // ---- inputPanel + inputLayout ----
            inputPanel.Dock = DockStyle.Fill;
            inputPanel.BackColor = Color.FromArgb(30, 41, 59);
            inputPanel.Padding = new Padding(12);
            inputPanel.Controls.Add(inputLayout);

            inputLayout.Dock = DockStyle.Fill;
            inputLayout.ColumnCount = 2;
            inputLayout.RowCount = 1;
            inputLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            inputLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            inputLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            inputLayout.Controls.Add(inputBox, 0, 0);
            inputLayout.Controls.Add(sendButton, 1, 0);

            inputBox.Dock = DockStyle.Fill;
            inputBox.Multiline = true;
            inputBox.AcceptsReturn = true;
            inputBox.BorderStyle = BorderStyle.FixedSingle;
            inputBox.BackColor = Color.FromArgb(15, 23, 42);
            inputBox.ForeColor = Color.White;
            inputBox.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            inputBox.Margin = new Padding(0, 0, 8, 0);
            inputBox.KeyDown += inputBox_KeyDown;

            sendButton.Dock = DockStyle.Fill;
            sendButton.Text = "Gönder";
            sendButton.FlatStyle = FlatStyle.Flat;
            sendButton.FlatAppearance.BorderSize = 0;
            sendButton.BackColor = Color.FromArgb(37, 99, 235);
            sendButton.ForeColor = Color.White;
            sendButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            sendButton.Cursor = Cursors.Hand;
            sendButton.Margin = new Padding(0);
            sendButton.Click += sendButton_Click;

            // ---- Form1 ----
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 23, 42);
            ClientSize = new Size(820, 620);
            MinimumSize = new Size(520, 420);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH219 Chatbot";
            Controls.Add(rootLayout);

            rootLayout.ResumeLayout(false);
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            chatPanel.ResumeLayout(false);
            inputPanel.ResumeLayout(false);
            inputLayout.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
    }
}
