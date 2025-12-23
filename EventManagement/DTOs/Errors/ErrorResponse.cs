namespace EventManagement.DTOs.Errors;

public class ErrorResponse
{
    public string Message { get; set; } = string.Empty;
    public string ErrorCode { get; set; } = string.Empty;
    public int StatusCode { get; set; }
    public DateTime Timestamp { get; set; }
    
    public Dictionary<string, string[]>? Details { get; set; } 
}