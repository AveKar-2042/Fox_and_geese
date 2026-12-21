using FoxAndGeese.Data;
using FoxAndGeese.Core;

namespace FoxAndGeese.Console;

public static class Program
{
    public static void Main()
    {
        RunMenu(System.Console.Out, System.Console.In);
    }

    public static void RunMenu(TextWriter output, TextReader input, string savePath = "data/save.json")
    {
        while (true)
        {
            output.WriteLine("Лиса и гуси");
            output.WriteLine("1. Новая игра");
            output.WriteLine("2. Загрузить игру");
            output.WriteLine("3. Рекорды");
            output.WriteLine("4. Выход");
            output.WriteLine("Выберите пункт от 1 до 4.");

            switch (input.ReadLine()?.Trim())
            {
                case "1":
                    if (!Run(output, input, savePath))
                    {
                        return;
                    }
                    break;
                case "2":
                    if (!GameSnapshotFile.TryLoad(savePath, out var snapshot, out var error) || snapshot is null)
                    {
                        output.WriteLine(error);
                        break;
                    }

                    var game = GameSnapshotReader.Restore(snapshot);
                    output.WriteLine($"Гуси — {snapshot.GeesePlayerName}. Лиса — {snapshot.FoxPlayerName}.");
                    BoardRenderer.Draw(output, game);
                    if (!Play(game, snapshot.GeesePlayerName, snapshot.FoxPlayerName,
                        input, output, savePath, snapshot.GameId))
                    {
                        return;
                    }
                    break;
                case "3":
                    ShowRecords(output, ResultsPath(savePath));
                    break;
                case "4":
                case null:
                    return;
                default:
                    output.WriteLine("Такого пункта нет. Попробуйте ещё раз.");
                    break;
            }
        }
    }

    private static string ResultsPath(string savePath)
    {
        return Path.Combine(Path.GetDirectoryName(savePath) ?? "", "results.json");
    }

    private static void ShowRecords(TextWriter output, string path)
    {
        try
        {
            var results = MatchResultFile.Load(path);
            if (results.Count == 0)
            {
                output.WriteLine("Пока нет завершённых партий.");
                return;
            }

            if (results.Any(result => result is null || string.IsNullOrWhiteSpace(result.WinnerName)))
            {
                output.WriteLine("Файл рекордов повреждён.");
                return;
            }

            output.WriteLine("Рекорды — количество побед");
            int place = 1;
            foreach (var player in Leaderboard.GetRanking(results))
            {
                output.WriteLine($"{place}. {player.Name} — {player.Wins}");
                place++;
            }
        }
        catch (System.Text.Json.JsonException)
        {
            output.WriteLine("Файл рекордов повреждён.");
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            output.WriteLine("Не удалось прочитать файл рекордов.");
        }
    }

    public static bool Run(TextWriter output, TextReader? input = null, string savePath = "data/save.json")
    {
        output.WriteLine("Лиса и гуси");
        var game = GameState.CreateInitial();
        BoardRenderer.Draw(output, game);
        if (input is null)
        {
            return false;
        }

        string? geesePlayer = ReadName(input, output, "гусей");
        if (geesePlayer is null)
        {
            return false;
        }

        string? foxPlayer = ReadName(input, output, "лису");
        if (foxPlayer is null)
        {
            return false;
        }

        output.WriteLine($"Гуси — {geesePlayer}. Лиса — {foxPlayer}.");
        return Play(game, geesePlayer, foxPlayer, input, output, savePath);
    }

