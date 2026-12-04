namespace Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            double[] prices = { 25.5, 40.0, 33.75 };
            Console.WriteLine(prices[1]);
            #endregion

            #region Question 2k
            #region Question 2k
            int[,] shelfCopies =
        {
                    { 3, 5 },
                    { 1, 4 }
                };
            Console.WriteLine(shelfCopies[1, 0]);
            #endregion

            #region Question 3
            PrintWelcomeMessage();
            #endregion

            #region Question 4
            PrintBookTitle("Clean Code");
            #endregion

            #region Question 5
            int pages = 400;
            AddBonusPages(pages); // 450
            Console.WriteLine(pages); // 400 because pages here is the local variable we declare & assign in line 30
            #endregion

            #region Question 6
            double[] _prices = { 25.5, 40.0 };
            ApplyDiscount(_prices);
            Console.WriteLine(_prices[0]); // 25.5 - 5 = 20.5
            #endregion

            #region Question 7
            int _pages1 = 400;
            AddBonusPagesByRef(ref _pages1);
            Console.WriteLine($"original pages: {_pages1}"); // 450 as it's affected by passing ref not only the value
            #endregion

            #region Question 8
            double[] _prices1 = { 25.5, 40.0 };
            ReplaceArray(ref _prices1);
            Console.WriteLine(_prices1.Length); // 3 as we create new array with 3 items inside
            #endregion

            #region Question 9
            double _price;
            bool found = TryGetPrice("Clean Code", out _price);
            Console.WriteLine($"found: {found}"); // true
            Console.WriteLine($"price: {_price}"); // 25.5
            #endregion

            #region Question 10
            string bookTitle = "Clean Code";
            PrintBookInfo(bookTitle, 450);
            #endregion

            #region Question 11
            PrintBookInfo(pages: 450, title: bookTitle);
            #endregion

            #region Question 12
            string[] _booksTitles = { "Clean Code", "C# Basics", "SQL" };
            PrintAllTitles(_booksTitles);
            #endregion
        }

        #region Question 3
        static void PrintWelcomeMessage()
        {
            Console.WriteLine("Welcome to the Library!");
        }
        #endregion

        #region Question 4
        static void PrintBookTitle(string title)
        {
            Console.WriteLine("Book title: " + title);
        }
        #endregion

        #region Question 5
        static void AddBonusPages(int pages)
        {
            pages += 50;
        }
        #endregion

        #region Question 6
        static void ApplyDiscount(double[] prices)
        {
            prices[0] -= 5;

            Console.WriteLine("Inside method: " + prices[0]);
        }
        #endregion

        #region Question 7
        static void AddBonusPagesByRef(ref int pages)
        {
            pages += 50;
        }
        #endregion

        #region Question 8
        static void ReplaceArray(ref double[] prices)
        {
            prices = new double[] { 10.0, 12.5, 15.0 };
        }
        #endregion

        #region Question 9
        static bool TryGetPrice(string title, out double price)
        {
            if (title == "Clean Code")
            {
                price = 25.5;
                return true;
            }

            price = 0;
            return false;
        }
        #endregion

        #region Question 10
        static void PrintBookInfo(string title, int pages = 300)
        {
            Console.WriteLine("Title: " + title);
            Console.WriteLine("Pages: " + pages);
        }
        #endregion

        #region Question 12
        static void PrintAllTitles(params string[] titles)
        {
            foreach (string title in titles)
            {
                Console.WriteLine(title);
            }
        }
        #endregion

    }
}
