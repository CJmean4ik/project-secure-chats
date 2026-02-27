using Shared.Result;

namespace Shared.Extensions;

public static class ResultExtensions
{
    public static Result.Result<T> MapTo<T>(this Result.Result result, T? value = default)
    {
        if (result.IsFailure) return Result.Result<T>.Failure(result.Error);
        
        return Result.Result<T>.Success(value);
    }

    public static Result.Result MapTo<T>(this Result<T> result)
    {
        if(result.IsFailure) return Result.Result.Failure(result.Error);
        
        return Result.Result.Success();
    }
}