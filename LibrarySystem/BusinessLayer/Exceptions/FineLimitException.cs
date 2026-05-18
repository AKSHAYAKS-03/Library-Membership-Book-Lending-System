namespace BusinessLayer.Exceptions
{
    public class FineLimitException : Exception
    {
        public FineLimitException() : base("Fine limit exceeded.")
        {
        }
 //used for custom messages

        public FineLimitException(string message) : base(message)
        {
        }
 //inner exception handling 
        public FineLimitException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}