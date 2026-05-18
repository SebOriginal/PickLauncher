using System.Text.Json;
using PickLauncher;
namespace PickLauncher.Services;

public class SettingsService
{
    private readonly string _file;

    public SettingsService(string file)
    {
        _file = file;
    }

    public List<LaunchItem> Load()
    {
        if (!File.Exists(_file))
            return new List<LaunchItem>();

        var json = File.ReadAllText(_file);

        if (string.IsNullOrWhiteSpace(json))
            return new List<LaunchItem>();

        var loaded = JsonSerializer.Deserialize<List<LaunchItem>>(json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        return loaded ?? new List<LaunchItem>();
    }

    public void Save(List<LaunchItem> items)
    {
        var dir = Path.GetDirectoryName(_file)!;

        if (!Directory.Exists(dir))
            Directory.CreateDirectory(dir);

        File.WriteAllText(_file,
            JsonSerializer.Serialize(items,
                new JsonSerializerOptions { WriteIndented = true }));
    }
}