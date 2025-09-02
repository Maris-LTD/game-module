using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GameModules.DataManagerAPI.Models;
using UnityEngine;

namespace GameModules.DataManagerAPI.Core
{
    /// <summary>
    /// Routes API requests to appropriate controllers
    /// </summary>
    public class APIRouter
    {
        private readonly Dictionary<string, IAPIController> _controllers = new();
        
        /// <summary>
        /// Register a controller for a module
        /// </summary>
        public void RegisterController(IAPIController controller)
        {
            if (controller == null) throw new ArgumentNullException(nameof(controller));
            
            var moduleName = controller.ModuleName;
            if (string.IsNullOrEmpty(moduleName))
            {
                throw new ArgumentException("Controller module name cannot be null or empty");
            }
            
            _controllers[moduleName.ToLower()] = controller;
            Debug.Log($"[APIRouter] Registered controller for module: {moduleName}");
        }
        
        /// <summary>
        /// Unregister a controller
        /// </summary>
        public bool UnregisterController(string moduleName)
        {
            if (string.IsNullOrEmpty(moduleName)) return false;
            
            var removed = _controllers.Remove(moduleName.ToLower());
            if (removed)
            {
                Debug.Log($"[APIRouter] Unregistered controller for module: {moduleName}");
            }
            return removed;
        }
        
        /// <summary>
        /// Route a request to the appropriate controller
        /// </summary>
        public async Task<APIResponse> RouteRequestAsync(APIRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            
            try
            {
                var moduleName = ExtractModuleName(request.Path);
                if (string.IsNullOrEmpty(moduleName))
                {
                    return APIResponse.BadRequest("Invalid API path format");
                }
                
                if (!_controllers.TryGetValue(moduleName.ToLower(), out var controller))
                {
                    return APIResponse.NotFound($"No controller found for module: {moduleName}");
                }
                
                return await controller.HandleRequestAsync(request);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[APIRouter] Error routing request: {ex.Message}");
                return APIResponse.Error($"Routing error: {ex.Message}", 500);
            }
        }
        
        /// <summary>
        /// Extract module name from API path
        /// </summary>
        private string ExtractModuleName(string path)
        {
            if (string.IsNullOrEmpty(path)) return null;
            
            var parts = path.Split('/', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) return null;
            
            return parts[0];
        }
        
        /// <summary>
        /// Get all registered module names
        /// </summary>
        public List<string> GetRegisteredModules()
        {
            return new List<string>(_controllers.Keys);
        }
        
        /// <summary>
        /// Check if a module is registered
        /// </summary>
        public bool IsModuleRegistered(string moduleName)
        {
            if (string.IsNullOrEmpty(moduleName)) return false;
            return _controllers.ContainsKey(moduleName.ToLower());
        }
    }
}
