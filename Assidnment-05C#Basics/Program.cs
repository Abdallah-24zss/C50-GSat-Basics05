namespace Assidnment_05C_Basics
{
    class Book
    {
        private string password = "secret";
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1

            // Add a private string password = "secret"; field to a Book class.
            // Try to print it from Main (outside the class).
            // What happens, and why?

            Book book = new Book();

            // Console.WriteLine(book.password);
            // Compilation Error because password is private
            // and cannot be accessed outside the Book class.

            #endregion
        }
    }
}
