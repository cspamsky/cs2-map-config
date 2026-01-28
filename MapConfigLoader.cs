using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Core.Attributes.Registration;
using CounterStrikeSharp.API.Modules.Commands;
using Microsoft.Extensions.Logging;
using System.IO;
using System.Linq;

namespace MapConfigLoader;

public class MapConfigLoader : BasePlugin
{
    public override string ModuleName => "Quatrix Map Config Loader";
    public override string ModuleVersion => "1.0.8";
    public override string ModuleAuthor => "cspamsky";

    public override void Load(bool hotReload)
    {
        Console.WriteLine(" ");
        Console.WriteLine(">>> [QUATRIX] EKLENTI YUKLENDI - v1.0.8 <<<");
        Logger.LogInformation("Quatrix Map Config Loader v1.0.8 aktif.");
        
        CreateConfigDirectory();

        RegisterListener<Listeners.OnMapStart>(mapName =>
        {
            Console.WriteLine($">>> [QUATRIX] Harita Degisti: {mapName}");
            ExecuteMapConfig(mapName);
        });

        if (hotReload)
        {
            ExecuteMapConfig(Server.MapName);
        }
    }

    private void CreateConfigDirectory()
    {
        string folderPath = Path.Combine(Server.GameDirectory, "csgo/cfg/maps_cfg");
        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
            Logger.LogInformation($"[DIR] Klasor hazir: {folderPath}");
        }
    }

    [ConsoleCommand("css_maps_reload", "Configleri yeniden yukle")]
    public void OnReloadCommand(CCSPlayerController? player, CommandInfo command)
    {
        Logger.LogInformation("[RELOAD] Manuel tetikleme yapildi.");
        ExecuteMapConfig(Server.MapName);
    }

    private void ExecuteMapConfig(string fullMapName)
    {
        if (string.IsNullOrEmpty(fullMapName)) return;

        // Logları timer dışına aldık ki anında görelim
        string cleanMapName = fullMapName.Contains("/") ? fullMapName.Split('/').Last() : fullMapName;
        string workshopId = fullMapName.Contains("workshop/") ? fullMapName.Split('/')[1] : "";

        Console.WriteLine("---------- [QUATRIX DEBUG] ----------");
        Console.WriteLine($"Full: {fullMapName}");
        Console.WriteLine($"Clean: {cleanMapName}");
        if (!string.IsNullOrEmpty(workshopId)) Console.WriteLine($"ID: {workshopId}");
        Console.WriteLine("-------------------------------------");

        // Config çalıştırmayı 1.5 saniye sonra yapalım (Server hazır olsun)
        AddTimer(1.5f, () => 
        {
            string cfgBase = Path.Combine(Server.GameDirectory, "csgo/cfg");
            string folder = "maps_cfg";

            // 1. general.cfg
            TryExec(folder, "general.cfg", cfgBase);

            // 2. Harita Ismi
            bool found = TryExec(folder, $"{cleanMapName}.cfg", cfgBase);

            // 3. Workshop ID
            if (!found && !string.IsNullOrEmpty(workshopId))
            {
                found = TryExec(folder, $"{workshopId}.cfg", cfgBase);
            }

            // 4. Default
            if (!found)
            {
                TryExec(folder, "default.cfg", cfgBase);
            }
        });
    }

    private bool TryExec(string folder, string file, string baseDir)
    {
        string relativePath = $"{folder}/{file}";
        string absolutePath = Path.Combine(baseDir, relativePath);

        if (File.Exists(absolutePath))
        {
            Server.ExecuteCommand($"exec {relativePath}");
            Console.WriteLine($">>> [QUATRIX] BASARILI: exec {relativePath}");
            return true;
        }
        return false;
    }
}
