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
}
