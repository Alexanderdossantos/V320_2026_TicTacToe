using System;
using System.Collections.Generic;
using System.Text;

using System;

using System;

namespace TicTacToe
{
    public class ConsoleView
    {
        public void DrawBoard()
        {
            Console.WriteLine("┌───┬───┬───┐");
            Console.WriteLine("│   │   │   │");
            Console.WriteLine("├───┼───┼───┤");
            Console.WriteLine("│   │   │   │");
            Console.WriteLine("├───┼───┼───┤");
            Console.WriteLine("│   │   │   │");
            Console.WriteLine("└───┴───┴───┘");
        }
    }
}
