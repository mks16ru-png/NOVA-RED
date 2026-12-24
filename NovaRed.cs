using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Diagnostics;
using System.Windows.Forms;

public class NovaRed : Form
{
    Color red = Color.FromArgb(255,24,56);
    Color black = Color.FromArgb(9,9,9);
    Color panel = Color.FromArgb(16,16,16);
    Color gray = Color.FromArgb(145,145,145);

    string root = Path.Combine(
        Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData),
        "NOVA-RED"
    );

    TextBox username;
    ComboBox versions;
    ComboBox loaders;
    TrackBar ram;
    Label ramLabel;
    Label status;

    Random random = new Random();

    float[] px = new float[95];
    float[] py = new float[95];
    float[] speed = new float[95];

    Timer timer = new Timer();

    bool dragging = false;
    Point dragStart;

    public NovaRed()
    {
        Directory.CreateDirectory(root);

        Text = "NOVA RED EDITION 4.1";

        ClientSize = new Size(1000,630);

        StartPosition = FormStartPosition.CenterScreen;

        FormBorderStyle = FormBorderStyle.None;

        BackColor = black;

        DoubleBuffered = true;

        for (int i=0;i<px.Length;i++)
        {
            px[i] = random.Next(210,1000);
            py[i] = random.Next(0,630);

            speed[i] =
                0.25f + (float)random.NextDouble();
        }

        timer.Interval = 30;

        timer.Tick += delegate
        {
            for (int i=0;i<py.Length;i++)
            {
                py[i] -= speed[i];

                if (py[i] < 0)
                {
                    py[i] = 630;
                    px[i] = random.Next(210,1000);
                }
            }

            Invalidate();
        };

        timer.Start();

        MouseDown += delegate(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && e.Y < 70)
            {
                dragging = true;
                dragStart = e.Location;
            }
        };

        MouseMove += delegate(object sender, MouseEventArgs e)
        {
            if (dragging)
            {
                Left += e.X - dragStart.X;
                Top += e.Y - dragStart.Y;
            }
        };

        MouseUp += delegate
        {
            dragging = false;
        };

        CreateUI();

        LoadProfile();

        FormClosing += delegate
        {
            SaveProfile();
        };
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        Graphics g = e.Graphics;

        g.SmoothingMode = SmoothingMode.AntiAlias;

        using (LinearGradientBrush bg =
            new LinearGradientBrush(
                ClientRectangle,
                Color.FromArgb(8,8,8),
                Color.FromArgb(33,5,10),
                35f))
        {
            g.FillRectangle(bg,ClientRectangle);
        }

        for (int i=0;i<px.Length;i++)
        {
            int alpha = 40 + (i*13)%150;

            using (SolidBrush b = new SolidBrush(
                Color.FromArgb(alpha,255,25,50)))
            {
                float size = i%5==0 ? 3.5f : 1.8f;

                g.FillEllipse(
                    b,px[i],py[i],size,size
                );
            }
        }

        using (SolidBrush b = new SolidBrush(panel))
        {
            g.FillRectangle(b,0,0,210,630);
        }

        using (Pen p = new Pen(
            Color.FromArgb(55,20,25)))
        {
            g.DrawLine(p,210,0,210,630);
        }

        using (Pen p = new Pen(red,2))
        {
            g.DrawRectangle(
                p,1,1,ClientSize.Width-3,
                ClientSize.Height-3
            );
        }

        using (SolidBrush b = new SolidBrush(red))
        {
            g.FillRectangle(b,2,145,4,48);
        }
    }

    Label TXT(
        string text,
        int x,int y,int w,int h,
        float size,Color color,bool bold)
    {
        Label l = new Label();

        l.Text = text;

        l.Location = new Point(x,y);
        l.Size = new Size(w,h);

        l.Font = new Font(
            "Segoe UI",size,
            bold ? FontStyle.Bold : FontStyle.Regular
        );

        l.ForeColor = color;
        l.BackColor = Color.Transparent;

        l.TextAlign = ContentAlignment.MiddleLeft;

        Controls.Add(l);

        return l;
    }

    Button BTN(
        string text,
        int x,int y,int w,int h,
        Color color)
    {
        Button b = new Button();

        b.Text = text;

        b.Location = new Point(x,y);
        b.Size = new Size(w,h);

        b.Font = new Font(
            "Segoe UI",11,FontStyle.Bold
        );

        b.ForeColor = Color.White;
        b.BackColor = color;

        b.FlatStyle = FlatStyle.Flat;

        b.FlatAppearance.BorderSize = 0;

        b.FlatAppearance.MouseOverBackColor =
            Color.FromArgb(220,15,42);

        b.FlatAppearance.MouseDownBackColor =
            Color.FromArgb(155,0,26);

        b.Cursor = Cursors.Hand;

        Controls.Add(b);

        return b;
    }

    ComboBox BOX(int x,int y,int w)
    {
        ComboBox c = new ComboBox();

        c.Location = new Point(x,y);

        c.Size = new Size(w,40);

        c.Font = new Font("Segoe UI",12);

        c.BackColor = Color.FromArgb(28,28,28);

        c.ForeColor = Color.White;

        c.FlatStyle = FlatStyle.Flat;

        c.DropDownStyle =
            ComboBoxStyle.DropDownList;

        Controls.Add(c);

        return c;
    }

    void CreateUI()
    {
        TXT("NOVA",30,22,170,60,30,red,true);

        TXT(
            "RED EDITION",
            33,75,160,25,9,gray,true
        );

        Button home = BTN(
            "Главная",
            15,145,180,48,
            Color.FromArgb(48,13,19)
        );

        home.Click += delegate
        {
            username.Focus();
            status.Text = "Главная страница";
        };

        Button profile = BTN(
            "Профиль",
            15,205,180,48,panel
        );

        profile.Click += delegate
        {
            username.Focus();
            username.SelectAll();

            status.Text = "Редактирование профиля";
        };

        Button mods = BTN(
            "Папка модов",
            15,265,180,48,panel
        );

        mods.Click += delegate
        {
            string path = Path.Combine(
             root,"Minecraft","mods"
            );

            Directory.CreateDirectory(path);

            Process.Start(
                "explorer.exe",
                "\"" + path + "\""
            );
        };

        Button settings = BTN(
            "Настройки",
            15,325,180,48,panel
        );

        settings.Click += delegate
        {
            ram.Focus();

            status.Text =
                "Настройте память и сохраните профиль";
        };

        Button folder = BTN(
            "Папка NOVA",
            15,385,180,48,panel
        );

        folder.Click += delegate
        {
            Process.Start(
                "explorer.exe",
                "\"" + root + "\""
            );
        };

        TXT(
            "NOVA 4.1",
            37,565,160,30,10,gray,true
        );

        Button close = BTN(
            "X",950,10,40,35,
            Color.FromArgb(30,14,16)
        );

        close.Click += delegate
        {
            Close();
        };

        Button minimize = BTN(
            "-",905,10,40,35,
            Color.FromArgb(30,14,16)
        );

        minimize.Click += delegate
        {
            WindowState = FormWindowState.Minimized;
        };

        Label logo = TXT(
            "N O V A",
            280,35,650,90,
            48,Color.White,true
        );

        logo.TextAlign =
            ContentAlignment.MiddleCenter;

        Label sub = TXT(
            "R E D   E D I T I O N",
            280,120,650,30,
            11,red,true
        );

        sub.TextAlign =
            ContentAlignment.MiddleCenter;

        TXT(
            "Локальный профиль",
            380,166,450,28,
            11,Color.White,true
        );

        username = new TextBox();

        username.Location = new Point(380,199);

        username.Size = new Size(450,36);

        username.Font = new Font("Segoe UI",15);

        username.BackColor =
            Color.FromArgb(28,28,28);

        username.ForeColor = Color.White;

        username.BorderStyle =
            BorderStyle.FixedSingle;

        username.MaxLength = 16;

        username.Text = "Player";

        Controls.Add(username);

        TXT(
            "Версия Minecraft",
            380,247,220,25,
            10,gray,true
        );

        TXT(
            "Загрузчик",
            615,247,210,25,
            10,gray,true
        );

        versions = BOX(380,275,215);

        versions.Items.AddRange(new object[] {
            "1.21.4",
            "1.21.1",
            "1.21",
            "1.20.6",
            "1.20.4",
            "1.20.1",
            "1.19.4",
            "1.18.2",
            "1.17.1",
            "1.16.5",
            "1.12.2",
            "1.8.9"
        });

        versions.SelectedIndex = 1;

        loaders = BOX(615,275,215);

        loaders.Items.AddRange(new object[] {
            "Fabric",
            "Vanilla",
            "Forge",
            "NeoForge"
        });

        loaders.SelectedIndex = 0;

        TXT(
            "Оперативная память",
            380,326,270,30,
            11,Color.White,true
        );

        ramLabel = TXT(
            "4096 MB",
            680,326,150,30,
            12,red,true
        );

        ramLabel.TextAlign =
            ContentAlignment.MiddleRight;

        ram = new TrackBar();

        ram.Minimum = 2;

        ram.Maximum = 24;

        ram.Value = 8;

        ram.TickFrequency = 2;

        ram.Location = new Point(375,365);

        ram.Size = new Size(460,45);

        ram.BackColor =
            Color.FromArgb(25,12,15);

        ram.ValueChanged += delegate
        {
            ramLabel.Text =
                (ram.Value*512) + " MB";
        };

        Controls.Add(ram);

        Button play = BTN(
    	"ИГРАТЬ — ДЕМО",
    380,420,450,62,red
);

play.Font = new Font(
    "Segoe UI",18,FontStyle.Bold
);

play.Click += delegate
{
    SaveProfile();
    LaunchMinecraft();
};

Button save = BTN(
    "Сохранить профиль",
    380,495,218,42,
    Color.FromArgb(35,23,26)
);

save.Click += delegate
{
    SaveProfile();
};

Button install = BTN(
    "Папка Minecraft",
    612,495,218,42,
    Color.FromArgb(35,23,26)
);

install.Click += delegate
{
    string path = Path.Combine(
        root,"Minecraft"
    );

    Directory.CreateDirectory(path);

    Process.Start(
        "explorer.exe",
        "\"" + path + "\""
    );
};
Button updates = BTN(
    "Обновления",
    15,445,180,48,
    panel
);

updates.Click += async delegate
{
    await NovaUpdater.CheckAsync(true);
};

Button serverButton = BTN(
    "Серверы",
    15,505,180,48,
    panel
);

serverButton.Click += delegate
{
    using var window = new NovaServers(root);

    window.ShowDialog(this);
};

Shown += async delegate
{
    await NovaUpdater.CheckAsync(false);
};
    status.Text = "NOVA 3.0 — папка обновлений";
};
status = TXT(
            "Система готова",
            280,550,650,40,
            10,gray,false
        );

        status.TextAlign =
            ContentAlignment.MiddleCenter;
    }

    void OpenStore()
{
    try
    {
        Process.Start(
            "ms-windows-store://pdp/?ProductId=9PGW18NPBZV5"
        );
    }
    catch (Exception ex)
    {
        MessageBox.Show(
            ex.Message,
            "Microsoft Store"
        );
    }
}

