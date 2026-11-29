using System.Text;
using YMH219_ChatApp.Models;
using YMH219_ChatApp.Network;

namespace YMH219_ChatApp.Forms;

public class ClientForm : Form
{
    private readonly ChatClientService _client = new();

    private TextBox _txtHost = null!;
    private NumericUpDown _numPort = null!;
    private TextBox _txtUsername = null!;
    private Button _btnConnect = null!;
    private Button _btnDisconnect = null!;
    private Button _btnSaveChat = null!;
    private Label _lblStatus = null!;
    private RichTextBox _rtbChat = null!;
    private TextBox _txtMessage = null!;
    private Button _btnSend = null!;

    public ClientForm()
    {
        Text = "Chat İstemcisi (TCP Client)";
        ClientSize = new Size(760, 520);
        MinimumSize = new Size(700, 450);
        StartPosition = FormStartPosition.CenterScreen;

        InitializeUi();
        BindEvents();
    }

    private void InitializeUi()
    {
        var connectPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 62,
            BackColor = Color.FromArgb(30, 41, 59),
            Padding = new Padding(10)
        };

        var lblHost = new Label { Text = "IP/Host:", ForeColor = Color.White, AutoSize = true, Location = new Point(10, 20) };
        _txtHost = new TextBox { Text = "127.0.0.1", Location = new Point(66, 17), Width = 105 };

        var lblPort = new Label { Text = "Port:", ForeColor = Color.White, AutoSize = true, Location = new Point(180, 20) };
        _numPort = new NumericUpDown { Minimum = 1024, Maximum = 65535, Value = 5000, Location = new Point(216, 17), Width = 72 };

        var lblUser = new Label { Text = "Kullanıcı:", ForeColor = Color.White, AutoSize = true, Location = new Point(296, 20) };
        _txtUsername = new TextBox { Text = $"Ogrenci{Random.Shared.Next(10, 99)}", Location = new Point(358, 17), Width = 115 };

        _btnConnect = new Button
        {
            Text = "Bağlan",
            BackColor = Color.FromArgb(16, 185, 129),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            Bounds = new Rectangle(482, 14, 78, 30)
        };
        _btnConnect.FlatAppearance.BorderSize = 0;
        _btnConnect.Click += async (_, _) => await ConnectAsync();

        _btnDisconnect = new Button
        {
            Text = "Bağlantıyı Kes",
            BackColor = Color.FromArgb(220, 38, 38),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            Bounds = new Rectangle(566, 14, 106, 30),
            Enabled = false
        };
        _btnDisconnect.FlatAppearance.BorderSize = 0;
        _btnDisconnect.Click += (_, _) => _client.Disconnect();

        _btnSaveChat = new Button
        {
            Text = "Kaydet",
            BackColor = Color.FromArgb(59, 130, 246),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Bounds = new Rectangle(678, 14, 68, 30)
        };
        _btnSaveChat.FlatAppearance.BorderSize = 0;
        _btnSaveChat.Click += (_, _) => SaveChatHistory();

        connectPanel.Controls.AddRange(new Control[]
        {
            lblHost, _txtHost, lblPort, _numPort, lblUser, _txtUsername, _btnConnect, _btnDisconnect, _btnSaveChat
        });

        _lblStatus = new Label
        {
            Dock = DockStyle.Top,
            Height = 28,
            BackColor = Color.FromArgb(241, 245, 249),
            ForeColor = Color.FromArgb(185, 28, 28),
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(12, 0, 0, 0),
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            Text = "Durum: Bağlı değil  |  İpucu: Özel mesaj için '/pm kullanıcı_adı mesaj' yazabilirsiniz."
        };

