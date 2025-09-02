using System.Collections.Generic;

namespace GameModules.DataManagerAPI.DTOs
{
    /// <summary>
    /// DTO for provider information
    /// </summary>
    public class ProviderInfoDto
    {
        public string Name { get; set; }
        public bool HasData { get; set; }
        public bool IsRegistered { get; set; }
    }
    
    /// <summary>
    /// DTO for provider list response
    /// </summary>
    public class ProviderListResponseDto
    {
        public List<ProviderInfoDto> Providers { get; set; }
        public int TotalCount { get; set; }
        public string Message { get; set; }
    }
    
    /// <summary>
    /// DTO for data operation request
    /// </summary>
    public class DataOperationRequestDto
    {
        public string ProviderName { get; set; }
        public string Data { get; set; }
        public Dictionary<string, object> Parameters { get; set; }
    }
    
    /// <summary>
    /// DTO for data operation response
    /// </summary>
    public class DataOperationResponseDto
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string Data { get; set; }
        public string Error { get; set; }
    }
    
    /// <summary>
    /// DTO for bulk data operations
    /// </summary>
    public class BulkDataOperationDto
    {
        public List<string> ProviderNames { get; set; }
        public string Operation { get; set; } // "load", "save", "clear"
        public string Data { get; set; }
    }
    
    /// <summary>
    /// DTO for bulk operation response
    /// </summary>
    public class BulkOperationResponseDto
    {
        public int TotalOperations { get; set; }
        public int SuccessfulOperations { get; set; }
        public int FailedOperations { get; set; }
        public List<DataOperationResponseDto> Results { get; set; }
        public string Message { get; set; }
    }
}
