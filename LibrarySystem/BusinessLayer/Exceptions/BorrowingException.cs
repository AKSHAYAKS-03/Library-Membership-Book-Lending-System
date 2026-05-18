namespace BusinessLayer.Exceptions
{
    public class BorrowingException : Exception
    {
        public BorrowingException() : base("Borrowing failed.")
        {
        }

        public BorrowingException(string message) : base(message)
        {
        }

        public BorrowingException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
 