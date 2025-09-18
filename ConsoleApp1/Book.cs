namespace ConsoleApp1
{
    internal class Book : Publication
    {
        public string Author { get; set; }

        public Book(string title, decimal price, int copies, string author)
            : base(title, price, copies)
        {
            Author = author;
        }

        public void OrderCopies(int quantity)
        {
            Copies += quantity;
            Console.WriteLine($"{quantity} copies ordered for book '{Title}'. Total copies: {Copies}");
        }
    }
}
