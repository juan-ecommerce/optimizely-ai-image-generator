using AIImageGenerator.Services;
using Microsoft.Extensions.DependencyInjection;

namespace AIImageGenerator.Initialization
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddAIImageGenerator(this IServiceCollection services)
        {
            services.AddHttpClient();
            services.AddTransient<IAIImageGeneratorService, AIImageGeneratorService>();
            
            return services;
        }
    }
}
