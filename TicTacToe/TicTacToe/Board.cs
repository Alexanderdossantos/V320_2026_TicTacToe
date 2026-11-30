using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace TicTacToe
{
    public class Board
    {
        private readonly Mark[] cells = new Mark[9];
        
            public Mark GetCell(int cell) {
                if (cell < 1 || cell > 9)
            {
                throw new ArgumentOutOfRangeException(nameof(cell));
            }
            return cells[cell - 1];
        }
    }
}
