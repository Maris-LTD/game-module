using System;
using System.Threading.Tasks;
using GameModules.DataManagerAPI.Models;
using Unity.Plastic.Newtonsoft.Json;
using UnityEngine;
using VContainer;

namespace GameModules.DataManagerAPI.Core
{
    /// <summary>
    /// Central gateway for internal API calls
    /// </summary>
    public class APIGateway : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private bool enableLogging = true;
        [SerializeField] private bool enablePerformanceLogging = true;
        
        private APIRouter _router;
        private APIPipeline _pipeline;
        
        [Inject]
        public void Construct(APIRouter router)
        {
            _router = router;
            _pipeline = new APIPipeline(_router.RouteRequestAsync);
        }
        
        private void Awake()
        {
            if (_router == null)
            {
                _router = new APIRouter();
                _pipeline = new APIPipeline(_router.RouteRequestAsync);
            }
        }
        
        /// <summary>
        /// Register a controller
        /// </summary>
        public void RegisterController(IAPIController controller)
        {
            _router.RegisterController(controller);
        }
        
        /// <summary>
        /// Unregister a controller
        /// </summary>
        public bool UnregisterController(string moduleName)
        {
            return _router.UnregisterController(moduleName);
        }
        
        /// <summary>
        /// Add middleware to the pipeline
        /// </summary>
        public void AddMiddleware(IAPIMiddleware middleware)
        {
            _pipeline.AddMiddleware(middleware);
        }
        
        /// <summary>
        /// Make an internal API call
        /// </summary>
        public async Task<APIResponse> CallAsync(string moduleName, string action, object data = null)
        {
            var request = new APIRequest
            {
                Method = "POST",
                Path = $"/{moduleName}/{action}",
                Body = data != null ? JsonConvert.SerializeObject(data) : null,
                ClientId = Guid.NewGuid().ToString()
            };
            
            return await CallAsync(request);
        }
        
        /// <summary>
        /// Make an internal API call with custom request
        /// </summary>
        public async Task<APIResponse> CallAsync(APIRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            
            if (enableLogging)
            {
                Debug.Log($"[APIGateway] API Call: {request.Method} {request.Path}");
            }
            
            var response = await _pipeline.ProcessRequestAsync(request);
            
            if (enableLogging)
            {
                var logLevel = response.IsSuccess ? LogType.Log : LogType.Error;
                var message = $"[APIGateway] API Response: {response.StatusCode} - {response.Message}";
                
                if (enablePerformanceLogging)
                {
                    message += $" (Duration: {response.DurationMs:F2}ms)";
                }
                
                Debug.unityLogger.Log(logLevel, message);
            }
            
            return response;
        }
        
        /// <summary>
        /// Get data from a module (GET request)
        /// </summary>
        public async Task<APIResponse> GetAsync(string moduleName, string action, string queryParams = null)
        {
            var request = new APIRequest
            {
                Method = "GET",
                Path = $"/{moduleName}/{action}",
                ClientId = Guid.NewGuid().ToString()
            };
            
            if (!string.IsNullOrEmpty(queryParams))
            {
                request.QueryParams["q"] = queryParams;
            }
            
            return await CallAsync(request);
        }
        
        /// <summary>
        /// Update data in a module (PUT request)
        /// </summary>
        public async Task<APIResponse> PutAsync(string moduleName, string action, object data)
        {
            var request = new APIRequest
            {
                Method = "PUT",
                Path = $"/{moduleName}/{action}",
                Body = data != null ? JsonConvert.SerializeObject(data) : null,
                ClientId = Guid.NewGuid().ToString()
            };
            
            return await CallAsync(request);
        }
        
        /// <summary>
        /// Delete data from a module (DELETE request)
        /// </summary>
        public async Task<APIResponse> DeleteAsync(string moduleName, string action, object data = null)
        {
            var request = new APIRequest
            {
                Method = "DELETE",
                Path = $"/{moduleName}/{action}",
                Body = data != null ? JsonConvert.SerializeObject(data) : null,
                ClientId = Guid.NewGuid().ToString()
            };
            
            return await CallAsync(request);
        }
        
        /// <summary>
        /// Get all registered modules
        /// </summary>
        public System.Collections.Generic.List<string> GetRegisteredModules()
        {
            return _router.GetRegisteredModules();
        }
        
        /// <summary>
        /// Check if a module is registered
        /// </summary>
        public bool IsModuleRegistered(string moduleName)
        {
            return _router.IsModuleRegistered(moduleName);
        }
    }
}
