namespace ConsoleApp1
{
    internal class Magazine : Publication
    {
        public int OrderQty { get; set; }
        public int CurrIssue { get; set; }

        public Magazine(string title, decimal price, int copies, int orderQty, int currIssue)
            : base(title, price, copies)
        {
            OrderQty = orderQty;
            CurrIssue = currIssue;
        }

        public void AdjustQty(int newQty)
        {
            OrderQty = newQty;
            Console.WriteLine($"Order quantity for magazine '{Title}' adjusted to {OrderQty}.");
        }

        public void RecNewIssue(int newIssue)
        {
            CurrIssue = newIssue;
            Console.WriteLine($"Magazine '{Title}' received new issue: {CurrIssue}.");
        }
    }
}
