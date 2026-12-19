using MyAvaloniaApp;
using static MyAvaloniaApp.ComputerPlayer;

void Check(bool ok, string description)
{
    if (!ok) throw new Exception(description);
}

char[] Board(string text) => text.Replace('.', '\0').ToCharArray();
Check(ChooseMove(Board("XX.OO.X.."), Difficulty.Medium) == 5, "Win before blocking");
Check(ChooseMove(Board("XX..O...."), Difficulty.Medium) == 2, "Block an immediate win");
Check(ChooseMove(Board("XXX.OO..."), Difficulty.Hard) == -1, "Game already won");
Check(ChooseMove(Board("XOXXOOOXX"), Difficulty.Easy) == -1, "Full board");
var moves = Enumerable.Range(0, 100).Select(seed =>
    ChooseMove(Board("XX..O...."), Difficulty.Easy, new Random(seed))).ToHashSet();
Check(moves.SetEquals(new[] { 2, 3, 5, 6, 7, 8 }), "Easy can pick any open square");

int draws = 0, wins = 0;
void Explore(char[] board)
{
    for (int i = 0; i < board.Length; i++)
    {
        if (board[i] != '\0') continue;
        var next = (char[])board.Clone();
        next[i] = 'X';
        Check(Winner(next) != 'X', "Hard lost");
        if (!next.Contains('\0')) { draws++; continue; }
        var copy = (char[])next.Clone();
        int reply = ChooseMove(next, Difficulty.Hard);
        Check(next.SequenceEqual(copy), "Search changed the board");
        Check(reply >= 0 && next[reply] == '\0', "Illegal reply");
        next[reply] = 'O';
        if (Winner(next) == 'O') wins++;
        else Explore(next);
    }
}
Explore(new char[9]);
Check(draws > 0 && wins > 0, "Expected wins and draws");
Console.WriteLine($"Hard: {wins} wins, {draws} draws, 0 losses.");