    public static bool Play(GameState game, string geesePlayer, string foxPlayer,
        TextReader input, TextWriter output, string savePath = "data/save.json", Guid? savedGameId = null)
    {
        Guid gameId = savedGameId ?? Guid.NewGuid();
        while (true)
        {
            Side? winner = GameResult.GetWinner(game);
            if (winner.HasValue)
            {
                string player = winner == Side.Geese ? geesePlayer : foxPlayer;
                string side = winner == Side.Geese ? "гуси" : "лиса";
                output.WriteLine($"Победитель — {player} ({side}).");
                try
                {
                    var result = new MatchResult(gameId, player, winner.Value);
                    MatchResultFile.Add(ResultsPath(savePath), result);
                }
                catch (Exception writeError) when (writeError is IOException or UnauthorizedAccessException
                    or System.Text.Json.JsonException)
                {
                    output.WriteLine("Не удалось записать результат партии.");
                }
                return true;
            }

            string currentPlayer = game.SideToMove == Side.Geese ? geesePlayer : foxPlayer;
            output.WriteLine($"Ходит {currentPlayer}");
            output.WriteLine("Введите ход (например, C3 C4) или команду:");
            output.WriteLine("moves — доступные ходы, save — сохранить, pause — сохранить и выйти в меню.");
            string? line = input.ReadLine();
            if (line is null)
            {
                return false;
            }

            string command = line.Trim();
            if (command.Equals("moves", StringComparison.OrdinalIgnoreCase))
            {
                ShowMoves(game, output);
                continue;
            }

            bool pause = command.Equals("pause", StringComparison.OrdinalIgnoreCase);
            if (pause || command.Equals("save", StringComparison.OrdinalIgnoreCase))
            {
                var snapshot = GameSnapshotFactory.Create(gameId, foxPlayer, geesePlayer,
                    game.SideToMove, game.CapturedGeese, game.Pieces);
                bool saved = GameSnapshotFile.TrySave(savePath, snapshot, out string? saveError);
                output.WriteLine(saved ? "Партия сохранена." : saveError);
                if (saved && pause)
                {
                    return true;
                }
                continue;
            }

            if (!MoveParser.TryParse(line, out Move move))
            {
                output.WriteLine("Неверный формат. Введите две клетки через пробел, используя буквы A–G и цифры 1–7.");
                continue;
            }

            MoveError error = game.TryStep(move, out GameState next);
            if (error != MoveError.None)
            {
                output.WriteLine(ExplainError(error));
                continue;
            }

            game = next;
            output.WriteLine($"Введён ход {FormatSquare(move.From)} {FormatSquare(move.To)}");
            BoardRenderer.Draw(output, game);
        }
    }

    private static void ShowMoves(GameState game, TextWriter output)
    {
        var moves = game.SideToMove == Side.Fox
            ? FoxMoves.GetLegalMoves(game)
            : GooseMoves.GetLegalMoves(game);
        output.WriteLine("Доступные ходы:");
        foreach (var move in moves)
        {
            output.WriteLine($"{FormatSquare(move.From)} {FormatSquare(move.To)}");
        }
    }

    private static string ExplainError(MoveError error)
    {
        return error switch
        {
            MoveError.InvalidSource => "Начальная клетка вне игрового поля.",
            MoveError.EmptySource => "На начальной клетке нет фигуры.",
            MoveError.OpponentPiece => "Вы выбрали фигуру соперника.",
            MoveError.InvalidDestination => "Конечная клетка вне игрового поля.",
            MoveError.OccupiedDestination => "Конечная клетка уже занята.",
            MoveError.InvalidGooseMove => "Гусь ходит на одну клетку вперёд по своему столбцу.",
            MoveError.NoGooseToCapture => "Для прыжка между клетками должен стоять гусь.",
            MoveError.InvalidFoxJump => "Лиса прыгает через гуся по прямой на две клетки.",
            MoveError.InvalidFoxStep => "Лиса делает шаг на одну клетку по горизонтали или вертикали.",
            _ => "Недопустимый ход. Попробуйте ещё раз."
        };
    }

    private static string? ReadName(TextReader input, TextWriter output, string side)
    {
        while (true)
        {
            output.WriteLine($"Введите имя игрока за {side}:");
            string? name = input.ReadLine()?.Trim();
            if (name is null || name.Length > 0)
            {
                return name;
            }

            output.WriteLine("Имя не может быть пустым.");
        }
    }

    private static string FormatSquare(BoardPosition square)
    {
        return $"{(char)('A' + square.Column - 1)}{square.Row}";
    }
}
