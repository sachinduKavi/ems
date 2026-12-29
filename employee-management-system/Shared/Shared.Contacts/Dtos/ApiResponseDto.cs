namespace Shared.Contacts.Dtos;

public class ApiResponseDto(int statusCode, string? message, object? data)
{
    public int StatusCode { get; set; } = statusCode;
    public string Message { get; set; } = message ?? DefaultMessage(statusCode);
    public object? Data { get; set; } = data;

    private static string DefaultMessage(int statusCode)
    {
        return statusCode switch
        {
            100 => "Continue",
            101 => "Switching Protocols",
            
            200 => "Request completed successfully.",
            201 => "Resource created successfully.",
            202 => "Request accepted for processing.",
            203 => "Non-authoritative information.",
            204 => "Request completed successfully. No content to return.",
            205 => "Reset content.",
            206 => "Partial content returned.",
            
            300 => "Multiple choices available.",
            301 => "Resource moved permanently.",
            302 => "Resource found at a different location.",
            303 => "See another resource.",
            304 => "Resource not modified.",
            307 => "Temporary redirect.",
            308 => "Permanent redirect.",
            
            400 => "Bad request. Please check your input.",
            401 => "Unauthorized. Authentication is required.",
            402 => "Payment required.",
            403 => "Forbidden. You do not have permission to access this resource.",
            404 => "The requested resource was not found.",
            405 => "HTTP method not allowed.",
            406 => "Requested format is not supported.",
            407 => "Proxy authentication required.",
            408 => "Request timed out.",
            409 => "Conflict. The request conflicts with the current resource state.",
            410 => "The requested resource is no longer available.",
            411 => "Content length is required.",
            412 => "Precondition failed.",
            413 => "Request payload is too large.",
            414 => "Request URI is too long.",
            415 => "Unsupported media type.",
            416 => "Requested range is not satisfiable.",
            417 => "Expectation failed.",
            418 => "I'm a teapot.",
            421 => "Misdirected request.",
            422 => "Unprocessable entity. Please check your input.",
            423 => "Resource is locked.",
            424 => "Failed dependency.",
            425 => "Too early to process the request.",
            426 => "Upgrade required.",
            428 => "Precondition required.",
            429 => "Too many requests. Please try again later.",
            431 => "Request headers are too large.",
            451 => "Resource unavailable for legal reasons.",
            
            500 => "Internal server error. Please try again later.",
            501 => "The requested functionality is not supported.",
            502 => "Bad gateway. The server received an invalid response.",
            503 => "Service temporarily unavailable. Please try again later.",
            504 => "Gateway timeout. The server took too long to respond.",
            505 => "HTTP version not supported.",
            506 => "Variant also negotiates.",
            507 => "Insufficient storage.",
            508 => "Loop detected.",
            510 => "Not extended.",
            511 => "Network authentication required.",

            _ => "An unexpected error occurred."
        };
    }
}