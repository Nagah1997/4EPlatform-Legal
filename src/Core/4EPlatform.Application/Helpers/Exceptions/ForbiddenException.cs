using Status = _4EPlatform.Domain.Status;

namespace _4EPlatform.Application.Helpers.Exceptions
{
    public class ForbiddenException : ApplicationException
    {
        public ForbiddenException(string message)
            : base(message, Status.Forbidden) 
        {
        }
    }
}