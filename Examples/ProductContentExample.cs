using EPiServer.Commerce.Catalog.ContentTypes;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using EPiServer.Web;
using System;
using System.ComponentModel.DataAnnotations;

namespace AIImageGenerator.Examples
{
    /// <summary>
    /// Example implementation: Add the AI Image Generator to your ProductContent
    /// Copy this property to your actual ProductContent class
    /// </summary>
    [ContentType(
        DisplayName = "Standard Product",
        GUID = "12345678-1234-1234-1234-123456789012",
        Description = "Standard product with AI image generation")]
    public class ExampleProductContent : ProductContent
    {
        #region Standard Properties

        [Display(
            Name = "Product Name",
            Description = "The name of the product",
            GroupName = SystemTabNames.Content,
            Order = 10)]
        [CultureSpecific]
        public virtual string ProductName 
        { 
            get => Name;
            set => Name = value;
        }

        [Display(
            Name = "Description",
            Description = "Product description for marketing",
            GroupName = SystemTabNames.Content,
            Order = 20)]
        [CultureSpecific]
        [UIHint(UIHint.Textarea)]
        public virtual string Description { get; set; }

        [Display(
            Name = "Long Description",
            Description = "Detailed product information",
            GroupName = SystemTabNames.Content,
            Order = 30)]
        [CultureSpecific]
        [UIHint(UIHint.Textarea)]
        public virtual string LongDescription { get; set; }

        #endregion

        #region AI Image Generator Property

        /// <summary>
        /// AI Generated Image Property
        /// This property uses the AI Image Generator widget
        /// </summary>
        [Display(
            Name = "AI Generated Image",
            Description = "Generate professional product images using AI. The AI will use your product's primary image and metadata to create enhanced versions.",
            GroupName = "AI Images",
            Order = 100)]
        [UIHint("AIImageGenerator")]
        [CultureSpecific]
        public virtual string AIGeneratedImage { get; set; }

        /// <summary>
        /// Optional: Store multiple AI generated images
        /// </summary>
        [Display(
            Name = "AI Generated Images Collection",
            Description = "Collection of AI-generated product images",
            GroupName = "AI Images",
            Order = 110)]
        public virtual ContentArea AIGeneratedImagesCollection { get; set; }

        #endregion

        #region Optional: AI Generation Settings

        /// <summary>
        /// Optional: Allow editors to save their preferred prompt
        /// </summary>
        [Display(
            Name = "Preferred AI Prompt",
            Description = "Save your preferred prompt for AI image generation",
            GroupName = "AI Images",
            Order = 120)]
        [UIHint(UIHint.Textarea)]
        public virtual string PreferredAIPrompt { get; set; }

        /// <summary>
        /// Optional: Track when the AI image was generated
        /// </summary>
        [Display(
            Name = "Last AI Generation Date",
            Description = "When was the AI image last generated",
            GroupName = "AI Images",
            Order = 130)]
        [Editable(false)]
        public virtual DateTime? LastAIGenerationDate { get; set; }

        #endregion
    }
}
