using System;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using CmlLib.Core;

public sealed class MinecraftEngine
{
    private static readonly HttpClient client =
        new HttpClient();

    public string Root { get; private set; }

    public string GameDirectory { get; private set; }

    public string InstancesDirectory { get; private set; }

    public MinecraftEngine()
    {
        Root = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "NOVA-RED"
        );

        GameDirectory = Path.Combine(
            Root,
            "Minecraft"
        );

        InstancesDirectory = Path.Combine(
            Root,
            "Instances"
        );

        string[] folders =
        {
            Root,
            GameDirectory,
            InstancesDirectory,
            Path.Combine(Root, "Cache"),
            Path.Combine(Root, "Logs"),
            Path.Combine(Root, "Downloads"),
            Path.Combine(Root, "Updates"),
            Path.Combine(Root, "Backups")
        };

        foreach (string folder in folders)
        {
            Directory.CreateDirectory(folder);
        }
    }

    private void ValidateVersion(string version)
    {
        if (string.IsNullOrWhiteSpace(version) ||
            !Regex.IsMatch(
                version,
                @"^\d+(\.\d+){1,3}$"))
        {
            throw new ArgumentException(
                "Некорректная версия Minecraft."
            );
        }
    }

    public string CreateInstance(
        string version,
        string loader)
    {
        ValidateVersion(version);

        if (loader != "Vanilla" &&
            loader != "Fabric" &&
            loader != "Forge" &&
            loader != "NeoForge")
        {
            throw new ArgumentException(
                "Неизвестный загрузчик."
            );
        }

        string path = Path.Combine(
            InstancesDirectory,
            version + "-" + loader
        );

        Directory.CreateDirectory(path);

        string[] folders =
        {
            "mods",
            "saves",
            "config",
            "shaderpacks",
            "resourcepacks",
            "screenshots"
        };

        foreach (string folder in folders)
        {
            Directory.CreateDirectory(
                Path.Combine(path, folder)
            );
        }

        return path;
    }

    public async Task<List<string>>
        GetMinecraftVersionsAsync()
    {
        string url =
            "https://piston-meta.mojang.com/" +
            "mc/game/version_manifest_v2.json";

        string json =
            await client.GetStringAsync(url);

        using JsonDocument document =
            JsonDocument.Parse(json);

        List<string> result =
            new List<string>();

        foreach (var item in document.RootElement
            .GetProperty("versions")
            .EnumerateArray())
        {
            string type =
                item.GetProperty("type").GetString();

            string id =
                item.GetProperty("id").GetString();

            if (type == "release" &&
                id != null &&
                Regex.IsMatch(
                    id,
                    @"^\d+(\.\d+){1,3}$"))
            {
                result.Add(id);
            }
        }

        return result;
    }

    public async Task<string>
        GetFabricVersionAsync(string version)
    {
        ValidateVersion(version);

        string url =
            "https://meta.fabricmc.net/" +
            "v2/versions/loader/" +
            version;

        string json =
            await client.GetStringAsync(url);

        using JsonDocument document =
            JsonDocument.Parse(json);

        foreach (var entry in document.RootElement
            .EnumerateArray())
        {
            var loader =
                entry.GetProperty("loader");

            if (loader.GetProperty("stable")
                .GetBoolean())
            {
                string fabric =
                    loader.GetProperty("version")
                    .GetString();

                if (!string.IsNullOrWhiteSpace(fabric))
                    return fabric;
            }
        }

        throw new Exception(
            "Совместимый Fabric не найден."
        );
    }

    public Task InstallVanillaAsync(
        string version,
        IProgress<string> progress)
    {
        ValidateVersion(version);

        string versionFolder =
            Path.Combine(
                GameDirectory,
                "versions",
                version
            );

        string jarFile =
            Path.Combine(
                versionFolder,
                version + ".jar"
            );

        string jsonFile =
            Path.Combine(
                versionFolder,
                version + ".json"
            );

        progress?.Report(
            "Проверка файлов Minecraft..."
        );

        if (!File.Exists(jarFile) ||
            !File.Exists(jsonFile))
        {
            throw new FileNotFoundException(
                "Файлы Minecraft для версии " +
                version +
                " не найдены в папке NOVA-RED."
            );
        }

        progress?.Report(
            "Файлы Minecraft уже установлены."
        );

        return Task.CompletedTask;
    }

    public async Task<string> PrepareFabricAsync(
        string version,
        IProgress<string> progress)
    {
        ValidateVersion(version);

        progress?.Report(
            "Получение версии Fabric..."
        );

        string fabric =
            await GetFabricVersionAsync(version);

        string instance =
            CreateInstance(version, "Fabric");

        var settings = new
        {
            minecraft = version,
            loader = "Fabric",
            loaderVersion = fabric
        };

        string json =
            JsonSerializer.Serialize(
                settings,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                }
            );

        await File.WriteAllTextAsync(
            Path.Combine(
                instance,
                "instance.json"
            ),
            json
        );

        Directory.CreateDirectory(
            Path.Combine(
                GameDirectory,
                "mods"
            )
        );

        progress?.Report(
            "Профиль Fabric подготовлен."
        );

        return fabric;
    }
}
