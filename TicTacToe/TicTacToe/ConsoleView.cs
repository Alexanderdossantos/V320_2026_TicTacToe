using System;
using System.Collections.Generic;
using System.Text;

using System;

namespace TicTacToe
{
    public class ConsoleView
    {
        public void Draw(Board board)
        {
            Console.WriteLine("┌───┬───┬───┐");

            for (int row = 0; row < 3; row++)
            {
                Console.Write("│");

                for (int col = 0; col < 3; col++)
                {
                    string value = board.GetMark(row, col) switch
                    {
                        Mark.X => "X",
                        Mark.O => "O",
                        _ => " "
                    };

                    Console.Write($" {value} │");
                }

                Console.WriteLine();

                if (row < 2)
                {
                    Console.WriteLine("├───┼───┼───┤");
                }
            }

            Console.WriteLine("└───┴───┴───┘");
        }
    }
}
