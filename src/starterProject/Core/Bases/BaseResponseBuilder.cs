namespace ArchForge.Core.Bases;

public static class BaseResponseBuilder
{
    public static BaseResponse<T> Success<T>(T data)
    {
        return new BaseResponse<T>
        {
            Success = true,
            StatusCode = 200,
            Data = data
        };
    }

    public static BaseResponse<object> Success(string message)
    {
        return new BaseResponse<object>
        {
            Success = true,
            StatusCode = 200,
            Message = message
        };
    }

    public static BaseResponse<object> Fail(string message, int statusCode)
    {
        return new BaseResponse<object>
        {
            Success = false,
            StatusCode = statusCode,
            Message = message
        };
    }
}
