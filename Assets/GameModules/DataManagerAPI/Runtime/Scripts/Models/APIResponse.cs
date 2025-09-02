using System.Collections.Generic;

namespace GameModules.DataManagerAPI.Models
{
    /// <summary>
    /// Represents an internal API response
    /// </summary>
    public class APIResponse
    {
        /// <summary>
        /// Whether the request was successful
        /// </summary>
        public bool IsSuccess { get; set; }
        
        /// <summary>
        /// Response message
        /// </summary>
        public string Message { get; set; }
        
        /// <summary>
        /// Response data as JSON string
        /// </summary>
        public string Data { get; set; }
        
        /// <summary>
        /// HTTP status code
        /// </summary>
        public int StatusCode { get; set; }
        
        /// <summary>
        /// Response headers
        /// </summary>
        public Dictionary<string, string> Headers { get; set; } = new();
        
        /// <summary>
        /// Response timestamp
        /// </summary>
        public System.DateTime Timestamp { get; set; } = System.DateTime.Now;
        
        /// <summary>
        /// Request processing duration in milliseconds
        /// </summary>
        public double DurationMs { get; set; }
        
        /// <summary>
        /// Create a successful response
        /// </summary>
        public static APIResponse Success(string data = null, string message = "Success")
        {
            return new APIResponse
            {
                IsSuccess = true,
                StatusCode = 200,
                Message = message,
                Data = data
            };
        }
        
        /// <summary>
        /// Create an error response
        /// </summary>
        public static APIResponse Error(string message, int statusCode = 500, string data = null)
        {
            return new APIResponse
            {
                IsSuccess = false,
                StatusCode = statusCode,
                Message = message,
                Data = data
            };
        }
        
        /// <summary>
        /// Create a not found response
        /// </summary>
        public static APIResponse NotFound(string message = "Resource not found")
        {
            return new APIResponse
            {
                IsSuccess = false,
                StatusCode = 404,
                Message = message
            };
        }
        
        /// <summary>
        /// Create a bad request response
        /// </summary>
        public static APIResponse BadRequest(string message = "Bad request")
        {
            return new APIResponse
            {
                IsSuccess = false,
                StatusCode = 400,
                Message = message
            };
        }
    }
}
