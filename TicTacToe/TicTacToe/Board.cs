using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace TicTacToe
{
    public class Board
    {
        private readonly Mark[,] board = new Mark[3, 3];

        public Mark GetMark(int row, int col)
        {
            return board[row, col];
        }

        public void SetMark(int row, int col, Mark mark)
        {
            board[row, col] = mark;
        }
    }
}
