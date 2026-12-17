using System.Text.Json;

namespace FoxAndGeese.Data;

public static class GameSnapshotFile
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    public static void Save(string path, GameSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        string json = JsonSerializer.Serialize(snapshot, JsonOptions);
        File.WriteAllText(path, json);
    }

    public static GameSnapshot Load(string path)
    {
        string json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<GameSnapshot>(json, JsonOptions)
            ?? throw new JsonException("Файл не содержит снимка партии.");
    }

    public static bool TryLoad(string path, out GameSnapshot? snapshot, out string? error)
    {
        try
        {
            snapshot = Load(path);
            error = null;
            return true;
        }
        catch (JsonException)
        {
            snapshot = null;
            error = "Файл сохранения повреждён или имеет неверный формат.";
            return false;
        }
        catch (IOException exception) when (exception is FileNotFoundException or DirectoryNotFoundException)
        {
            snapshot = null;
            error = "Сохранение не найдено";
            return false;
        }
    }
}
