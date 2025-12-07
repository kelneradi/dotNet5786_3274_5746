namespace BO;

    internal class Exception
    {
        public class InvalidInputException : System.Exception
        {
            public InvalidInputException(string message) : base(message) { }
        }
    }
