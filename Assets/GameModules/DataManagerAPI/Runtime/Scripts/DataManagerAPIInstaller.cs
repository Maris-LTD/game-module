using GameModules.DataManagerAPI.Core;
using GameModules.DataManagerAPI.Controllers;
using GameModules.DataManagerAPI.Models;
using VContainer;
using VContainer.Unity;

namespace GameModules.DataManagerAPI
{
    /// <summary>
    /// VContainer installer for DataManagerAPI module
    /// </summary>
    public class DataManagerAPIInstaller : IInstaller
    {
        public void Install(IContainerBuilder builder)
        {
            // Register core components
            builder.Register<APIRouter>(Lifetime.Singleton);
            builder.Register<APIGateway>(Lifetime.Singleton);
            
            // Register controllers
            builder.Register<DataManagerAPIController>(Lifetime.Singleton);
            
            // Register example (optional)
            builder.RegisterEntryPoint<Examples.DataManagerAPIExample>();
        }
    }
    
    /// <summary>
    /// Extension methods for easy registration
    /// </summary>
    public static class DataManagerAPIInstallerExtensions
    {
        /// <summary>
        /// Add DataManagerAPI to the container
        /// </summary>
        public static void AddDataManagerAPI(this IContainerBuilder builder)
        {
            builder.Register<DataManagerAPIInstaller>(Lifetime.Singleton);
        }
    }
}
