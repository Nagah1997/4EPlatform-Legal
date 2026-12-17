using Status = _4EPlatform.Domain.Status;

namespace _4EPlatform.Application.Helpers.Exceptions
{
    public class ApplicationException : Exception
    {
        public int StatusCode { get; }

        public ApplicationException(string message, Status status)
            : base(message)
        {
            StatusCode = (int)status;
        }
    }
}