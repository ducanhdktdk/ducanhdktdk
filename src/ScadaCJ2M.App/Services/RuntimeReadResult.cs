namespace ScadaCJ2M.App.Services;

public sealed record RuntimeReadResult(bool IsSuccess, string Value, string Message)
{
    public static RuntimeReadResult Success(object? value, string message)
    {
        return new RuntimeReadResult(true, Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty, message);
    }

    public static RuntimeReadResult Failure(string message)
    {
        return new RuntimeReadResult(false, string.Empty, message);
    }
}
