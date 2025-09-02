using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GameModules.DataManagerAPI.Models;
using UnityEngine;

namespace GameModules.DataManagerAPI.Core
{
    /// <summary>
    /// Pipeline for processing API requests through middleware
    /// </summary>
    public class APIPipeline
    {
        private readonly List<IAPIMiddleware> _middlewares = new();
        private readonly Func<APIRequest, Task<APIResponse>> _finalHandler;
        
        public APIPipeline(Func<APIRequest, Task<APIResponse>> finalHandler)
        {
            _finalHandler = finalHandler ?? throw new ArgumentNullException(nameof(finalHandler));
        }
        
        /// <summary>
        /// Add middleware to the pipeline
        /// </summary>
        public APIPipeline AddMiddleware(IAPIMiddleware middleware)
        {
            if (middleware == null) throw new ArgumentNullException(nameof(middleware));
            _middlewares.Add(middleware);
            return this;
        }
        
        /// <summary>
        /// Process a request through the pipeline
        /// </summary>
        public async Task<APIResponse> ProcessRequestAsync(APIRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            
            var startTime = DateTime.Now;
            
            try
            {
                // Build the pipeline from the end to the beginning
                Func<APIRequest, Task<APIResponse>> pipeline = _finalHandler;
                
                for (int i = _middlewares.Count - 1; i >= 0; i--)
                {
                    var middleware = _middlewares[i];
                    var next = pipeline;
                    pipeline = async (req) => await middleware.ProcessAsync(req, next);
                }
                
                var response = await pipeline(request);
                
                // Calculate duration
                var duration = DateTime.Now - startTime;
                response.DurationMs = duration.TotalMilliseconds;
                
                return response;
            }
            catch (Exception ex)
            {
                Debug.LogError($"[APIPipeline] Error processing request: {ex.Message}");
                return APIResponse.Error($"Internal server error: {ex.Message}", 500);
            }
        }
        
        /// <summary>
        /// Get the number of middlewares in the pipeline
        /// </summary>
        public int MiddlewareCount => _middlewares.Count;
    }
}
