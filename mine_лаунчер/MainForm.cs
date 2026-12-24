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
        using var scare = new Form
        {
            Text = "Minecraft event",
            StartPosition = FormStartPosition.CenterScreen,
            WindowState = FormWindowState.Maximized,
            FormBorderStyle = FormBorderStyle.None,
            BackColor = Color.FromArgb(12, 0, 3),
            ForeColor = Color.White,
            TopMost = true,
            KeyPreview = true
        };

        var title = new Label
        {
            Dock = DockStyle.Top,
            Height = 70,
            Text = "MINECRAFT  //  EMERGENCY EVENT",
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Consolas", 22, FontStyle.Bold),
            ForeColor = Color.FromArgb(255, 95, 75),
            BackColor = Color.FromArgb(30, 0, 5)
        };
        scare.Controls.Add(title);

        var warning = new Label
        {
            Dock = DockStyle.Fill,
            Text = "⚠\n\nКРИПЕР ОБНАРУЖЕН\n\nОН СОВСЕМ РЯДОМ...\n\n67%  //  НЕ ОБОРАЧИВАЙСЯ",
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 34, FontStyle.Bold),
            ForeColor = Color.FromArgb(255, 70, 55),
            BackColor = Color.Transparent
        };
        scare.Controls.Add(warning);

        var hint = new Label
        {
            Dock = DockStyle.Bottom,
            Height = 76,
            Text = "ИГРОВОЙ РОЗЫГРЫШ • Esc — закрыть немедленно",
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            ForeColor = Color.Gainsboro,
            BackColor = Color.FromArgb(30, 0, 5)
        };
        scare.Controls.Add(hint);

        var errorsPanel = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            BackColor = Color.FromArgb(25, 0, 5),
            Size = new Size(390, 300),
            Location = new Point(24, 95),
            Padding = new Padding(8)
        };
        scare.Controls.Add(errorsPanel);
        errorsPanel.BringToFront();

        string[] errorNames =
        {
            "Creeper proximity overflow", "Chunk not found", "Diamond.exe stopped responding",
            "Piglin protocol mismatch", "Inventory checksum failed", "Block 67 exception",
            "Unexpected potato detected", "Nether gateway timeout", "Steve.exe needs a snack",
            "Suspicious penguin activity"
        };

        var errorTimer = new System.Windows.Forms.Timer { Interval = 420 };
        var countdown = new System.Windows.Forms.Timer { Interval = 1000 };
        var pulse = new System.Windows.Forms.Timer { Interval = 900 };
        var secondsLeft = 20;
        var errorCount = 0;
        var pulseOn = false;

        void AddFakeError()
        {
            errorCount++;
            var name = errorNames[(errorCount - 1) % errorNames.Length];
            var item = new Panel
            {
                Width = 350,
                Height = 48,
                BackColor = Color.FromArgb(65, 8, 12),
                Margin = new Padding(2, 2, 2, 5)
            };
            var text = new Label
            {
                Dock = DockStyle.Fill,
                Text = $"✖  SYSTEM ERROR #{errorCount:00}  •  0x067\n{name}",
                ForeColor = Color.FromArgb(255, 190, 180),
                Font = new Font("Consolas", 9, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(7, 0, 0, 0)
            };
            item.Controls.Add(text);
            errorsPanel.Controls.Add(item);
            hint.Text = $"ОБУЧАЮЩАЯ ИМИТАЦИЯ: {errorCount}/30 • Esc — закрыть";
            if (errorCount >= 30) errorTimer.Stop();
        }

        errorTimer.Tick += (_, _) => AddFakeError();
        pulse.Tick += (_, _) =>
        {
            pulseOn = !pulseOn;
            scare.BackColor = pulseOn
                ? Color.FromArgb(25, 0, 5)
                : Color.FromArgb(12, 0, 3);
            warning.ForeColor = pulseOn
                ? Color.FromArgb(255, 105, 75)
                : Color.FromArgb(220, 45, 45);
        };

        countdown.Tick += (_, _) =>
        {
            secondsLeft--;
            if (secondsLeft <= 0)
            {
                countdown.Stop();
                errorTimer.Stop();
                pulse.Stop();
                scare.Close();
            }
            else
            {
                hint.Text = $"ШУТОЧНЫЕ ОШИБКИ: {errorCount}/30  •  РАСКРЫТИЕ ЧЕРЕЗ {secondsLeft} СЕК.  •  Esc — закрыть";
            }
        };

        scare.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Escape)
            {
                countdown.Stop();
                errorTimer.Stop();
                pulse.Stop();
                scare.Close();
            }
        };
        scare.Shown += (_, _) =>
        {
            SystemSounds.Hand.Play();
            pulse.Start();
            errorTimer.Start();
            countdown.Start();
        };
        scare.FormClosed += (_, _) =>
        {
            countdown.Dispose();
            errorTimer.Dispose();
            pulse.Dispose();
        };
        scare.ShowDialog(this);

        ShowCatWindow();

        status.Text = "Розыгрыш завершён. Компьютер в безопасности! 🐧";
        launch.Text = "✓  ГОТОВО";
        launch.Enabled = true;
        launch.Click += (_, _) => Close();
    }

    private void ShowCatWindow()
    {
        using var catWindow = new Form
        {
            Text = "mine_лаунчер — режим успокоения",
            StartPosition = FormStartPosition.CenterScreen,
            ClientSize = new Size(520, 560),
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            BackColor = Color.FromArgb(20, 29, 37),
            ForeColor = Color.White,
            TopMost = true,
            Font = new Font("Segoe UI", 10)
        };

        var title = new Label
        {
            Text = "ПОПАЛСЯ! 😹  ВОТ ТЕБЕ КОТИК",
            Location = new Point(15, 16),
            Size = new Size(490, 38),
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 17, FontStyle.Bold),
            ForeColor = Color.FromArgb(255, 205, 120)
        };
        catWindow.Controls.Add(title);

        var picture = new PictureBox
        {
            Location = new Point(25, 65),
            Size = new Size(470, 405),
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = Color.FromArgb(34, 45, 54)
        };

        var catPath = Path.Combine(AppContext.BaseDirectory, "cat.jpg");
        if (File.Exists(catPath))
        {
            try
            {
                using var source = Image.FromFile(catPath);
                picture.Image = new Bitmap(source);
            }
            catch
            {
                picture.Visible = false;
            }
        }
        else
        {
            picture.Visible = false;
        }

        catWindow.Controls.Add(picture);

        if (!picture.Visible)
        {
            var fallback = new Label
            {
                Text = "🐱",
                Location = new Point(25, 65),
                Size = new Size(470, 405),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI Emoji", 150),
                BackColor = Color.FromArgb(34, 45, 54)
            };
            catWindow.Controls.Add(fallback);
        }

        var caption = new Label
        {
            Text = "Уровень опасности: 0%     Уровень милоты: 67%",
            Location = new Point(15, 478),
            Size = new Size(490, 28),
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.Gainsboro
        };
        catWindow.Controls.Add(caption);

        var pet = new Button
        {
            Text = "Погладить котика 🐾",
            Location = new Point(145, 515),
            Size = new Size(230, 36),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(75, 160, 83),
            ForeColor = Color.White,
            Cursor = Cursors.Hand
        };
        pet.Click += (_, _) => catWindow.Close();
        catWindow.Controls.Add(pet);
        catWindow.AcceptButton = pet;

        catWindow.FormClosed += (_, _) => picture.Image?.Dispose();
        catWindow.ShowDialog(this);
    }
}
