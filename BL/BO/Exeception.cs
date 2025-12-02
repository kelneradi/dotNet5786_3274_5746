namespace BO
{
    internal class Exeception
    {
        public class InvalidInputException : Exception
        {
            public InvalidInputException(string message) : base(message) { }
        }
    }
}