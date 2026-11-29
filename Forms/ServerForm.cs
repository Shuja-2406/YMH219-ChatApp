using System.Text;
using YMH219_ChatApp.Models;
using YMH219_ChatApp.Network;

namespace YMH219_ChatApp.Forms;

public class ServerForm : Form
{
    private readonly ChatServerService _server = new();

    private NumericUpDown _numPort = null!;
    private Button _btnStart = null!;
    private Button _btnStop = null!;
    private Button _btnSaveLog = null!;
    private Label _lblStatus = null!;
    private ListBox _lstClients = null!;
    private RichTextBox _rtbMessages = null!;
    private TextBox _txtAnnouncement = null!;
    private Button _btnAnnounce = null!;

    public ServerForm()
    {
        Text = "Chat Sunucusu (TCP Server)";
        ClientSize = new Size(820, 540);
        MinimumSize = new Size(760, 480);
        StartPosition = FormStartPosition.CenterScreen;

        InitializeUi();
        BindEvents();
    }

    private void InitializeUi()
    {
        var topBar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 56,
            BackColor = Color.FromArgb(15, 23, 42),
            Padding = new Padding(12)
        };

        var lblPort = new Label
        {
            Text = "Port:",
            ForeColor = Color.White,
            AutoSize = true,
            Location = new Point(14, 18),
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        };

        _numPort = new NumericUpDown
        {
            Minimum = 1024,
            Maximum = 65535,
            Value = 5000,
            Location = new Point(62, 15),
            Width = 85
        };

        _btnStart = new Button
        {
            Text = "Sunucuyu Başlat",
            BackColor = Color.FromArgb(16, 185, 129),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Bounds = new Rectangle(162, 11, 135, 32)
        };
        _btnStart.FlatAppearance.BorderSize = 0;
        _btnStart.Click += async (_, _) => await StartServerAsync();

        _btnStop = new Button
        {
            Text = "Durdur",
            BackColor = Color.FromArgb(220, 38, 38),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Bounds = new Rectangle(306, 11, 95, 32),
            Enabled = false
        };
        _btnStop.FlatAppearance.BorderSize = 0;
        _btnStop.Click += (_, _) => StopServer();

        _btnSaveLog = new Button
        {
            Text = "Geçmişi Kaydet",
            BackColor = Color.FromArgb(59, 130, 246),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Bounds = new Rectangle(410, 11, 125, 32)
        };
        _btnSaveLog.FlatAppearance.BorderSize = 0;
        _btnSaveLog.Click += (_, _) => SaveHistory();

        _lblStatus = new Label
        {
            Text = "Durum: Kapalı",
            ForeColor = Color.LightCoral,
            AutoSize = true,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            Location = new Point(555, 18)
        };

        topBar.Controls.AddRange(new Control[] { lblPort, _numPort, _btnStart, _btnStop, _btnSaveLog, _lblStatus });

        var bottomBar = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 48,
            Padding = new Padding(10, 8, 10, 8),
            BackColor = Color.FromArgb(241, 245, 249)
        };

        _txtAnnouncement = new TextBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10),
            PlaceholderText = "Tüm istemcilere sunucu duyurusu gönder..."
        };

        _btnAnnounce = new Button
        {
            Text = "Duyuru Gönder",
            Dock = DockStyle.Right,
            Width = 130,
            BackColor = Color.FromArgb(15, 118, 110),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Enabled = false
        };
        _btnAnnounce.FlatAppearance.BorderSize = 0;
        _btnAnnounce.Click += async (_, _) => await SendAnnouncementAsync();

        bottomBar.Controls.Add(_txtAnnouncement);
        bottomBar.Controls.Add(_btnAnnounce);

        var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };

        var grpClients = new GroupBox
        {
            Text = "Bağlı İstemciler (0)",
            Dock = DockStyle.Right,
            Width = 285,
            Padding = new Padding(8)
        };
        _lstClients = new ListBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Consolas", 9)
        };
        grpClients.Controls.Add(_lstClients);

        var grpLogs = new GroupBox
        {
            Text = "Sunucu Mesaj ve Olay Günlüğü",
            Dock = DockStyle.Fill,
            Padding = new Padding(8)
        };
        _rtbMessages = new RichTextBox
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            Font = new Font("Consolas", 9.5f),
            BackColor = Color.White
        };
        grpLogs.Controls.Add(_rtbMessages);

        body.Controls.Add(grpLogs);
        body.Controls.Add(grpClients);

        Controls.Add(body);
        Controls.Add(bottomBar);
        Controls.Add(topBar);
    }

    private void BindEvents()
    {
        _server.MessageLogged += msg => RunOnUi(() =>
        {
            _rtbMessages.AppendText(msg.ToDisplayLine() + Environment.NewLine);
            _rtbMessages.ScrollToCaret();
        });

        _server.ClientListChanged += clients => RunOnUi(() =>
        {
            _lstClients.Items.Clear();
            foreach (ConnectedClientInfo client in clients)
            {
                _lstClients.Items.Add(client.ToString());
            }

            if (_lstClients.Parent is GroupBox grp)
            {
                grp.Text = $"Bağlı İstemciler ({clients.Count})";
            }
        });

        _server.ErrorOccurred += err => RunOnUi(() =>
        {
            MessageBox.Show(err, "Sunucu Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        });
    }

    private async Task StartServerAsync()
    {
        int port = (int)_numPort.Value;
        await _server.StartAsync(port);
        if (_server.IsRunning)
        {
            _btnStart.Enabled = false;
            _numPort.Enabled = false;
            _btnStop.Enabled = true;
            _btnAnnounce.Enabled = true;
            _lblStatus.Text = $"Durum: Aktif (Port {port})";
            _lblStatus.ForeColor = Color.LightGreen;
        }
    }

    private void StopServer()
    {
        _server.Stop();
        _btnStart.Enabled = true;
        _numPort.Enabled = true;
        _btnStop.Enabled = false;
        _btnAnnounce.Enabled = false;
        _lblStatus.Text = "Durum: Kapalı";
        _lblStatus.ForeColor = Color.LightCoral;
    }

    private async Task SendAnnouncementAsync()
    {
        if (string.IsNullOrWhiteSpace(_txtAnnouncement.Text))
        {
            return;
        }

        await _server.BroadcastAnnouncementAsync(_txtAnnouncement.Text);
        _txtAnnouncement.Clear();
    }

    private void SaveHistory()
    {
        if (string.IsNullOrWhiteSpace(_rtbMessages.Text))
        {
            MessageBox.Show("Kaydedilecek mesaj geçmişi yok.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Filter = "Metin Dosyası (*.txt)|*.txt",
            FileName = $"server_chat_log_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
        };

        if (dialog.ShowDialog() == DialogResult.OK)
        {
            try
            {
                File.WriteAllText(dialog.FileName, _rtbMessages.Text, Encoding.UTF8);
                MessageBox.Show("Sunucu geçmişi kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kaydetme hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
        _server.Dispose();
        base.OnFormClosing(e);
    }
}
