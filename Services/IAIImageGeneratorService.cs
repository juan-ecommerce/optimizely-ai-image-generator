using AIImageGenerator.Models;
using System.Threading.Tasks;

namespace AIImageGenerator.Services
{
    public interface IAIImageGeneratorService
    {
        Task<ImageGenerationResponse> GenerateImageAsync(ImageGenerationRequest request);
    }
}
