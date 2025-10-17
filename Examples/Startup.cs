using AIImageGenerator.Initialization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace AIImageGenerator.Examples
{
    /// <summary>
    /// Example Startup.cs configuration for the customer's Optimizely site
    /// This shows how the extension integrates into an existing Optimizely Commerce 14 site
    /// </summary>
    public class ExampleStartup
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _webHostingEnvironment;

        public ExampleStartup(IConfiguration configuration, IWebHostEnvironment webHostingEnvironment)
        {
            _configuration = configuration;
            _webHostingEnvironment = webHostingEnvironment;
        }

        public void ConfigureServices(IServiceCollection services)
        {
            // Standard Optimizely CMS & Commerce configuration
            services.AddCmsAspNetIdentity<ApplicationUser>();
            services.AddMvc();
            services.AddCommerce();
            services.AddCms();

            // AI Image Generator Extension - automatically registered via InitializableModule
            // No additional configuration needed!
            // The extension registers itself via AIImageGeneratorInitialization class

            // Optional: Custom configuration
            services.Configure<AIImageGeneratorOptions>(
                _configuration.GetSection("AIImageGenerator"));

            // Your other services...
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapContent();
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
                
                // AI Image Generator API endpoints are automatically registered
                endpoints.MapControllers();
            });
        }
    }

    // Example options class (optional)
    public class AIImageGeneratorOptions
    {
        public string ApiKey { get; set; }
        public string Endpoint { get; set; }
    }

    // Placeholder for ApplicationUser
    public class ApplicationUser { }
}
