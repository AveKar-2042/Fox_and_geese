using System.Text.Json;
using System.Text.Json.Serialization;

namespace FoxAndGeese.Data;

public static class MatchResultFile
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    public static IReadOnlyList<MatchResult> Load(string path)
    {
        try
        {
            using var file = File.OpenRead(path);
            return JsonSerializer.Deserialize<List<MatchResult>>(file, Options)
                ?? throw new JsonException("В файле отсутствует таблица результатов.");
        }
        catch (IOException error) when (error is FileNotFoundException or DirectoryNotFoundException)
        {
            return [];
        }
    }

    public static void Add(string path, MatchResult result)
    {
        ArgumentNullException.ThrowIfNull(result);
        string destination = Path.GetFullPath(path);
        Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
        using var fileLock = File.Open(destination + ".lock", FileMode.OpenOrCreate,
            FileAccess.Write, FileShare.None);
        var results = Load(destination).ToList();
        if (results.Any(item => item is null || string.IsNullOrWhiteSpace(item.WinnerName)))
        {
            throw new JsonException("Повреждена запись в таблице результатов.");
        }

        // Повторная загрузка той же партии не должна приносить ещё одну победу.
        if (results.Any(item => item.GameId == result.GameId))
        {
            return;
        }

        results.Add(result);

        string temporary = destination + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllText(temporary, JsonSerializer.Serialize(results, Options));
            File.Move(temporary, destination, overwrite: true);
        }
        finally
        {
            File.Delete(temporary);
        }
    }
}
