namespace BO;

    internal class Exception
    {
        public class InvalidInputException : System.Exception
        {
            public InvalidInputException(string message) : base(message) { }
        }
        internal class BLTemporaryNotAvailableException : System.Exception
        {
            public BLTemporaryNotAvailableException()
            {
            }

            public BLTemporaryNotAvailableException(string? message) : base(message)
            {
            }

            public BLTemporaryNotAvailableException(string? message, System.Exception? innerException) : base(message, innerException)
            {
            }
        }
    }
