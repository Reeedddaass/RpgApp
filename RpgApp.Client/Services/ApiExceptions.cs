namespace RpgApp.Client.Services;

public class ApiException : Exception
{
    public ApiException(int statusCode, string message)
        : base(string.IsNullOrWhiteSpace(message) ? $"Request failed with status {statusCode}." : message)
    {
        StatusCode = statusCode;
    }

    public int StatusCode { get; }
}