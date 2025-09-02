using System.Threading.Tasks;

namespace GameModules.DataManagerAPI.Models
{
    /// <summary>
    /// Base interface for API controllers
    /// </summary>
    public interface IAPIController
    {
        /// <summary>
        /// Handle an API request
        /// </summary>
        /// <param name="request">The API request</param>
        /// <returns>API response</returns>
        Task<APIResponse> HandleRequestAsync(APIRequest request);
        
        /// <summary>
        /// Get the module name this controller handles
        /// </summary>
        string ModuleName { get; }
    }
}
