namespace DO;

[Serializable]
public class DalDoesNotExistException : Exception
{
    public DalDoesNotExistException(string? message) : base(message) { }
}

public class DalAlreadyExistsException : Exception
{
    public DalAlreadyExistsException(string? message) : base(message) { }
}

public class DalNotFoundException : Exception
{
    public DalNotFoundException(string? message) : base(message) { }
}

public class DalCanNotBenullException : Exception
{
    public DalCanNotBenullException(string? message) : base(message) { }
}

public class DalFormatException : Exception
{
    public DalFormatException(string? message) : base(message) { }
}

public class DalArgumentException : Exception
{
    public DalArgumentException(string? message) : base(message) { }
}

public class DalXMLFileLoadCreateException : Exception
{
    public DalXMLFileLoadCreateException(string? message) : base(message) { }
}

