namespace RpgApp.Client.Services;

public class ApiException : Exception
{
    public int StatusCode { get; }

    public ApiException(int statusCode, string message)
        : base(string.IsNullOrWhiteSpace(message) ? $"Request failed with status {statusCode}." : message)
    {
        StatusCode = statusCode;
    }
}