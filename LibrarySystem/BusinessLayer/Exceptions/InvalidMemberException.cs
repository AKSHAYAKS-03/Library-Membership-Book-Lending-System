namespace BusinessLayer.Exceptions
{
    public class InvalidMemberException : Exception
    {
        public InvalidMemberException() : base("Member is not found")
        {
        }
     
         //used for custom messages

        public InvalidMemberException(string message) : base(message)
        {
        }
        //inner exception handling - used to store the original error (inner exception) along with custom exception.
        public InvalidMemberException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}