using System;
using System.Collections.Generic;
using System.Text;

namespace TicTacToe
{
    public class Game
    {
        private Board board = new Board();
        private ConsoleView view = new ConsoleView();

        public void Start()
        {
            board.SetMark(0, 0, Mark.X);
            board.SetMark(0, 1, Mark.O);
            board.SetMark(1, 1, Mark.X);

            view.Draw(board);
        }
    }
}
