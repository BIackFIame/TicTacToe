using System;
using System.Linq;

namespace MyAvaloniaApp;

public enum Difficulty { Easy, Medium, Hard }

public static class ComputerPlayer
{
    // Prefer the centre, then corners when several moves are equally good.
    private static readonly int[] Order = { 4, 0, 2, 6, 8, 1, 3, 5, 7 };
    private static readonly (int, int, int)[] Lines =
    {
        (0, 1, 2), (3, 4, 5), (6, 7, 8),
        (0, 3, 6), (1, 4, 7), (2, 5, 8),
        (0, 4, 8), (2, 4, 6)
    };

    public static char Winner(char[] board)
    {
        foreach (var (a, b, c) in Lines)
            if (board[a] != '\0' && board[a] == board[b] && board[a] == board[c])
                return board[a];
        return '\0';
    }

    // X plays first. O is the computer. Return -1 for a finished game.
    public static int ChooseMove(char[] board, Difficulty level, Random? random = null)
    {
        var free = Order.Where(i => board[i] == '\0').ToArray();
        if (free.Length == 0 || Winner(board) != '\0') return -1;

        var position = (char[])board.Clone();
        if (level == Difficulty.Hard)
            return free.MaxBy(i =>
            {
                position[i] = 'O';
                int score = Minimax(position, 'X', 1);
                position[i] = '\0';
                return score;
            });

        if (level == Difficulty.Medium)
        {
            foreach (char mark in "OX")
            foreach (int i in free)
            {
                position[i] = mark;
                bool wins = Winner(position) == mark;
                position[i] = '\0';
                if (wins) return i;
            }
        }

        return free[(random ?? Random.Shared).Next(free.Length)];
    }

    private static int Minimax(char[] board, char turn, int depth)
    {
        char winner = Winner(board);
        if (winner == 'O') return 10 - depth;
        if (winner == 'X') return depth - 10;

        int best = turn == 'O' ? -100 : 100;
        bool moved = false;
        foreach (int i in Order)
        {
            if (board[i] != '\0') continue;
            moved = true;
            board[i] = turn;
            int value = Minimax(board, turn == 'O' ? 'X' : 'O', depth + 1);
            board[i] = '\0';
            best = turn == 'O' ? Math.Max(best, value) : Math.Min(best, value);
        }
        return moved ? best : 0;
    }
}
