namespace C__Basics_Session_04_
{
    internal class Program


    {
         public enum Genre { Fiction, NonFiction, Science }

         public class Book
        {
           
            private string password = "secret";

            
            internal int copiesInStock = 5;

            
            public string Title;

            
            public Genre Genre { get; set; }
        }
        static void Main(string[] args)

        {

            Book book = new Book();

            #region Q1
            // Add a private string password = "secret"; field to a Book class. Try to print it from Main (outside the class). What happens, and why? 


            /* Answer: Compile-time error CS0122 ('Book.password' is inaccessible due to its protection level).
            Why: private members are accessible only inside the class that declares them (Book).
            Console.WriteLine(book.password); */
            #endregion

            #region Q2
            // Add an internal int copiesInStock = 5; field to Book. Print it from Main. Does it compile? Why? 

            /* Answer: Yes, it compiles.
            Why: internal members are accessible from anywhere in the same assembly, and Main and Book are in the same project. */
            Console.WriteLine(book.copiesInStock);
            #endregion

            #region Q3
            // Add a public string Title; field to Book. Set it and print it from Main.
            book.Title = "Clean Code";
            Console.WriteLine(book.Title);
            #endregion

            #region Q4

            // Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book, assign it Genre.Science, and print it. 
            book.Genre = Genre.Science;
            Console.WriteLine(book.Genre);
            #endregion

            #region Q5
            // Using the Genre enum above, print the underlying int value of Genre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int. 
            Console.WriteLine((int)Genre.Fiction);    // 0
            Console.WriteLine((int)Genre.NonFiction); // 1
            Console.WriteLine((int)Genre.Science);    // 2
            #endregion

            #region Q6
            // Given int genreNumber = 1;, cast it into a Genre value and print the result. 
            int genreNumber = 1;
            Genre fromNumber = (Genre)genreNumber;
            Console.WriteLine(fromNumber); // NonFiction
            #endregion

            #region Q7
            // Given Genre genre = Genre.Fiction;, convert it into a string using ToString() and print it. 
            Genre genre = Genre.Fiction;
            string genreName = genre.ToString();
            Console.WriteLine(genreName); // Fiction
            #endregion

            #region Q8
            // Given string genreText = "Science";, convert it into a Genre value using Enum.Parse() and print the result. 
            string genreText = "Science";
            Genre parsed = (Genre)Enum.Parse(typeof(Genre), genreText);
            Console.WriteLine(parsed); // Science
            #endregion

            #region Q9
            // Given string invalidText = "Mystery";, convert it into a Genre value using Enum.TryParse() and print the result. 
            string invalidText = "Mystery";
            if (Enum.TryParse(invalidText, out Genre result))
                Console.WriteLine(result);
            else
                Console.WriteLine("Unknown genre"); // Unknown genre
            #endregion  
        }
    }
}
