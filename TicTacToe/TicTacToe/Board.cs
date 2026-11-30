using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace TicTacToe
{
    public class Board
    {
        private Mark[] cells =
        {
            Mark.Empty, Mark.Empty, Mark.Empty,
            Mark.Empty, Mark.Empty, Mark.Empty,
            Mark.Empty, Mark.Empty, Mark.Empty
        };

        public Mark GetCell(int cell)
        {
            if (cell < 1 || cell > 9)
            {
                throw new ArgumentOutOfRangeException(nameof(cell));
            }

            return cells[cell - 1];
        }

        public bool SetCell(int cell, Mark mark)
        {
            // 1. Prüfung
            if (cell < 1 || cell > 9)
                return false;

            // 2. Prüfung
            if (mark != Mark.X && mark != Mark.O)
                return false;

            // 3. Prüfung
            if (cells[cell - 1] != Mark.Empty)
                return false;

            cells[cell - 1] = mark;
            return true;
        }
    }
}
