using System.Threading.Tasks;
using GameModules.DataManagerAPI.Core;
using GameModules.DataManagerAPI.DTOs;
using Unity.Plastic.Newtonsoft.Json;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace GameModules.DataManagerAPI.Examples
{
    /// <summary>
    /// Example usage of DataManagerAPI
    /// Demonstrates how to use the internal API system
    /// </summary>
    public class DataManagerAPIExample : MonoBehaviour, IStartable
    {
        [Header("Configuration")]
        [SerializeField] private bool runExampleOnStart = true;
        [SerializeField] private string testProviderName = "ExampleDataProvider";
        
        private APIGateway _apiGateway;
        private GameModules.DataManager.DataManager _dataManager;
        
        [Inject]
        public void Construct(APIGateway apiGateway, GameModules.DataManager.DataManager dataManager)
        {
            _apiGateway = apiGateway;
            _dataManager = dataManager;
        }
        
        public void Start()
        {
            if (runExampleOnStart)
            {
                _ = RunExampleAsync();
            }
        }
        
        private async Task RunExampleAsync()
        {
            Debug.Log("[DataManagerAPIExample] Starting example...");
            
            try
            {
                // Example 1: Get all providers
                await ExampleGetProviders();
                
                // Example 2: Get data from a provider
                await ExampleGetData();
                
                // Example 3: Load data into a provider
                await ExampleLoadData();
                
                // Example 4: Update data in a provider
                await ExampleUpdateData();
                
                // Example 5: Clear data from a provider
                await ExampleClearData();
                
                Debug.Log("[DataManagerAPIExample] All examples completed successfully!");
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[DataManagerAPIExample] Example failed: {ex.Message}");
            }
        }
        
        /// <summary>
        /// Example: Get all registered providers
        /// </summary>
        private async Task ExampleGetProviders()
        {
            Debug.Log("[DataManagerAPIExample] Example 1: Getting all providers...");
            
            var response = await _apiGateway.GetAsync("datamanager", "providers");
            
            if (response.IsSuccess)
            {
                Debug.Log($"[DataManagerAPIExample] Providers: {response.Data}");
            }
            else
            {
                Debug.LogError($"[DataManagerAPIExample] Failed to get providers: {response.Message}");
            }
        }
        
        /// <summary>
        /// Example: Get data from a specific provider
        /// </summary>
        private async Task ExampleGetData()
        {
            Debug.Log($"[DataManagerAPIExample] Example 2: Getting data from {testProviderName}...");
            
            var response = await _apiGateway.GetAsync("datamanager", $"data/{testProviderName}");
            
            if (response.IsSuccess)
            {
                Debug.Log($"[DataManagerAPIExample] Data from {testProviderName}: {response.Data}");
            }
            else
            {
                Debug.LogWarning($"[DataManagerAPIExample] No data in {testProviderName}: {response.Message}");
            }
        }
        
        /// <summary>
        /// Example: Load data into a provider
        /// </summary>
        private async Task ExampleLoadData()
        {
            Debug.Log($"[DataManagerAPIExample] Example 3: Loading data into {testProviderName}...");
            
            // Create sample data
            var sampleData = new
            {
                playerName = "TestPlayer",
                level = 10,
                experience = 1500,
                items = new[] { "sword", "shield", "potion" }
            };
            
            var jsonData = JsonConvert.SerializeObject(sampleData);
            
            var response = await _apiGateway.CallAsync("datamanager", $"data/{testProviderName}", jsonData);
            
            if (response.IsSuccess)
            {
                Debug.Log($"[DataManagerAPIExample] Successfully loaded data into {testProviderName}");
            }
            else
            {
                Debug.LogError($"[DataManagerAPIExample] Failed to load data: {response.Message}");
            }
        }
        
        /// <summary>
        /// Example: Update data in a provider
        /// </summary>
        private async Task ExampleUpdateData()
        {
            Debug.Log($"[DataManagerAPIExample] Example 4: Updating data in {testProviderName}...");
            
            // Create updated data
            var updatedData = new
            {
                playerName = "TestPlayer",
                level = 15,
                experience = 2500,
                items = new[] { "sword", "shield", "potion", "armor" }
            };
            
            var jsonData = JsonConvert.SerializeObject(updatedData);
            
            var response = await _apiGateway.PutAsync("datamanager", $"data/{testProviderName}", jsonData);
            
            if (response.IsSuccess)
            {
                Debug.Log($"[DataManagerAPIExample] Successfully updated data in {testProviderName}");
                Debug.Log($"[DataManagerAPIExample] Updated data: {response.Data}");
            }
            else
            {
                Debug.LogError($"[DataManagerAPIExample] Failed to update data: {response.Message}");
            }
        }
        
        /// <summary>
        /// Example: Clear data from a provider
        /// </summary>
        private async Task ExampleClearData()
        {
            Debug.Log($"[DataManagerAPIExample] Example 5: Clearing data from {testProviderName}...");
            
            var response = await _apiGateway.DeleteAsync("datamanager", $"data/{testProviderName}");
            
            if (response.IsSuccess)
            {
                Debug.Log($"[DataManagerAPIExample] Successfully cleared data from {testProviderName}");
            }
            else
            {
                Debug.LogError($"[DataManagerAPIExample] Failed to clear data: {response.Message}");
            }
        }
        
        /// <summary>
        /// Manual method to run examples (can be called from UI button)
        /// </summary>
        [ContextMenu("Run Examples")]
        public void RunExamples()
        {
            _ = RunExampleAsync();
        }
        
        /// <summary>
        /// Example of using DTOs for type-safe API calls
        /// </summary>
        public async Task<ProviderListResponseDto> GetProvidersWithDTO()
        {
            var response = await _apiGateway.GetAsync("datamanager", "providers");
            
            if (response.IsSuccess)
            {
                var providers = JsonConvert.DeserializeObject<ProviderInfoDto[]>(response.Data);
                return new ProviderListResponseDto
                {
                    Providers = new System.Collections.Generic.List<ProviderInfoDto>(providers),
                    TotalCount = providers.Length,
                    Message = "Providers retrieved successfully"
                };
            }
            
            return new ProviderListResponseDto
            {
                Providers = new System.Collections.Generic.List<ProviderInfoDto>(),
                TotalCount = 0,
                Message = response.Message
            };
        }
    }
}
