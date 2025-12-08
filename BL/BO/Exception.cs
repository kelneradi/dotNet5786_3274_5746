namespace BO
{
    [Serializable]
    public class InvalidInputException : System.Exception
    {
        public InvalidInputException(string message) : base(message) { }
    }

    [Serializable]
    public class BLUnauthorizedException : System.Exception
    {
        public BLUnauthorizedException(string message) : base(message) { }
    }

    [Serializable]
    public class BLTemporaryNotAvailableException : System.Exception
    {
        public BLTemporaryNotAvailableException(string? message) : base(message) { }

        public BLTemporaryNotAvailableException(string? message, System.Exception? innerException)
            : base(message, innerException) { }
    }
}
