using Shared.Errors;

namespace Shared.Result;

//TODO: Create Mapping extensiong, from Result<> to Result
public class Result
{
    public bool IsSuccess { get; private set; }
    public bool IsFailure { get; private set; }
    
    public Error? Error { get; private set; }
    
    protected Result(Error? error)
    {
        if (error == null)
        {
            IsSuccess = true;
            IsFailure = false;
        }
        else
        {
            IsSuccess = false;
            IsFailure = true;
        }
        
        Error  = error;
    }

    public static Result Success() => new Result(null);
    public static Result Failure(Error? error) => new Result(error);
}

public class Result<T> : Result
{
    private readonly T? _value;

    public T? Value
    {
        get
        {
            if (IsFailure) throw new InvalidOperationException("Неможливо отримати значення, бо результат = false");
            
            return _value;
        }
    }
    
    protected Result(Error? error, T? value) : base(error)
    {
        _value = value;
    }

    public static Result<T> Success(T value) => new Result<T>(null, value);
    public static Result<T> Failure(Error? error) => new Result<T>(error, default);
}