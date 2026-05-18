namespace BusinessLayer.Exceptions
{
    public class DuplicateBorrowingException : Exception
    {
        public DuplicateBorrowingException() : base("This book is already borrowed.")
        {
        }

        //used for custom messages

        public DuplicateBorrowingException(string message) : base(message)
        {
        }

        //inner exception handling 

        public DuplicateBorrowingException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}