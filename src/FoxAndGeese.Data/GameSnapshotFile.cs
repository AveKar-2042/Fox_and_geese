using System.Text.Json;

namespace FoxAndGeese.Data;

public static class GameSnapshotFile
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        RespectNullableAnnotations = true
    };

    public static void Save(string path, GameSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        string json = JsonSerializer.Serialize(snapshot, JsonOptions);
        string destination = Path.GetFullPath(path);
        string temporary = destination + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
            File.WriteAllText(temporary, json);
            File.Move(temporary, destination, overwrite: true);
        }
        finally
        {
            File.Delete(temporary);
        }
    }

    public static bool TrySave(string path, GameSnapshot snapshot, out string? error)
    {
        try
        {
            Save(path, snapshot);
            error = null;
            return true;
        }
        catch (UnauthorizedAccessException)
        {
            error = "Нет прав для записи сохранения.";
            return false;
        }
        catch (IOException)
        {
            error = "Не удалось записать сохранение. Проверьте путь и доступ к файлу.";
            return false;
        }
    }

    public static GameSnapshot Load(string path)
    {
        string json = File.ReadAllText(path);
        using JsonDocument document = JsonDocument.Parse(json);
        JsonElement root = document.RootElement;
        if (root.ValueKind != JsonValueKind.Object)
        {
            throw new JsonException();
        }

        if (root.TryGetProperty("version", out var version) &&
            version.ValueKind == JsonValueKind.Number &&
            version.TryGetInt32(out int number) && number != GameSnapshot.CurrentVersion)
        {
            throw new InvalidDataException("Версия сохранения не поддерживается.");
        }

        GameSnapshot snapshot;
        try
        {
            snapshot = root.Deserialize<GameSnapshot>(JsonOptions)
                ?? throw new JsonException();
        }
        catch (JsonException exception)
        {
            throw new InvalidDataException("Отсутствуют или неверно заполнены обязательные поля.", exception);
        }

        if (snapshot.Version != GameSnapshot.CurrentVersion)
        {
            throw new InvalidDataException("Версия сохранения не поддерживается.");
        }

        if (string.IsNullOrWhiteSpace(snapshot.FoxPlayerName) ||
            string.IsNullOrWhiteSpace(snapshot.GeesePlayerName) ||
            string.IsNullOrWhiteSpace(snapshot.SideToMove) ||
            snapshot.Pieces.Any(piece => piece is null || string.IsNullOrWhiteSpace(piece.Square) ||
                                         string.IsNullOrWhiteSpace(piece.Side)))
        {
            throw new InvalidDataException("В сохранении есть пустые обязательные поля.");
        }

        var game = GameSnapshotReader.Restore(snapshot);
        if (game.Pieces.Values.Count(piece => piece == FoxAndGeese.Core.Piece.Fox) != 1)
        {
            throw new InvalidDataException("На поле должна быть ровно одна лиса.");
        }

        return snapshot;
    }

    public static bool TryLoad(string path, out GameSnapshot? snapshot, out string? error)
    {
        try
        {
            snapshot = Load(path);
            error = null;
            return true;
        }
        catch (InvalidDataException exception)
        {
            snapshot = null;
            error = exception.Message;
            return false;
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
        catch (UnauthorizedAccessException)
        {
            snapshot = null;
            error = "Нет прав для чтения сохранения.";
            return false;
        }
        catch (IOException)
        {
            snapshot = null;
            error = "Не удалось прочитать файл сохранения.";
            return false;
        }
    }
}
