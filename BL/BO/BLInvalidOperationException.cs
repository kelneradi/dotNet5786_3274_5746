
namespace BO
{
    [Serializable]
    internal class BLInvalidOperationException : Exception
    {
        public BLInvalidOperationException()
        {
        }

        public BLInvalidOperationException(string? message) : base(message)
        {
        }

        public BLInvalidOperationException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}