namespace AIImageGenerator.PropertyDefinitions
{
    /// <summary>
    /// EXAMPLE USAGE - Add AI Image Generator to Your ProductContent
    /// 
    /// Add this property to your ProductContent type to enable the AI Image Generator widget:
    /// 
    /// <code>
    /// [Display(
    ///     Name = "AI Generated Image",
    ///     Description = "Generate AI-powered product images",
    ///     GroupName = "Images",
    ///     Order = 100)]
    /// [UIHint("AIImageGenerator")]
    /// public virtual string AIGeneratedImage { get; set; }
    /// </code>
    /// 
    /// The UIHint "AIImageGenerator" will automatically load the AI Image Generator widget
    /// in the Optimizely Commerce Manager interface.
    /// 
    /// For a complete example, see: Examples/ProductContentExample.cs
    /// </summary>
    public class PropertyUsageDocumentation
    {
        // This is documentation only - no implementation needed
        // See Examples/ProductContentExample.cs for a working example
    }
}
