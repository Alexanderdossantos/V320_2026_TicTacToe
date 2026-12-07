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

        public int? LastCell { get; private set; } = 0;

        public Mark GetCell(int cell)
        {
            if (cell < 1 || cell > 9)
            {
                throw new ArgumentOutOfRangeException(nameof(cell));
            }

            return cells[cell - 1];
        }

        public bool TryPlaceMark(int cell, Mark mark)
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
            LastCell = cell;
            return true;
        }
    }
}