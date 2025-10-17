using AIImageGenerator.Models;
using AIImageGenerator.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AIImageGenerator.Controllers
{
    [Route("api/aiimagegenerator")]
    [ApiController]
    [Authorize(Roles = "WebEditors, WebAdmins, Administrators")]
    public class AIImageGeneratorController : ControllerBase
    {
        private readonly IAIImageGeneratorService _imageGeneratorService;

        public AIImageGeneratorController(IAIImageGeneratorService imageGeneratorService)
        {
            _imageGeneratorService = imageGeneratorService;
        }

        [HttpPost("generate")]
        public async Task<ActionResult<ImageGenerationResponse>> GenerateImage([FromBody] ImageGenerationRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ImageGenerationResponse
                {
                    Success = false,
                    ErrorMessage = "Invalid request data"
                });
            }

            var result = await _imageGeneratorService.GenerateImageAsync(request);
            
            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }
    }
}
