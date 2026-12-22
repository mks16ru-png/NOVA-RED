using System;
using System.Diagnostics;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

public static class NovaUpdater
{
    public const string CurrentVersion = "4.1.0";

    private static readonly HttpClient client =
        CreateClient();

    private static bool checking = false;

    private static HttpClient CreateClient()
    {
        var http = new HttpClient();

        http.DefaultRequestHeaders.UserAgent.ParseAdd(
            "NovaRedLauncher/4.1"
        );

        http.Timeout = TimeSpan.FromSeconds(15);

        return http;
    }

    public static async Task CheckAsync(bool manual)
    {
        if (checking)
            return;

        checking = true;

        try
        {
            string url =
                "https://api.github.com/repos/" +
                "mks16ru-png/NOVA-RED/releases/latest";

            using var response =
                await client.GetAsync(url);

            if ((int)response.StatusCode == 404)
            {
                if (manual)
                {
                    MessageBox.Show(
                        "Пока нет опубликованных релизов.",
                        "NOVA UPDATE"
                    );
                }

                return;
            }

            response.EnsureSuccessStatusCode();

            string json =
                await response.Content.ReadAsStringAsync();

            using var document =
                JsonDocument.Parse(json);

            string tag =
                document.RootElement
                .GetProperty("tag_name")
                .GetString();

            if (string.IsNullOrWhiteSpace(tag))
                return;

            string number =
                tag.TrimStart('v','V');

            if (!Version.TryParse(
                number,
                out Version latest))
            {
                return;
            }

            Version current =
                new Version(CurrentVersion);

            if (latest > current)
            {
                var result = MessageBox.Show(
                    "Доступно обновление NOVA RED!\n\n" +
                    "Текущая версия: " +
                    CurrentVersion +
                    "\nНовая версия: " +
                    number +
                    "\n\nОткрыть страницу загрузки?",
                    "NOVA UPDATE",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information
                );

                if (result == DialogResult.Yes)
                {
                    Process.Start(
                        new ProcessStartInfo
                        {
                            FileName =
                                "https://github.com/" +
                                "mks16ru-png/NOVA-RED/releases/latest",

                            UseShellExecute = true
                        }
                    );
                }
            }
            else if (manual)
            {
                MessageBox.Show(
                    "Установлена актуальная версия NOVA RED.",
                    "NOVA UPDATE"
                );
            }
        }
        catch (Exception ex)
        {
            if (manual)
            {
                MessageBox.Show(
                    ex.Message,
                    "Ошибка обновления"
                );
            }
        }
        finally
        {
            checking = false;
        }
    }
}
