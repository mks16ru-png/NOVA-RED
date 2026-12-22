using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;

public class NovaServers : Form
{
    readonly string file;

    readonly ListBox list = new ListBox();

    readonly TextBox address = new TextBox();

    readonly Color red =
        Color.FromArgb(255,24,56);

    public NovaServers(string root)
    {
        file = Path.Combine(root,"servers.txt");

        Text = "NOVA RED — Серверы";

        ClientSize = new Size(620,470);

        StartPosition =
            FormStartPosition.CenterParent;

        BackColor =
            Color.FromArgb(12,12,12);

        FormBorderStyle =
            FormBorderStyle.FixedDialog;

        MaximizeBox = false;

        Label title = new Label();

        title.Text = "МОИ СЕРВЕРЫ";

        title.Font = new Font(
            "Segoe UI",22,FontStyle.Bold
        );

        title.ForeColor = red;

        title.Location = new Point(25,20);

        title.Size = new Size(550,55);

        Controls.Add(title);

        address.Location = new Point(25,95);

        address.Size = new Size(400,35);

        address.Font = new Font(
            "Segoe UI",13
        );

        address.BackColor =
            Color.FromArgb(30,30,30);

        address.ForeColor = Color.White;

        address.PlaceholderText =
            "Введите адрес сервера";

        Controls.Add(address);

        list.Location = new Point(25,150);

        list.Size = new Size(570,220);

        list.Font = new Font(
            "Segoe UI",12
        );

        list.BackColor =
            Color.FromArgb(24,24,24);

        list.ForeColor = Color.White;

        Controls.Add(list);

        Button add = MakeButton(
            "Добавить",440,90,155,40
        );

        Button remove = MakeButton(
            "Удалить",25,390,155,48
        );

        Button copy = MakeButton(
            "Копировать IP",195,390,185,48
        );

        Button close = MakeButton(
            "Закрыть",395,390,200,48
        );

        if (File.Exists(file))
        {
            foreach (string line in File.ReadAllLines(file))
            {
                if (!string.IsNullOrWhiteSpace(line))
                    list.Items.Add(line);
            }
        }

        add.Click += delegate
        {
            string value = address.Text.Trim();

            if (value.Length == 0 ||
                value.Length > 255 ||
                value.Contains(" "))
            {
                MessageBox.Show(
                    "Введите корректный адрес."
                );

                return;
            }

            if (!list.Items.Contains(value))
            {
                list.Items.Add(value);
                address.Clear();

                Save();
            }
        };

        remove.Click += delegate
        {
            if (list.SelectedIndex >= 0)
            {
                list.Items.RemoveAt(
                    list.SelectedIndex
                );

                Save();
            }
        };

        copy.Click += delegate
        {
            if (list.SelectedItem != null)
            {
                Clipboard.SetText(
                    list.SelectedItem.ToString()
                );

                copy.Text = "Скопировано!";
            }
        };

        close.Click += delegate
        {
            Close();
        };
    }

    Button MakeButton(
        string text,
        int x,int y,int w,int h)
    {
        Button button = new Button();

        button.Text = text;

        button.Location = new Point(x,y);

        button.Size = new Size(w,h);

        button.Font = new Font(
            "Segoe UI",10,FontStyle.Bold
        );

        button.BackColor = red;

        button.ForeColor = Color.White;

        button.FlatStyle = FlatStyle.Flat;

        button.FlatAppearance.BorderSize = 0;

        button.Cursor = Cursors.Hand;

        Controls.Add(button);

        return button;
    }

    void Save()
    {
        try
        {
            string[] entries =
                new string[list.Items.Count];

            list.Items.CopyTo(entries,0);

            File.WriteAllLines(file,entries);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }
}
