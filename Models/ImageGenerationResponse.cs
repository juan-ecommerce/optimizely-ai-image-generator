namespace AIImageGenerator.Models
{
    public class ImageGenerationResponse
    {
        public string ImageUrl { get; set; }
        public bool Success { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class N8nResponse
    {
        public string CombinedImage { get; set; }
        public string ConvertedImage { get; set; }
    }
}
