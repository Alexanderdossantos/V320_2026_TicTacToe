

namespace TicTacToe
{
    public class Game
    {
        private Board board = new Board();
        private ConsoleView view = new ConsoleView();

        public void Start()
        {
            view.DrawBoard(board);
        }
    }
}