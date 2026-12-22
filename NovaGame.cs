using System;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

using CmlLib.Core;
using CmlLib.Core.Auth;
using CmlLib.Core.Process;

public sealed class NovaGame
{
    private readonly MinecraftEngine engine;

    private static readonly HttpClient client =
        new HttpClient();

    public NovaGame()
    {
        engine = new MinecraftEngine();

        Directory.CreateDirectory(
            Path.Combine(engine.Root, "Logs")
        );
    }

    public async Task<string> InstallFabricAsync(
        string minecraft,
        IProgress<string> progress)
    {
        progress?.Report(
            "Получение информации о Fabric..."
        );

        string fabric =
            await engine.GetFabricVersionAsync(minecraft);

        if (!Regex.IsMatch(
            fabric,
            @"^[0-9A-Za-z.+_-]+$"))
        {
            throw new Exception(
                "Некорректная версия Fabric."
            );
        }

        string url =
            "https://meta.fabricmc.net/v2/versions/loader/" +
            minecraft + "/" + fabric + "/profile/json";

        progress?.Report(
            "Загрузка Fabric Loader " + fabric
        );

        string json =
            await client.GetStringAsync(url);

        using JsonDocument document =
            JsonDocument.Parse(json);

        string id = document.RootElement
            .GetProperty("id").GetString();

        string parent = document.RootElement
            .GetProperty("inheritsFrom").GetString();

        if (string.IsNullOrEmpty(id) ||
            !Regex.IsMatch(
                id,
                @"^fabric-loader-[A-Za-z0-9._+-]+$"
            ))
        {
            throw new Exception(
                "Получен некорректный профиль Fabric."
            );
        }

        if (parent != minecraft)
        {
            throw new Exception(
                "Профиль Fabric несовместим с Minecraft."
            );
        }

        string folder = Path.Combine(
            engine.GameDirectory,
            "versions",
            id
        );

        Directory.CreateDirectory(folder);

        await File.WriteAllTextAsync(
            Path.Combine(folder, id + ".json"),
            json
        );

        Directory.CreateDirectory(
            Path.Combine(engine.GameDirectory,"mods")
        );

        progress?.Report(
            "Профиль Fabric загружен"
        );

        return id;
    }

    public async Task<System.Diagnostics.Process>
        StartDemoAsync(
            string version,
            string loader,
            int memory,
            IProgress<string> progress)
    {
        if (loader != "Vanilla" &&
            loader != "Fabric")
        {
            throw new Exception(
                "Доступны только Vanilla и Fabric."
            );
        }

        if (memory < 1024 || memory > 12288)
        {
            throw new Exception(
                "Недопустимое количество памяти."
            );
        }

        progress?.Report(
            "Проверка файлов Minecraft..."
        );

        await engine.InstallVanillaAsync(
            version,
            progress
        );

        string launchVersion = version;

        if (loader == "Fabric")
        {
            launchVersion =
                await InstallFabricAsync(
                    version,
                    progress
                );
        }

        progress?.Report(
            "Подготовка среды Java..."
        );

        var path = new MinecraftPath(
            engine.GameDirectory
        );

        var launcher = new MinecraftLauncher(path);

        await launcher.InstallAsync(launchVersion);

        progress?.Report(
            "Создание игрового процесса..."
        );

        var options = new MLaunchOption
        {
            MaximumRamMb = memory,
            MinimumRamMb = 1024,

            Session =
                MSession.CreateOfflineSession("Player")
        };

        var process =
            await launcher.CreateProcessAsync(
                launchVersion,
                options
            );

        if (process.StartInfo.ArgumentList.Count > 0)
        {
            process.StartInfo.ArgumentList.Add("--demo");
        }
        else
        {
            process.StartInfo.Arguments += " --demo";
        }

        process.StartInfo.UseShellExecute = false;

        process.StartInfo.RedirectStandardOutput = true;

        process.StartInfo.RedirectStandardError = true;

        process.StartInfo.CreateNoWindow = true;

        string logFile = Path.Combine(
            engine.Root,
            "Logs",
            "minecraft.log"
        );

        File.WriteAllText(
            logFile,
            "NOVA RED 4.1\n" +
            "Minecraft: " + version +
            "\nLoader: " + loader +
            "\nMemory: " + memory +
            "\nMode: Demo\n\n"
        );

        object logLock = new object();

        void WriteLog(string line)
        {
            if (string.IsNullOrEmpty(line))
                return;

            try
            {
                lock (logLock)
                {
                    File.AppendAllText(
                        logFile,
                        line + Environment.NewLine
                    );
                }
            }
            catch
            {
            }
        }

        process.OutputDataReceived +=
            (sender, e) => WriteLog(e.Data);

        process.ErrorDataReceived +=
            (sender, e) => WriteLog(e.Data);

        progress?.Report(
            "Запуск Minecraft..."
        );

        if (!process.Start())
        {
            throw new Exception(
                "Не удалось запустить Java."
            );
        }

        process.BeginOutputReadLine();
        process.BeginErrorReadLine();

        return process;
    }
}
