using EPiServer.Commerce.Catalog.ContentTypes;
using EPiServer.Shell;

namespace AIImageGenerator.UIDescriptors
{
    /// <summary>
    /// UI Descriptor to add AI Image Generator tab to product content
    /// </summary>
    [UIDescriptorRegistration]
    public class ProductUIDescriptor : UIDescriptor<ProductContent>
    {
        public ProductUIDescriptor()
        {
            // Add a custom tab for AI Image Generator
            // This makes the widget appear in the product editing interface
            DefaultView = "allProperties";
        }
    }
}
