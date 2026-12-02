namespace session5_c_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region ASSIGNMENT3 QUESTION 9
            //Write a method bool TryGetPrice(string title, out double price) that returns true and sets
            // price to 25.5 if title is "Clean Code", otherwise returns false and sets price to 0.Call it
            string title = "Clean Code";
            TryGetPrice(title, out double price);
            Console.WriteLine(price);

            #endregion
            #region ASSIGNMENT3 QUESTION 10
            //Write a method PrintBookInfo(string title, int pages = 300) where pages is optional. Call
            //it once with only a title, and once passing both a title and pages.
            title = "the life";
            int pages = 500;

            PrintBookInfo(title);
            PrintBookInfo(title, pages);

            #endregion
            #region ASSIGNMENT3 QUESTION 11
            //Using the PrintBookInfo method from the question above, call it by naming the
            //parameters, passing pages before title
            PrintBookInfo(pages: pages, title: title);

            #endregion
            #region ASSIGNMENT3 QUESTION 12
            //Write a method PrintAllTitles(params string[] titles) that prints each title on its own line.
            //Call it with three book titles.
            string[] titles = { "the stranger things", "gossip girls", "the VMD", "twilight" };
            PrintAllTitles("the stranger things", "gossip girls");

            #endregion
            #region question1
            //Add a private string password = "secret"; field to a Book class. Try to print it from Main
            //(outside the class). What happens, and why?
            Book book = new Book();
            //Console.WriteLine( book.password);
            // error because the access modifier is private which is i cannot access it outside the class


            #endregion
            #region question2
            //Add an internal int copiesInStock = 5; field to Book. Print it from Main. Does it compile?
            // Why ?
            Console.WriteLine(book.copiesInStock);
            //yeah it compiled because it is internal which is i can access it inside the same project
            #endregion
            #region question3
            //Add a public string Title; field to Book. Set it and print it from Main
            book.Title = "stranger things";
            Console.WriteLine(book.Title);
            #endregion
            #region question4
            //Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book,
            //assign it Genre.Science, and print it.

            //book.genre = Genre.Science;
            //Console.WriteLine(book.genre);

            #endregion
            #region question5
            //Using the Genre enum above, print the underlying int value of
            //Genre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int.

            Console.WriteLine((int)Genre.Fiction);
            Console.WriteLine((int)Genre.NonFiction);
            Console.WriteLine((int)Genre.Science);


            #endregion
            #region question6
            //Given int genreNumber = 1;, cast it into a Genre value and print the result.
            int genreNumber = 1;
            Genre g;
            g = (Genre)genreNumber;
            Console.WriteLine(g);

            #endregion
            #region question7
            //Given Genre genre = Genre.Fiction;, convert it into a string using ToString() and print it.
            Genre genre = Genre.Fiction;
            string gen = genre.ToString();
            Console.WriteLine(gen);

            #endregion
            #region question8
            // Given string genreText = "Science";, convert it into a Genre value using Enum.Parse() and
            //print the result.
            string genreText = "Science";
            Enum.TryParse(genreText, out Genre x);
            Console.WriteLine(x);

            #endregion
            #region question9
            //Given string genreText = "Mystery"; (not a valid Genre value), use Enum.TryParse() to
            // attempt the conversion.Print "Unknown genre" if it fails.
            bool result;
            genreText = "Mystery";

            result = Enum.TryParse(genreText, out Genre z);
            if (result == false)
            {
                Console.WriteLine("Unknown genre");


            }
            #endregion

        }
        public static bool TryGetPrice(string title, out double price)
        {
            bool result = false;
            if (title == "Clean Code")
            {
                result = true;
                price = 25.5;
                return result;


            }
            else
            {
                result = false;
                price = 0;
                return result;
            }

        }

        public static void PrintBookInfo(string title, int pages = 300)
        {
            Console.WriteLine($"book title: {title} pages: {pages}");
        }
        public static void PrintAllTitles(params string[] titles)
        {
            foreach (string title in titles)
            {
                Console.WriteLine(title);
            }

      
        }
    }
}
