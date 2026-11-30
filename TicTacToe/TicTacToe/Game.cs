using System;
using System.Collections.Generic;
using System.Text;

using System;

namespace TicTacToe
{
    public class Game
    {
        private Board board = new Board();
        private readonly ConsoleView view = new ConsoleView();

        public void Start()
        {
            view.DrawBoard(board);

            Console.Write("Feld wählen (1-9): ");
            int feld = Convert.ToInt32(Console.ReadLine());

            board.Fields[feld - 1] = 'X';

            Console.Clear();
            view.DrawBoard(board);
        }
    }
}
