namespace TestStore.Parfois.Application.Common;

public class Result<T>
{
    public bool IsSuccess { get; }
    public T Value { get; }
    public string Error { get; }

    private Result(bool isSuccess, T value, string error)
    {
        IsSuccess = isSuccess;
        Value = value;
        Error = error;
    }

    public static Result<T> Ok(T value)
    {
        return new Result<T>(true, value, "");
    }

    public static Result<T> Fail(string error)
    {
        return new Result<T>(false, default!, error);
    }
}

public class Result
{
    public bool IsSuccess { get; }
    public string Error { get; }

    private Result(bool isSuccess, string error)
    {
        IsSuccess = isSuccess;
        Error = error;
    }

    public static Result Ok()
    {
        return new Result(true, "");
    }

    public static Result Fail(string error)
    {
        return new Result(false, error);
    }
}
