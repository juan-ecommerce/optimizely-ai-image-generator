using System.ComponentModel.DataAnnotations;

namespace AIImageGenerator.Models
{
    public class ImageGenerationRequest
    {
        [Required]
        public string ItemImageUrl { get; set; }

        public string ItemName { get; set; }

        public string ItemDescription { get; set; }

        public string ItemInfo { get; set; }

        public string ItemProductNumber { get; set; }

        public string ItemSupplier { get; set; }

        public string ImageCombineUrl { get; set; }

        public string ImageCombinePrompt { get; set; }
    }
}
