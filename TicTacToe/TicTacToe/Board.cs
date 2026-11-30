using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace TicTacToe
{

    public Mark GetCell(int cell)
        {
            if (cell < 1 || cell > 9)
            {
                throw new ArgumentOutOfRangeException(nameof(cell));

            }
        return cells[cell - 1];
        }

    public bool TryPlacemark(int cell, Mark mark)
        {
            // 1. Prüfung, ob cell zwischen 1 und 9 - wenn nein: return false 
            // 2. Prüfung, ob Mark X oder O - wenn nein, return false
            // 3. Prüfung, ob cell Empty - wenn nein, return false 
            // Andernfalls gewünscht Mark setzen und return true. 
        }
}
