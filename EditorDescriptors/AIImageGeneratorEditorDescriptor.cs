using EPiServer.Commerce.Catalog.ContentTypes;
using EPiServer.Shell.ObjectEditing;
using EPiServer.Shell.ObjectEditing.EditorDescriptors;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AIImageGenerator.EditorDescriptors
{
    [EditorDescriptorRegistration(TargetType = typeof(string), UIHint = "AIImageGenerator")]
    public class AIImageGeneratorEditorDescriptor : EditorDescriptor
    {
        public AIImageGeneratorEditorDescriptor()
        {
            ClientEditingClass = "AIImageGenerator/ClientResources/Scripts/AIImageGeneratorWidget";
        }

        public override void ModifyMetadata(
            ExtendedMetadata metadata,
            IEnumerable<Attribute> attributes)
        {
            base.ModifyMetadata(metadata, attributes);

            // Get product content data to pass to widget
            if (metadata.Model is ProductContent product)
            {
                metadata.EditorConfiguration["productName"] = product.Name;
                metadata.EditorConfiguration["productCode"] = product.Code;
                
                // Try to get description from DisplayName or other property
                metadata.EditorConfiguration["productDescription"] = product.DisplayName ?? "";
                
                // Get primary image URL if available
                var commerceMedia = product.CommerceMediaCollection?.FirstOrDefault();
                if (commerceMedia != null)
                {
                    metadata.EditorConfiguration["primaryImageUrl"] = commerceMedia.AssetLink?.ToString() ?? "";
                }
            }
        }
    }
}
