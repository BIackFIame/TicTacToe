using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using System;
using System.Linq;

namespace MyAvaloniaApp;

public partial class MainWindow : Window
{
    private readonly char[] board = new char[9];
    private readonly Button[] cells;
    private Difficulty? difficulty;
    private char turn;
    private bool finished;

    public MainWindow()
    {
        InitializeComponent();
        cells = Enumerable.Range(0, 9).Select(i => this.FindControl<Button>($"Button{i}")!).ToArray();
        ResetGame();
        Opened += (_, _) => ShowGameModeDialog();
    }

    private static string LevelName(Difficulty level) => level switch
    {
        Difficulty.Easy => "Лёгкий",
        Difficulty.Medium => "Средний",
        Difficulty.Hard => "Сложный",
        _ => throw new ArgumentOutOfRangeException(nameof(level))
    };

    private void ShowGameModeDialog()
    {
        var menu = new StackPanel { Margin = new Thickness(20), Spacing = 8 };
        var dialog = new Window
        {
            Title = "Выбор режима игры", Content = menu, CanResize = false,
            SizeToContent = SizeToContent.WidthAndHeight,
            WindowStartupLocation = WindowStartupLocation.CenterOwner
        };

        void AddMode(string label, Difficulty? level)
        {
            var button = new Button { Content = label, Width = 260 };
            button.Click += (_, _) =>
            {
                difficulty = level;
                ResetGame();
                dialog.Close();
            };
            menu.Children.Add(button);
        }

        AddMode("Играть вдвоём", null);
        foreach (var level in Enum.GetValues<Difficulty>())
            AddMode($"Компьютер · {LevelName(level)}", level);
        dialog.ShowDialog(this);
    }

    private void ChangeMode(object? sender, RoutedEventArgs e) => ShowGameModeDialog();

    private void Restart(object? sender, RoutedEventArgs e) => ResetGame();

    private void ResetGame()
    {
        Array.Clear(board);
        foreach (var cell in cells) cell.Content = null;
        finished = false;
        turn = difficulty.HasValue || Random.Shared.Next(2) == 0 ? 'X' : 'O';
        ModeLabel.Text = difficulty is { } level ? $"Компьютер · {LevelName(level)}" : "Игра вдвоём";
        UpdateStatus();
    }

    private void UpdateStatus()
    {
        var winner = ComputerPlayer.Winner(board);
        finished = winner != '\0' || !board.Contains('\0');
        GameStatusTextBlock.Text = winner switch
        {
            'X' when difficulty.HasValue => "Вы победили!",
            'O' when difficulty.HasValue => "Победил компьютер",
            'X' or 'O' => $"Победил {winner}",
            _ when finished => "Ничья",
            _ when difficulty.HasValue => "Ваш ход · X",
            _ => $"Ход игрока {turn}"
        };
    }

    private void Play(int index)
    {
        board[index] = turn;
        cells[index].Content = turn.ToString();
        cells[index].Foreground = turn == 'X' ? Brushes.DodgerBlue : Brushes.DarkOrange;
        turn = turn == 'X' ? 'O' : 'X';
        UpdateStatus();
    }

    private void ButtonClick(object? sender, RoutedEventArgs e)
    {
        if (finished || sender is not Button button) return;
        int index = Array.IndexOf(cells, button);
        if (index < 0 || board[index] != '\0') return;
        Play(index);
        if (!finished && difficulty is { } level)
            Play(ComputerPlayer.ChooseMove(board, level));
    }
}
