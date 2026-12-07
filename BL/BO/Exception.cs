namespace BO
{
    [Serializable]
    public class InvalidInputException : System.Exception
    {
        public InvalidInputException(string message) : base(message) { }
        public InvalidInputException(string message, System.Exception inner)
            : base(message, inner) { }
    }

    [Serializable]
    public class BLUnauthorizedException : System.Exception
    {
        public BLUnauthorizedException(string message) : base(message) { }
        public BLUnauthorizedException(string message, System.Exception inner)
            : base(message, inner) { }
    }

    [Serializable]
    public class BLNotFoundException : System.Exception
    {
        public BLNotFoundException(string message) : base(message) { }
        public BLNotFoundException(string message, System.Exception inner)
            : base(message, inner) { }
    }

    [Serializable]
    public class BLTemporaryNotAvailableException : System.Exception
    {
        public BLTemporaryNotAvailableException() { }
        public BLTemporaryNotAvailableException(string? message) : base(message) { }
        public BLTemporaryNotAvailableException(string? message, System.Exception? inner)
            : base(message, inner) { }
    }
}
