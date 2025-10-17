using EPiServer.Framework;
using EPiServer.Framework.Initialization;
using EPiServer.ServiceLocation;
using Microsoft.Extensions.DependencyInjection;

namespace AIImageGenerator.Initialization
{
    [InitializableModule]
    [ModuleDependency(typeof(EPiServer.Web.InitializationModule))]
    public class AIImageGeneratorInitialization : IConfigurableModule
    {
        public void Initialize(InitializationEngine context)
        {
            // Module initialization logic if needed
        }

        public void Uninitialize(InitializationEngine context)
        {
            // Cleanup logic if needed
        }

        public void ConfigureContainer(ServiceConfigurationContext context)
        {
            context.Services.AddAIImageGenerator();
        }
    }
}
