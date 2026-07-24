namespace Authentication.Models.Response
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
        public int StatusCode { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string? CorrelationId { get; set; }

        // ============================================
        // SUCCESS RESPONSE METHODS
        // ============================================

        public static ApiResponse<T> SuccessResponse(T data, string message = "Success")
        {
            return new ApiResponse<T>
            {
                Success = true,
                Message = message,
                Data = data,
                StatusCode = 200,
                CorrelationId = Guid.NewGuid().ToString()
            };
        }

        public static ApiResponse<T> SuccessResponse(string message = "Success")
        {
            return new ApiResponse<T>
            {
                Success = true,
                Message = message,
                StatusCode = 200,
                CorrelationId = Guid.NewGuid().ToString()
            };
        }

        // ============================================
        // ERROR RESPONSE METHODS
        // ============================================

        public static ApiResponse<T> ErrorResponse(string message, int statusCode = 400)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                StatusCode = statusCode,
                CorrelationId = Guid.NewGuid().ToString()
            };
        }

        public static ApiResponse<T> ErrorResponse(string message, int statusCode, string correlationId)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                StatusCode = statusCode,
                CorrelationId = correlationId
            };
        }

        // ============================================
        // NOT FOUND RESPONSE
        // ============================================

        public static ApiResponse<T> NotFoundResponse(string message = "Resource not found")
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                StatusCode = 404,
                CorrelationId = Guid.NewGuid().ToString()
            };
        }

        // ============================================
        // UNAUTHORIZED RESPONSE
        // ============================================

        public static ApiResponse<T> UnauthorizedResponse(string message = "Unauthorized access")
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                StatusCode = 401,
                CorrelationId = Guid.NewGuid().ToString()
            };
        }

        // ============================================
        // FORBIDDEN RESPONSE
        // ============================================

        public static ApiResponse<T> ForbiddenResponse(string message = "Access forbidden")
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                StatusCode = 403,
                CorrelationId = Guid.NewGuid().ToString()
            };
        }

        // ============================================
        // CREATED RESPONSE
        // ============================================

        public static ApiResponse<T> CreatedResponse(T data, string message = "Resource created successfully")
        {
            return new ApiResponse<T>
            {
                Success = true,
                Message = message,
                Data = data,
                StatusCode = 201,
                CorrelationId = Guid.NewGuid().ToString()
            };
        }

        // ============================================
        // BAD REQUEST RESPONSE
        // ============================================

        public static ApiResponse<T> BadRequestResponse(string message = "Bad request")
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                StatusCode = 400,
                CorrelationId = Guid.NewGuid().ToString()
            };
        }

        // ============================================
        // INTERNAL SERVER ERROR RESPONSE
        // ============================================

        public static ApiResponse<T> InternalServerErrorResponse(string message = "Internal server error")
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                StatusCode = 500,
                CorrelationId = Guid.NewGuid().ToString()
            };
        }
    }

    // ============================================
    // NON-GENERIC API RESPONSE (for void responses)
    // ============================================

    public class ApiResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public int StatusCode { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string? CorrelationId { get; set; }
        public object? Data { get; set; }

        public static ApiResponse SuccessResponse(string message = "Success", object? data = null)
        {
            return new ApiResponse
            {
                Success = true,
                Message = message,
                Data = data,
                StatusCode = 200,
                CorrelationId = Guid.NewGuid().ToString()
            };
        }

        public static ApiResponse ErrorResponse(string message, int statusCode = 400, object? data = null)
        {
            return new ApiResponse
            {
                Success = false,
                Message = message,
                Data = data,
                StatusCode = statusCode,
                CorrelationId = Guid.NewGuid().ToString()
            };
        }

        public static ApiResponse NotFoundResponse(string message = "Resource not found")
        {
            return new ApiResponse
            {
                Success = false,
                Message = message,
                StatusCode = 404,
                CorrelationId = Guid.NewGuid().ToString()
            };
        }

        public static ApiResponse CreatedResponse(string message = "Resource created successfully", object? data = null)
        {
            return new ApiResponse
            {
                Success = true,
                Message = message,
                Data = data,
                StatusCode = 201,
                CorrelationId = Guid.NewGuid().ToString()
            };
        }
    }
}