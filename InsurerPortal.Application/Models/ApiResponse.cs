namespace InsurerPortal.Application.Models;

public sealed record ApiResponse<T>(string Status, string Message, T Data)
{
    public static ApiResponse<T> Success(T data, string message = "Request completed successfully.") =>
        new("success", message, data);
}
