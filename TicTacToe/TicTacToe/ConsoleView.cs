using System;
using System.Collections.Generic;
using System.Text;

using System;

using System;

namespace TicTacToe
{
    public class ConsoleView
    {
        public void DrawBoard(Board board)
        {
            Console.WriteLine("┌───┬───┬───┐");
            Console.WriteLine($"│ {board.Fields[0]} │ {board.Fields[1]} │ {board.Fields[2]} │");
            Console.WriteLine("├───┼───┼───┤");
            Console.WriteLine($"│ {board.Fields[3]} │ {board.Fields[4]} │ {board.Fields[5]} │");
            Console.WriteLine("├───┼───┼───┤");
            Console.WriteLine($"│ {board.Fields[6]} │ {board.Fields[7]} │ {board.Fields[8]} │");
            Console.WriteLine("└───┴───┴───┘");
        }
    }
}