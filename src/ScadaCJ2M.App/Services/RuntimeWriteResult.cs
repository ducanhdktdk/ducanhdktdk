namespace ScadaCJ2M.App.Services;

public sealed record RuntimeWriteResult(bool IsSuccess, string Message)
{
    public static RuntimeWriteResult Success(string message)
    {
        return new RuntimeWriteResult(true, message);
    }

    public static RuntimeWriteResult Failure(string message)
    {
        return new RuntimeWriteResult(false, message);
    }
}
