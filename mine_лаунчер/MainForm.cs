using System.Drawing.Drawing2D;
using System.Media;

namespace MineLauncherPrank;

public sealed class MainForm : Form
{
    private readonly Label status = new();
    private readonly Label percent = new();
    private readonly ProgressBar progress = new();
    private readonly Button launch = new();
    private readonly System.Windows.Forms.Timer timer = new();
    private int value;
    private bool revealed;

    public MainForm()
    {
        Text = "mine_лаунчер";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(620, 390);
        MinimumSize = new Size(620, 390);
        MaximumSize = new Size(620, 390);
        BackColor = Color.FromArgb(14, 20, 27);
        ForeColor = Color.White;
        Font = new Font("Segoe UI", 10);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        var header = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.FromArgb(25, 36, 45) };
        var logo = new Label
        {
            Text = "▰  mine_лаунчер",
            AutoSize = true,
            Location = new Point(22, 15),
            Font = new Font("Segoe UI Semibold", 17, FontStyle.Bold),
            ForeColor = Color.FromArgb(115, 220, 125)
        };
        header.Controls.Add(logo);
        Controls.Add(header);

        var subtitle = new Label
        {
            Text = "Minecraft Java Edition  •  Игровой центр",
            AutoSize = true,
            Location = new Point(25, 88),
            ForeColor = Color.Silver,
            Font = new Font("Segoe UI", 10)
        };
        Controls.Add(subtitle);

        var panel = new Panel
        {
            Location = new Point(25, 125),
            Size = new Size(570, 190),
            BackColor = Color.FromArgb(23, 32, 41)
        };
        Controls.Add(panel);

        var version = new Label
        {
            Text = "ГОТОВ К ЗАПУСКУ",
            Location = new Point(22, 18),
            AutoSize = true,
            ForeColor = Color.FromArgb(115, 220, 125),
            Font = new Font("Segoe UI Semibold", 10, FontStyle.Bold)
        };
        panel.Controls.Add(version);

        status.Text = "Выбери профиль и нажми «Играть».";
        status.Location = new Point(22, 58);
        status.Size = new Size(520, 28);
        status.ForeColor = Color.Gainsboro;
        panel.Controls.Add(status);

        progress.Location = new Point(22, 101);
        progress.Size = new Size(520, 18);
        progress.Maximum = 100;
        progress.Style = ProgressBarStyle.Continuous;
        panel.Controls.Add(progress);

        percent.Text = "0%";
        percent.Location = new Point(22, 126);
        percent.AutoSize = true;
        percent.ForeColor = Color.Silver;
        panel.Controls.Add(percent);

        launch.Text = "▶  ИГРАТЬ";
        launch.Location = new Point(25, 330);
        launch.Size = new Size(180, 42);
        launch.FlatStyle = FlatStyle.Flat;
        launch.FlatAppearance.BorderSize = 0;
        launch.BackColor = Color.FromArgb(75, 160, 83);
        launch.ForeColor = Color.White;
        launch.Font = new Font("Segoe UI Semibold", 11, FontStyle.Bold);
        launch.Cursor = Cursors.Hand;
        launch.Click += (_, _) => StartPrank();
        Controls.Add(launch);

        var close = new Button
        {
            Text = "Закрыть",
            Location = new Point(465, 330),
            Size = new Size(130, 42),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(44, 55, 65),
            ForeColor = Color.White,
            Cursor = Cursors.Hand
        };
        close.Click += (_, _) => Close();
        Controls.Add(close);

        timer.Interval = 65;
        timer.Tick += OnTick;
        AcceptButton = launch;
        CancelButton = close;
    }

    private void StartPrank()
    {
        if (timer.Enabled || revealed) return;
        value = 0;
        progress.Value = 0;
        percent.Text = "0%";
        status.Text = "Подготовка игрового профиля...";
        launch.Enabled = false;
        timer.Start();
    }

    private void OnTick(object? sender, EventArgs e)
    {
        value = Math.Min(67, value + Random.Shared.Next(1, 4));
        progress.Value = value;
        percent.Text = $"{value}%";

        status.Text = value switch
        {
            < 20 => "Проверка настроек запуска...",
            < 40 => "Загрузка игровых компонентов...",
            < 60 => "Подключение к кубическому миру...",
            _ => "Обнаружено подозрительно много пингвинов..."
        };

        if (value < 67) return;

        timer.Stop();
        revealed = true;
        status.Text = "ОШИБКА 67: найдено слишком много пингвинов 🐧";
        ShowMinecraftScare();
    }

    private void ShowMinecraftScare()
    {
        SystemSounds.Hand.Play();

        using var scare = new Form
        {
            Text = "Minecraft event",
            StartPosition = FormStartPosition.CenterScreen,
            ClientSize = new Size(520, 250),
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            BackColor = Color.FromArgb(35, 8, 12),
            ForeColor = Color.White,
            TopMost = true
        };

        var warning = new Label
        {
            Dock = DockStyle.Fill,
            Text = "⚠  КРИПЕР ОБНАРУЖЕН!\n\nОН УЖЕ РЯДОМ...\n\n(это игровой розыгрыш)",
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 21, FontStyle.Bold),
            ForeColor = Color.OrangeRed
        };
        scare.Controls.Add(warning);

        var revealTimer = new System.Windows.Forms.Timer { Interval = 1800 };
        revealTimer.Tick += (_, _) =>
        {
            revealTimer.Stop();
            scare.Close();
        };
        scare.Shown += (_, _) => revealTimer.Start();
        scare.FormClosed += (_, _) => revealTimer.Dispose();
        scare.ShowDialog(this);

        MessageBox.Show(
            "ПОПАЛСЯ! 😄\n\nЭто просто шуточный Minecraft-скример с КРИПЕРОМ.\nНикаких вирусов, проверок или изменений компьютера нет.\nВсё безопасно — можно выдохнуть!",
            "mine_лаунчер — розыгрыш",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);

        status.Text = "Розыгрыш завершён. Компьютер в безопасности! 🐧";
        launch.Text = "✓  ГОТОВО";
        launch.Enabled = true;
        launch.Click += (_, _) => Close();
    }
}
