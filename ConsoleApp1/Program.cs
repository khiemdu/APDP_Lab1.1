namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Book example
            var book = new Book("C# in Depth", 49.99m, 10, "Jon Skeet");
            book.OrderCopies(5);
            book.SellCopy(3);

            // Magazine example
            var magazine = new Magazine("Tech Monthly", 5.99m, 20, 50, 101);
            magazine.AdjustQty(60);
            magazine.RecNewIssue(102);
            magazine.SellCopy(7);
        }
    }
}
