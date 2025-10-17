using AIImageGenerator.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AIImageGenerator.Services
{
    public class AIImageGeneratorService : IAIImageGeneratorService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AIImageGeneratorService> _logger;

        public AIImageGeneratorService(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            ILogger<AIImageGeneratorService> logger)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<ImageGenerationResponse> GenerateImageAsync(ImageGenerationRequest request)
        {
            try
            {
                var apiKey = _configuration["AIImageGenerator:ApiKey"];
                if (string.IsNullOrEmpty(apiKey))
                {
                    _logger.LogError("AIImageGenerator API key not configured");
                    return new ImageGenerationResponse
                    {
                        Success = false,
                        ErrorMessage = "API key not configured. Please add AIImageGenerator:ApiKey to appsettings.json"
                    };
                }

                var endpoint = _configuration["AIImageGenerator:Endpoint"] 
                    ?? "https://avance-ecommerce.app.n8n.cloud/webhook/item_image_creator";

                var payload = new
                {
                    item_image_url = request.ItemImageUrl,
                    item_name = request.ItemName ?? string.Empty,
                    item_description = request.ItemDescription ?? string.Empty,
                    item_info = request.ItemInfo ?? string.Empty,
                    item_product_number = request.ItemProductNumber ?? string.Empty,
                    item_supplier = request.ItemSupplier ?? string.Empty,
                    image_combine_url = request.ImageCombineUrl,
                    image_combine_prompt = request.ImageCombinePrompt
                };

                var jsonPayload = JsonSerializer.Serialize(payload, new JsonSerializerOptions
                {
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                });

                var client = _httpClientFactory.CreateClient();
                var httpRequest = new HttpRequestMessage(HttpMethod.Post, endpoint)
                {
                    Content = new StringContent(jsonPayload, Encoding.UTF8, "application/json")
                };

                httpRequest.Headers.Add("Authorization", $"API-key {apiKey}");

                _logger.LogInformation("Sending image generation request to {Endpoint}", endpoint);

                var response = await client.SendAsync(httpRequest);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Image generation failed: {StatusCode} - {Error}", 
                        response.StatusCode, errorContent);
                    
                    return new ImageGenerationResponse
                    {
                        Success = false,
                        ErrorMessage = $"API request failed: {response.StatusCode}"
                    };
                }

                var responseContent = await response.Content.ReadAsStringAsync();
                var n8nResponses = JsonSerializer.Deserialize<N8nResponse[]>(responseContent);

                var imageUrl = n8nResponses?.FirstOrDefault()?.CombinedImage 
                    ?? n8nResponses?.FirstOrDefault()?.ConvertedImage;

                if (string.IsNullOrEmpty(imageUrl))
                {
                    _logger.LogWarning("No image URL in response");
                    return new ImageGenerationResponse
                    {
                        Success = false,
                        ErrorMessage = "No image URL returned from API"
                    };
                }

                _logger.LogInformation("Image generated successfully: {ImageUrl}", imageUrl);

                return new ImageGenerationResponse
                {
                    Success = true,
                    ImageUrl = imageUrl
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating image");
                return new ImageGenerationResponse
                {
                    Success = false,
                    ErrorMessage = $"Error: {ex.Message}"
                };
            }
        }
    }
}
