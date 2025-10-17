# Getting Started with AI Image Generator

Welcome! This guide will help you get the AI Image Generator up and running in your Optimizely Commerce 14 site.

## 📋 Prerequisites

Before you begin, ensure you have:

- ✅ Optimizely Commerce 14.x installed
- ✅ Optimizely CMS 12.x installed
- ✅ .NET 6.0 SDK or higher
- ✅ An AI Image Generation API key (contact sales@menigo.com)
- ✅ Visual Studio 2022 or VS Code

## 🚀 Quick Start (5 Minutes)

### Step 1: Install the Package

Open Package Manager Console and run:

```powershell
Install-Package AIImageGenerator.Optimizely
```

Or using .NET CLI:

```bash
dotnet add package AIImageGenerator.Optimizely
```

### Step 2: Configure Your API Key

Open `appsettings.json` and add:

```json
{
  "AIImageGenerator": {
    "ApiKey": "your-api-key-here"
  }
}
```

💡 **Tip:** Never commit your API key to source control! Use User Secrets or Azure Key Vault in production.

### Step 3: Add to Your Product Model

Open your `ProductContent` class and add:

```csharp
[Display(Name = "AI Generated Image")]
[UIHint("AIImageGenerator")]
public virtual string AIGeneratedImage { get; set; }
```

### Step 4: Build and Run

```bash
dotnet build
dotnet run
```

### Step 5: Test It Out!

1. Navigate to Commerce → Catalogs
2. Open any product
3. Scroll to "AI Generated Image"
4. Click "Generate Image"
5. Watch the magic happen! ✨

## 🎨 Usage Examples

### Basic Usage

The simplest way to use the generator:

1. Make sure your product has at least one image
2. Open the product in edit mode
3. Find the AI Image Generator widget
4. Click "Generate Image"

### Advanced: Custom Prompts

Want more control? Add a custom prompt:

```
Product displayed on a modern kitchen counter with natural lighting
```

### Advanced: Lifestyle Images

Combine your product with a lifestyle image:

1. Add a lifestyle image URL (e.g., a kitchen scene)
2. Add a prompt describing the combination
3. Generate!

## 🔧 Configuration Options

### Basic Configuration

```json
{
  "AIImageGenerator": {
    "ApiKey": "required-key",
    "Endpoint": "optional-custom-endpoint"
  }
}
```

### Using Environment Variables

For better security, use environment variables:

```bash
# Windows
set AIImageGenerator__ApiKey=your-key

# Linux/Mac
export AIImageGenerator__ApiKey=your-key
```

### Using Azure Key Vault (Recommended for Production)

```csharp
// In Program.cs or Startup.cs
builder.Configuration.AddAzureKeyVault(
    new Uri($"https://{keyVaultName}.vault.azure.net/"),
    new DefaultAzureCredential());
```

Then store your key as `AIImageGenerator--ApiKey` in Key Vault.

## 📊 Monitoring Usage (For Billing)

The extension automatically logs each API request. To track usage:

```csharp
// Add application insights or your logging provider
services.AddApplicationInsightsTelemetry();
```

Then monitor the `AIImageGenerator` logger category.

## 🎯 Best Practices

### 1. Image Quality
- Ensure source product images are high quality (min 800x800px)
- Use well-lit, clear product photos
- White or transparent backgrounds work best

### 2. Prompts
- Be specific but concise
- Describe the scene, not the product
- Example: "Modern minimalist kitchen" not "Product in kitchen"

### 3. Performance
- Generated images are served via URL (no storage overhead)
- API calls are async (non-blocking)
- Consider caching generated URLs

### 4. Security
- Never expose API keys in client-side code
- Use HTTPS for all API calls
- Implement rate limiting if needed

## 🐛 Troubleshooting

### Widget Not Showing?

**Check 1:** Clear browser cache (Ctrl + Shift + Delete)

**Check 2:** Verify UIHint is correct:
```csharp
[UIHint("AIImageGenerator")] // Exact casing matters!
```

**Check 3:** Check browser console for errors (F12)

### API Key Error?

**Solution:** Verify configuration:
```powershell
# Check your appsettings.json structure
{
  "AIImageGenerator": {    # Exact casing!
    "ApiKey": "..."        # Must be inside AIImageGenerator section
  }
}
```

### No Image Generated?

**Common causes:**
1. Product has no primary image
2. API quota exceeded
3. Network issues

**Debug:**
```csharp
// Check application logs
// Look for "AIImageGenerator" entries
```

### Authorization Error?

Make sure your user has one of these roles:
- WebEditors
- WebAdmins
- Administrators

## 📚 Next Steps

- 📖 Read the [full README](README.md) for all features
- 🔧 Check [INSTALLATION.md](INSTALLATION.md) for advanced setup
- 💼 Review [Examples](Examples/) folder for code samples
- 📞 Contact support: support@menigo.com

## 💡 Tips & Tricks

### Tip 1: Batch Generation
Generate images for multiple products:
```csharp
// Create a scheduled job to auto-generate for new products
// See Examples/ScheduledJob.cs
```

### Tip 2: Multiple Variations
Save multiple AI-generated variations:
```csharp
[Display(Name = "AI Images Collection")]
public virtual ContentArea AIGeneratedImagesCollection { get; set; }
```

### Tip 3: A/B Testing
Use different prompts to test which images perform better!

## 🎉 You're All Set!

Congratulations! You're now ready to create stunning AI-generated product images.

Need help? Contact us:
- 📧 Email: support@genieai.com
- 💬 Slack: [Your Slack Channel]
- 📚 Docs: [Documentation URL]

Happy generating! 🚀
