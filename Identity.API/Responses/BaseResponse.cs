using Shared.Errors;

namespace Identity.API.Responses;

public class BaseResponse
{
    public string Message { get; set; }
    public bool IsSuccess { get; set; }
    public Error? Error { get; set; }

    public static BaseResponse CreateSuccess(string message = "")
    {
        return new BaseResponse()
        {
            Message = message == string.Empty ? "Успіх" : message,
            IsSuccess = true
        };
    }
    
    public static BaseResponse CreateError(Error error, string message = "")
    {
        return new BaseResponse()
        {
            Message = message == string.Empty ? "Помилка виконання запиту" : message,
            IsSuccess = false,
            Error = error
        };
    }
}


public class BaseResponse<TResult> : BaseResponse
{
    public TResult? Result { get; set; }

    public static BaseResponse<TResult> CreateSuccess(string message = "", TResult result = default(TResult))
    {
        return new BaseResponse<TResult>()
        {
            Message = message == string.Empty ? "Успіх" : message,
            Result = result,
            IsSuccess = true
        };
    }
}