bool installing = false;

async void LaunchMinecraft()
{
    if (installing)
        return;

    string version = versions.Text;
    string loader = loaders.Text;

    int memory = ram.Value * 512;

    if (loader != "Vanilla" &&
        loader != "Fabric")
    {
        MessageBox.Show(
            "Пока доступны Vanilla и Fabric.",
            "NOVA RED 4.1"
        );

        return;
    }

    installing = true;

    versions.Enabled = false;
    loaders.Enabled = false;
    ram.Enabled = false;

    try
    {
        status.ForeColor = Color.White;

        status.Text =
            "Подготовка Minecraft " + version;

        var game = new NovaGame();

        var progress = new Progress<string>(
            message =>
            {
                if (!IsDisposed && installing)
                {
                    status.Text = message;
                }
            }
        );

        using var process =
            await game.StartDemoAsync(
                version,
                loader,
                memory,
                progress
            );

        status.ForeColor = Color.LightGreen;

        status.Text = "Игровой процесс запущен";

        WindowState =
            FormWindowState.Minimized;

        await process.WaitForExitAsync();

        if (IsDisposed)
            return;

        WindowState =
            FormWindowState.Normal;

        Activate();

        if (process.ExitCode == 0)
        {
            status.Text = "Игра закрыта";

            status.ForeColor =
                Color.LightGreen;
        }
        else
        {
            status.ForeColor =
                Color.OrangeRed;

            status.Text =
                "Код завершения: " +
                process.ExitCode;

            MessageBox.Show(
                "Minecraft завершился с ошибкой.\n\n" +
                "Код: " + process.ExitCode +
                "\n\nЖурнал находится здесь:\n" +
                Path.Combine(
                    root,"Logs","minecraft.log"
                ),
                "NOVA RED 4.1",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }
    }
    catch (Exception ex)
    {
        if (!IsDisposed)
        {
            WindowState =
                FormWindowState.Normal;

            status.ForeColor =
                Color.OrangeRed;

            status.Text = "Ошибка запуска";
        }

        try
        {
            Directory.CreateDirectory(
                Path.Combine(root,"Logs")
            );

            File.WriteAllText(
                Path.Combine(
                    root,"Logs","error.txt"
                ),
                ex.ToString()
            );
        }
        catch
        {
        }

        MessageBox.Show(
            ex.Message,
            "NOVA RED — Ошибка запуска",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error
        );
    }
    finally
    {
        installing = false;

        if (!IsDisposed)
        {
            versions.Enabled = true;
            loaders.Enabled = true;
            ram.Enabled = true;
        }
    }
}
void SaveProfile()
    {
        try
        {
            File.WriteAllLines(
                Path.Combine(root,"profile.txt"),
                new string[] {
                    username.Text.Trim(),
                    versions.Text,
                    loaders.Text,
                    ram.Value.ToString()
                }
            );

            status.Text = "Профиль успешно сохранён";
            status.ForeColor = Color.LightGreen;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    void LoadProfile()
    {
        try
        {
            string file =
                Path.Combine(root,"profile.txt");

            if (!File.Exists(file))
                return;

            string[] data =
                File.ReadAllLines(file);

            if (data.Length < 4)
                return;

            username.Text = data[0];

            if (versions.Items.Contains(data[1]))
                versions.SelectedItem = data[1];

            if (loaders.Items.Contains(data[2]))
                loaders.SelectedItem = data[2];

            int value;

            if (int.TryParse(data[3],out value))
            {
                ram.Value = Math.Max(
                    ram.Minimum,
                    Math.Min(ram.Maximum,value)
                );
            }

            status.Text = "Профиль загружен";
        }
        catch (Exception ex)
        {
            status.Text = ex.Message;
        }
    }

    [STAThread]
    public static void Main()
    {
        Application.EnableVisualStyles();

        Application.SetCompatibleTextRenderingDefault(
            false
        );

        Application.Run(new NovaRed());
    }
}
