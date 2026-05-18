namespace BusinessLayer.Exceptions
{
    public class BookNotFoundException : Exception
    {
        public BookNotFoundException() : base("Book or Book Copy is not found")
        {
        }
        //used for custom messages

        public BookNotFoundException(string message) : base(message)
        {
        }
        //inner exception handling - used to store the original error (inner exception) along with custom exception.
        public BookNotFoundException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}