

using System.Net;

namespace LeaveManagementSystem.Exceptions;

public class LeaveManagementException : Exception
{
    public HttpStatusCode StatusCode { get; }

    public LeaveManagementException(string message, HttpStatusCode statusCode = HttpStatusCode.BadRequest) 
        : base(message)
    {
        StatusCode = statusCode;
    }
}