using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GameModules.DataManagerAPI.Models;
using Unity.Plastic.Newtonsoft.Json;
using UnityEngine;
using VContainer;

namespace GameModules.DataManagerAPI.Controllers
{
    /// <summary>
    /// API Controller for DataManager module
    /// Provides RESTful endpoints for data operations
    /// </summary>
    public class DataManagerAPIController : IAPIController
    {
        public string ModuleName => "datamanager";
        
        private GameModules.DataManager.DataManager _dataManager;
        
        [Inject]
        public void Construct(GameModules.DataManager.DataManager dataManager)
        {
            _dataManager = dataManager;
        }
        
        public async Task<APIResponse> HandleRequestAsync(APIRequest request)
        {
            if (_dataManager == null)
            {
                return APIResponse.Error("DataManager not available", 503);
            }
            
            try
            {
                var path = request.Path?.ToLower() ?? "";
                var method = request.Method?.ToUpper() ?? "";
                
                // Route based on path and method
                if (path.StartsWith("/datamanager/data/"))
                {
                    return await HandleDataRequestAsync(request, method, path);
                }
                else if (path.StartsWith("/datamanager/providers"))
                {
                    return await HandleProvidersRequestAsync(request, method);
                }
                else
                {
                    return APIResponse.NotFound("Endpoint not found");
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"[DataManagerAPIController] Error handling request: {ex.Message}");
                return APIResponse.Error($"Controller error: {ex.Message}", 500);
            }
        }
        
        private async Task<APIResponse> HandleDataRequestAsync(APIRequest request, string method, string path)
        {
            var providerName = ExtractProviderName(path);
            if (string.IsNullOrEmpty(providerName))
            {
                return APIResponse.BadRequest("Provider name is required");
            }
            
            switch (method)
            {
                case "GET":
                    return await GetDataAsync(providerName);
                    
                case "POST":
                    return await LoadDataAsync(providerName, request.Body);
                    
                case "PUT":
                    return await UpdateDataAsync(providerName, request.Body);
                    
                case "DELETE":
                    return await DeleteDataAsync(providerName);
                    
                default:
                    return APIResponse.BadRequest($"Method {method} not supported for data operations");
            }
        }
        
        private async Task<APIResponse> HandleProvidersRequestAsync(APIRequest request, string method)
        {
            switch (method)
            {
                case "GET":
                    return await GetProvidersAsync();
                    
                default:
                    return APIResponse.BadRequest($"Method {method} not supported for providers");
            }
        }
        
        /// <summary>
        /// GET /datamanager/data/{providerName}
        /// Get data from a specific provider
        /// </summary>
        private async Task<APIResponse> GetDataAsync(string providerName)
        {
            try
            {
                if (!_dataManager.IsProviderRegistered(providerName))
                {
                    return APIResponse.NotFound($"Provider '{providerName}' not found");
                }
                
                var data = _dataManager.GetData(providerName);
                if (data == null)
                {
                    return APIResponse.Success(null, "No data available");
                }
                
                var jsonData = JsonConvert.SerializeObject(data, Formatting.Indented);
                return APIResponse.Success(jsonData, "Data retrieved successfully");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[DataManagerAPIController] Error getting data from {providerName}: {ex.Message}");
                return APIResponse.Error($"Failed to get data: {ex.Message}", 500);
            }
        }
        
        /// <summary>
        /// POST /datamanager/data/{providerName}
        /// Load data into a specific provider
        /// </summary>
        private async Task<APIResponse> LoadDataAsync(string providerName, string jsonData)
        {
            try
            {
                if (!_dataManager.IsProviderRegistered(providerName))
                {
                    return APIResponse.NotFound($"Provider '{providerName}' not found");
                }
                
                if (string.IsNullOrEmpty(jsonData))
                {
                    return APIResponse.BadRequest("Data is required for loading");
                }
                
                var success = _dataManager.LoadData(providerName, jsonData);
                if (success)
                {
                    return APIResponse.Success(null, "Data loaded successfully");
                }
                else
                {
                    return APIResponse.Error("Failed to load data", 400);
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"[DataManagerAPIController] Error loading data into {providerName}: {ex.Message}");
                return APIResponse.Error($"Failed to load data: {ex.Message}", 500);
            }
        }
        
        /// <summary>
        /// PUT /datamanager/data/{providerName}
        /// Update data in a specific provider
        /// </summary>
        private async Task<APIResponse> UpdateDataAsync(string providerName, string jsonData)
        {
            try
            {
                if (!_dataManager.IsProviderRegistered(providerName))
                {
                    return APIResponse.NotFound($"Provider '{providerName}' not found");
                }
                
                if (string.IsNullOrEmpty(jsonData))
                {
                    return APIResponse.BadRequest("Data is required for updating");
                }
                
                // For update, we first load the new data, then save it
                var loadSuccess = _dataManager.LoadData(providerName, jsonData);
                if (!loadSuccess)
                {
                    return APIResponse.Error("Failed to update data", 400);
                }
                
                var savedData = _dataManager.SaveData(providerName);
                if (savedData != null)
                {
                    var jsonSavedData = JsonConvert.SerializeObject(savedData, Formatting.Indented);
                    return APIResponse.Success(jsonSavedData, "Data updated successfully");
                }
                else
                {
                    return APIResponse.Error("Failed to save updated data", 500);
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"[DataManagerAPIController] Error updating data in {providerName}: {ex.Message}");
                return APIResponse.Error($"Failed to update data: {ex.Message}", 500);
            }
        }
        
        /// <summary>
        /// DELETE /datamanager/data/{providerName}
        /// Clear data from a specific provider
        /// </summary>
        private async Task<APIResponse> DeleteDataAsync(string providerName)
        {
            try
            {
                if (!_dataManager.IsProviderRegistered(providerName))
                {
                    return APIResponse.NotFound($"Provider '{providerName}' not found");
                }
                
                _dataManager.ClearData(providerName);
                return APIResponse.Success(null, "Data cleared successfully");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[DataManagerAPIController] Error clearing data from {providerName}: {ex.Message}");
                return APIResponse.Error($"Failed to clear data: {ex.Message}", 500);
            }
        }
        
        /// <summary>
        /// GET /datamanager/providers
        /// Get list of all registered providers
        /// </summary>
        private async Task<APIResponse> GetProvidersAsync()
        {
            try
            {
                var providers = _dataManager.GetRegisteredProviders();
                var providerInfo = new List<object>();
                
                foreach (var provider in providers)
                {
                    var hasData = _dataManager.HasData(provider);
                    providerInfo.Add(new
                    {
                        name = provider,
                        hasData = hasData,
                        isRegistered = true
                    });
                }
                
                var jsonData = JsonConvert.SerializeObject(providerInfo, Formatting.Indented);
                return APIResponse.Success(jsonData, "Providers retrieved successfully");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[DataManagerAPIController] Error getting providers: {ex.Message}");
                return APIResponse.Error($"Failed to get providers: {ex.Message}", 500);
            }
        }
        
        /// <summary>
        /// Extract provider name from path
        /// </summary>
        private string ExtractProviderName(string path)
        {
            if (string.IsNullOrEmpty(path)) return null;
            
            var parts = path.Split('/', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 3 && parts[1] == "data")
            {
                return parts[2];
            }
            
            return null;
        }
    }
}