        var inputPanel = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 50,
            Padding = new Padding(10, 8, 10, 8),
            BackColor = Color.FromArgb(248, 250, 252)
        };

        _txtMessage = new TextBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10.5f),
            PlaceholderText = "Mesajınızı yazın ve Enter'a basın...",
            Enabled = false
        };
        _txtMessage.KeyDown += async (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await SendMessageAsync();
            }
        };

        _btnSend = new Button
        {
            Text = "Mesaj Gönder",
            Dock = DockStyle.Right,
            Width = 125,
            BackColor = Color.FromArgb(37, 99, 235),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Enabled = false
        };
        _btnSend.FlatAppearance.BorderSize = 0;
        _btnSend.Click += async (_, _) => await SendMessageAsync();

        inputPanel.Controls.Add(_txtMessage);
        inputPanel.Controls.Add(_btnSend);

        var chatContainer = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };
        _rtbChat = new RichTextBox
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            Font = new Font("Segoe UI", 10),
            BackColor = Color.White
        };
        chatContainer.Controls.Add(_rtbChat);

        Controls.Add(chatContainer);
        Controls.Add(inputPanel);
        Controls.Add(_lblStatus);
        Controls.Add(connectPanel);
    }

    private void BindEvents()
    {
        _client.MessageReceived += msg => RunOnUi(() => AppendFormattedMessage(msg));

        _client.ConnectionStateChanged += (connected, statusText) => RunOnUi(() =>
        {
            _btnConnect.Enabled = !connected;
            _txtHost.Enabled = !connected;
            _numPort.Enabled = !connected;
            _txtUsername.Enabled = !connected;

            _btnDisconnect.Enabled = connected;
            _txtMessage.Enabled = connected;
            _btnSend.Enabled = connected;

            _lblStatus.Text = $"Durum: {statusText}  |  Özel mesaj: /pm <kullanıcı> <mesaj>";
            _lblStatus.ForeColor = connected ? Color.FromArgb(21, 128, 61) : Color.FromArgb(185, 28, 28);

            if (connected)
            {
                Text = $"Chat İstemcisi - {_client.Username}";
                _txtMessage.Focus();
            }
        });

        _client.ErrorOccurred += err => RunOnUi(() =>
        {
            MessageBox.Show(err, "Bağlantı / İletişim Bildirimi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        });
    }

    private async Task ConnectAsync()
    {
        _btnConnect.Enabled = false;
        await _client.ConnectAsync(_txtHost.Text, (int)_numPort.Value, _txtUsername.Text);
        if (!_client.IsConnected)
        {
            _btnConnect.Enabled = true;
        }
    }

    private async Task SendMessageAsync()
    {
        if (string.IsNullOrWhiteSpace(_txtMessage.Text))
        {
            return;
        }

        string text = _txtMessage.Text;
        _txtMessage.Clear();
        await _client.SendTextAsync(text);
    }

    private void AppendFormattedMessage(ChatMessage msg)
    {
        Color color = msg.Type switch
        {
            ChatMessageType.System => Color.DimGray,
            ChatMessageType.Private => Color.Purple,
            _ => msg.Sender.Equals(_client.Username, StringComparison.OrdinalIgnoreCase)
                ? Color.FromArgb(29, 78, 216)
                : Color.FromArgb(15, 23, 42)
        };

        _rtbChat.SelectionStart = _rtbChat.TextLength;
        _rtbChat.SelectionLength = 0;
        _rtbChat.SelectionColor = color;
        _rtbChat.AppendText(msg.ToDisplayLine() + Environment.NewLine);
        _rtbChat.SelectionColor = _rtbChat.ForeColor;
        _rtbChat.ScrollToCaret();
    }

    private void SaveChatHistory()
    {
        if (string.IsNullOrWhiteSpace(_rtbChat.Text))
        {
            MessageBox.Show("Kaydedilecek mesaj bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Filter = "Metin Dosyası (*.txt)|*.txt",
            FileName = $"chat_history_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
        };

        if (dialog.ShowDialog() == DialogResult.OK)
        {
            try
            {
                File.WriteAllText(dialog.FileName, _rtbChat.Text, Encoding.UTF8);
                MessageBox.Show("Sohbet geçmişi kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Dosya kaydedilemedi: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void RunOnUi(Action action)
    {
        if (IsDisposed || !IsHandleCreated)
        {
            return;
        }

        if (InvokeRequired)
        {
            BeginInvoke(action);
        }
        else
        {
            action();
        }
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        _client.Dispose();
        base.OnFormClosing(e);
    }
}
