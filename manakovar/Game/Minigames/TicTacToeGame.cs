using System;
using System.Linq;

public class TicTacToeGame
{
    public enum Cell { Empty, X, O }

    public Cell[,] Board { get; private set; } = new Cell[3, 3];
    public bool GameOver { get; private set; }
    public string ResultMessage { get; private set; }

    private Random _random = new();

    public TicTacToeGame()
    {
        Reset();
    }

    public void Reset()
    {
        Board = new Cell[3, 3];
        GameOver = false;
        ResultMessage = "";
    }

    public void MakeMove(int x, int y)
    {
        if (GameOver || Board[x, y] != Cell.Empty)
            return;

        Board[x, y] = Cell.X;

        if (CheckWin(Cell.X))
        {
            GameOver = true;
            ResultMessage = "You win!";
            return;
        }

        if (IsBoardFull())
        {
            GameOver = true;
            ResultMessage = "It's a draw!";
            return;
        }

        MakeComputerMove();
    }

    private void MakeComputerMove()
    {
        var emptyCells = from x in Enumerable.Range(0, 3)
                         from y in Enumerable.Range(0, 3)
                         where Board[x, y] == Cell.Empty
                         select (x, y);

        var emptyList = emptyCells.ToList();
        if (emptyList.Count == 0) return;

        var (compX, compY) = emptyList[_random.Next(emptyList.Count)];
        Board[compX, compY] = Cell.O;

        if (CheckWin(Cell.O))
        {
            GameOver = true;
            ResultMessage = "Computer wins!";
        }
        else if (IsBoardFull())
        {
            GameOver = true;
            ResultMessage = "It's a draw!";
        }
    }

    private bool CheckWin(Cell player)
    {
        for (int i = 0; i < 3; i++)
        {
            if (Board[i, 0] == player && Board[i, 1] == player && Board[i, 2] == player)
                return true;
            if (Board[0, i] == player && Board[1, i] == player && Board[2, i] == player)
                return true;
        }

        if (Board[0, 0] == player && Board[1, 1] == player && Board[2, 2] == player)
            return true;
        if (Board[2, 0] == player && Board[1, 1] == player && Board[0, 2] == player)
            return true;

        return false;
    }

    private bool IsBoardFull()
    {
        foreach (var cell in Board)
            if (cell == Cell.Empty)
                return false;
        return true;
    }
}
