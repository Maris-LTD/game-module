using System.Collections.Generic;

namespace GameModules.DataManagerAPI.Models
{
    /// <summary>
    /// Represents an internal API request
    /// </summary>
    public class APIRequest
    {
        /// <summary>
        /// HTTP method (GET, POST, PUT, DELETE)
        /// </summary>
        public string Method { get; set; }
        
        /// <summary>
        /// API path (e.g., "/data/PlayerStatsProvider")
        /// </summary>
        public string Path { get; set; }
        
        /// <summary>
        /// Request body as JSON string
        /// </summary>
        public string Body { get; set; }
        
        /// <summary>
        /// Request headers
        /// </summary>
        public Dictionary<string, string> Headers { get; set; } = new();
        
        /// <summary>
        /// Query parameters
        /// </summary>
        public Dictionary<string, string> QueryParams { get; set; } = new();
        
        /// <summary>
        /// Path parameters (e.g., provider name from path)
        /// </summary>
        public Dictionary<string, string> PathParams { get; set; } = new();
        
        /// <summary>
        /// Client ID for tracking requests
        /// </summary>
        public string ClientId { get; set; }
        
        /// <summary>
        /// Request timestamp
        /// </summary>
        public System.DateTime Timestamp { get; set; } = System.DateTime.Now;
        
        /// <summary>
        /// Extract provider name from path
        /// </summary>
        public string GetProviderName()
        {
            if (string.IsNullOrEmpty(Path)) return null;
            
            var parts = Path.Split('/');
            if (parts.Length >= 3 && parts[1] == "data")
            {
                return parts[2];
            }
            return null;
        }
        
        /// <summary>
        /// Extract action from path
        /// </summary>
        public string GetAction()
        {
            if (string.IsNullOrEmpty(Path)) return null;
            
            var parts = Path.Split('/');
            if (parts.Length >= 4)
            {
                return parts[3];
            }
            return null;
        }
    }
}
