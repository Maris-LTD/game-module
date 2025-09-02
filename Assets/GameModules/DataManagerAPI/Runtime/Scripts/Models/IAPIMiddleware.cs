using System;
using System.Threading.Tasks;

namespace GameModules.DataManagerAPI.Models
{
    /// <summary>
    /// Interface for API middleware
    /// </summary>
    public interface IAPIMiddleware
    {
        /// <summary>
        /// Process the request through this middleware
        /// </summary>
        /// <param name="request">The API request</param>
        /// <param name="next">Next middleware in the pipeline</param>
        /// <returns>API response</returns>
        Task<APIResponse> ProcessAsync(APIRequest request, Func<APIRequest, Task<APIResponse>> next);
    }
}
