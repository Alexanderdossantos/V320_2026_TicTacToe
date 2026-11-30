namespace TicTacToe.Tests
{
    [TestClass]
    public sealed class BoardTests
    {
        [TestMethod]
        public void NewBoard_CenterIsEmpty()
        {
            Board board = new Board();
            var centerCell = board.GetCell(5);
            Assert.AreEqual(Mark.Empty, centerCell);
        }

        [TestMethod]
        public void TryPlaceMark_EmptyCell_StoresX()
        {
            Board board = new Board();
            var placed = board.TryPlaceMark(5, Mark.X);
            Assert.IsTrue(placed);

            var centerCell = board.GetCell(5);
            Assert.AreEqual(Mark.X, centerCell);
        }

        [TestMethod]
        public void TryPlaceMark_OccupiedCell_KeepsX()
        {
            Board board = new Board();
            board.TryPlaceMark(5, Mark.X);

            var placed = board.TryPlaceMark(5, Mark.O);

            Assert.IsFalse(placed);
            Assert.AreEqual(Mark.X, board.GetCell(5));
        }

        [TestMethod]
        public void TryPlaceMark_FirstAndLastCells_StoreO()
        {
            Board board = new Board();

            var placedFirst = board.TryPlaceMark(1, Mark.O);
            var placedLast = board.TryPlaceMark(9, Mark.O);

            Assert.IsTrue(placedFirst);
            Assert.IsTrue(placedLast);
            Assert.AreEqual(Mark.O, board.GetCell(1));
            Assert.AreEqual(Mark.O, board.GetCell(9));
        }

        [TestMethod]
        public void TryPlaceMark_OutOfRange_LeavesBoardEmpty()
        {
            Board board = new Board();

            var placedTooLow = board.TryPlaceMark(0, Mark.X);
            var placedTooHigh = board.TryPlaceMark(10, Mark.X);

            Assert.IsFalse(placedTooLow);
            Assert.IsFalse(placedTooHigh);

            for (int i = 1; i <= 9; i++)
            {
                Assert.AreEqual(Mark.Empty, board.GetCell(i));
            }
        }

        [TestMethod]
        public void TryPlaceMark_EmptyMark_RejectsMove()
        {
            Board board = new Board();

            var placed = board.TryPlaceMark(5, Mark.Empty);

            Assert.IsFalse(placed);
            Assert.AreEqual(Mark.Empty, board.GetCell(5));
        }

        // Folgende Tests implementieren:

        // TryPlaceMark_OccupiedCell_KeepsX

        // TryPlaceMark_FristAndLastCells_Store0 (1, 9)

        // TryPlaceMark_OutOfRange_LeavesBoardEmpty (0, 10)

        // TryPlaceMark_EmptyMark_RejectsMove
    }
}