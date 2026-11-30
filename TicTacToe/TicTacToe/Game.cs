using System;
using System.Collections.Generic;
using System.Text;

namespace TicTacToe
{
    public class Game
    {
        private Board board = new Board();
        private readonly ConsoleView view = new ConsoleView();
        public void Start ()
        {
            // board
            view.DrawBoard();
        }
    }
}
