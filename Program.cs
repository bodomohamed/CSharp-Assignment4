using System.Runtime.CompilerServices;

namespace Assignment4;

internal class Program
{
    static void Main(string[] args)
    {
        #region Q01
        Book book = new Book();
        //Console.WriteLine(book.password);
        // The above line will cause a compilation error because the 'password' field is private and cannot be accessed from outside the 'Book' class
        #endregion

        #region Q02
        Console.WriteLine(book.copiesInStock);
        // The above line will compile successfully because the 'copiesInStock' field is internal and can be accessed from within the same project
        #endregion

        #region Q03
        book.Title = "ASP .NET";
        Console.WriteLine(book.Title);
        #endregion

        #region Q04
        Console.WriteLine(book.BookGenre);
        #endregion

        #region Q05
        Console.WriteLine((int)Genre.Fiction);
        Console.WriteLine((int)Genre.NonFiction);
        Console.WriteLine((int)Genre.Science);
        #endregion

        #region Q06
        int genreNumber = 1;
        Genre genre = (Genre)genreNumber;
        Console.WriteLine(genre);
        #endregion

        #region Q07
        Genre genreTwo = Genre.Fiction;
        string genreName = genreTwo.ToString();
        Console.WriteLine(genreName);
        #endregion

        #region Q08
        string genreText = "Science";
        Genre genreThree = (Genre)Enum.Parse(typeof(Genre), genreText);
        Console.WriteLine(genreThree);
        #endregion

        #region Q09
        string genreTextTwo = "Mystery";
        Console.WriteLine(Enum.TryParse(genreTextTwo, out Genre genreFour) ? genreFour.ToString() : "Unknown genre");
        #endregion




    }
}
