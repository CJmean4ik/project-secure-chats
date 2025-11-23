namespace Shared.Extensions;

public static class ResultExtensions
{
    public static Result.Result<T> MapTo<T>(this Result.Result result, T? value = default)
    {
        if (result.IsFailure) return Result.Result<T>.Failure(result.Error);
        
        return Result.Result<T>.Success(value);
    }
}