using System;

namespace BO;



public class InvalidInputException : System.Exception
{
    public InvalidInputException(string message) : base(message) { }
    public InvalidInputException(string message, System.Exception innerException)
        : base(message, innerException) { }
}


public class BlDoesNotExistException : System.Exception
{
    public BlDoesNotExistException(string? message) : base(message) { }
    public BlDoesNotExistException(string message, System.Exception innerException)
        : base(message, innerException) { }
}


public class BlAlreadyExistsException : System.Exception
{
    public BlAlreadyExistsException(string? message) : base(message) { }
    public BlAlreadyExistsException(string message, System.Exception innerException)
        : base(message, innerException) { }
}



public class BLTemporaryNotAvailableException : System.Exception
{
    
    public BLTemporaryNotAvailableException() : base() { }
    public BLTemporaryNotAvailableException(string? message) : base(message) { }
    public BLTemporaryNotAvailableException(string? message, System.Exception? innerException)
        : base(message, innerException) { }
}


public class BlConfigException : System.Exception
{
 
    public BlConfigException(string? message) : base(message) { }
    public BlConfigException(string message, System.Exception innerException)
        : base(message, innerException) { }
}
public class BlNullPropertyException : System.Exception
{
    public BlNullPropertyException(string? message) : base(message) { }
}