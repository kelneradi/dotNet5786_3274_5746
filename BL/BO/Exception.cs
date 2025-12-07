namespace BO
{
    public class BoException : System.Exception
    {
        public BoException(string message)
            : base(message) { }

        public BoException(string message, System.Exception innerException)
            : base(message, innerException) { }
    }

    public class InvalidInputException : BoException
    {
        public InvalidInputException(string message)
            : base(message) { }

        public InvalidInputException(string message, System.Exception innerException)
            : base(message, innerException) { }
    }
}
