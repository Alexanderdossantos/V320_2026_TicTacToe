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
    }
}
