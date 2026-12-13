using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPROGRAM.Shared.Responses
{
    // Common base – sob response e same shape
    public abstract class BaseResponse
    {
        public bool Success { get; protected set; }
        public string? Message { get; set; }
        public List<string>? Errors { get; set; }
    }

    // Success case (generic)
    public class SuccessResponse<T> : BaseResponse
    {
        public T? Data { get; set; }

        public SuccessResponse(T? data, string? message = null)
        {
            Success = true;
            Message = message;
            Data = data;
        }
    }

    // Failure case (no Data needed usually)
    public class FailureResponse : BaseResponse
    {
        public FailureResponse(string message, List<string>? errors = null)
        {
            Success = false;
            Message = message;
            Errors = errors;
        }
    }

    // Helper static factory – shortcut methods
    public static class Response
    {
        public static SuccessResponse<T> Ok<T>(T data, string? message = null)
            => new SuccessResponse<T>(data, message);

        public static FailureResponse Fail(string message, List<string>? errors = null)
            => new FailureResponse(message, errors);
    }
}
