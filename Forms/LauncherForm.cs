namespace YMH219_ChatApp.Forms;

public class LauncherForm : Form
{
    public LauncherForm()
    {
        Text = "YMH 219 - TCP İstemci-Sunucu Chat Uygulaması";
        ClientSize = new Size(460, 260);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(248, 250, 252);

        var lblTitle = new Label
        {
            Text = "TCP/IP Chat Uygulaması",
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            ForeColor = Color.FromArgb(15, 23, 42),
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleCenter,
            Bounds = new Rectangle(20, 22, 420, 36)
        };

        var lblDesc = new Label
        {
            Text = "Önce bir Sunucu penceresi başlatın, ardından aynı bilgisayarda veya yerel ağda bir veya daha fazla İstemci penceresi açarak mesajlaşın.",
            Font = new Font("Segoe UI", 9.5f),
            ForeColor = Color.FromArgb(71, 85, 105),
            TextAlign = ContentAlignment.MiddleCenter,
            Bounds = new Rectangle(30, 66, 400, 50)
        };

        var btnServer = new Button
        {
            Text = "Sunucu Penceresi Aç (Server)",
            BackColor = Color.FromArgb(15, 118, 110),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            Bounds = new Rectangle(55, 132, 350, 42)
        };
        btnServer.FlatAppearance.BorderSize = 0;
        btnServer.Click += (_, _) =>
        {
            var serverForm = new ServerForm();
            serverForm.Show();
        };

        var btnClient = new Button
        {
            Text = "İstemci Penceresi Aç (Client)",
            BackColor = Color.FromArgb(37, 99, 235),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            Bounds = new Rectangle(55, 186, 350, 42)
        };
        btnClient.FlatAppearance.BorderSize = 0;
        btnClient.Click += (_, _) =>
        {
            var clientForm = new ClientForm();
            clientForm.Show();
        };

        Controls.AddRange(new Control[] { lblTitle, lblDesc, btnServer, btnClient });
    }
}
