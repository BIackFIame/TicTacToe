# Tic-tac-toe

English · [Русский](README.md)

Play against a friend on one computer or take on one of three computer opponents. The game uses C#, .NET 8 and Avalonia 11. The interface is in Russian.

![A full game against the hard opponent ending in a draw](docs/demo.gif)

[Still screenshot](docs/preview.png)

## Choose an opponent

| Mode | Strategy |
| --- | --- |
| Two players · Вдвоём | The game picks a starting mark at random. Take turns on the same board. |
| Easy · Лёгкий | Picks a random empty cell, even when a win is available. |
| Medium · Средний | Takes an immediate win, blocks yours or picks a random cell, in that order. |
| Hard · Сложный | Searches to the end of the game with minimax and prefers faster wins. |

Against the computer you always start as X. Make a row, column or diagonal of three. **Новая партия** restarts with the current settings. **Режим игры** lets you change opponents and starts a fresh game.

## Run locally

Install the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8) and run these commands in a desktop session.

```sh
git clone https://github.com/BIackFIame/TicTacToe.git
cd TicTacToe
dotnet run --project TicTacToe.csproj
```

## Can Hard lose?

The [test program](tests/Program.cs) tries every legal move for X and uses the [actual computer player](ComputerPlayer.cs) for each reply. Since the computer breaks ties deterministically, the test covers **521 complete games** against this opponent. The computer wins 368, draws 153 and loses 0.

```sh
dotnet run --project tests/Checks.csproj -c Release
```

The same command checks that Medium wins before blocking and that Easy can choose any free cell in the test position. It runs without a display.
