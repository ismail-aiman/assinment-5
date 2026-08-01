namespace assinment_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Book book = new Book();
            #region task1
            //Console.WriteLine(book.Password);
            // cannot access Password because it is private can be accessed in the same class only 
            #endregion
            #region task2
            Console.WriteLine(book.copiesInStock);
            //can be accessed because it is in the same project 
            #endregion
            #region task3
            book.title = "title";
            Console.WriteLine(book.title);
            #endregion
            #region task4
            book.genre = Genre.Science;
            Console.WriteLine(book.genre);
            #endregion
            #region task5
            Genre genre = Genre.Fiction;
            int genreNumber = (int)genre;
            Console.WriteLine("genre fiction: " + genreNumber);
            Genre genre1 = Genre.NonFiction;
            int genreNumber1 = (int)genre1;
            Console.WriteLine("genre non: " + genreNumber1);
            Genre genre2 = Genre.Science;
            int genreNumber2 = (int)genre2;
            Console.WriteLine("genre science: " + genreNumber2);
            #endregion
            #region task6
            int genreNumberr = 1;
            Genre genree = (Genre)genreNumberr;
            Console.WriteLine("genre from number 1: " + genree);
            #endregion
            #region task7
            Genre genre3 = Genre.Fiction;
            string genreString = genre3.ToString();
            Console.WriteLine(genreString);
            #endregion
            #region task8
            string genreText = "Science";
            Genre genreParse = (Genre)Enum.Parse(typeof(Genre), genreText);
            Console.WriteLine(genreParse);
            #endregion
            #region task9
            genreText = "Mystery";

            if (Enum.TryParse(genreText, out Genre result))
            {
                Console.WriteLine(result);
            }
            else
            {
                Console.WriteLine("Unknown genre");
            } 
            #endregion
        }
    }
    enum Genre { 
        Fiction,
        NonFiction,
        Science
    }
}
