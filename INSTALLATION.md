# Quick Installation Guide

## For Customers

### 1. Install via NuGet

```bash
dotnet add package AIImageGenerator.Optimizely
```

### 2. Add to appsettings.json

```json
{
  "AIImageGenerator": {
    "ApiKey": "YOUR-API-KEY-HERE"
  }
}
```

### 3. Add Property to Your Product Model

```csharp
[Display(Name = "AI Generated Image")]
[UIHint("AIImageGenerator")]
public virtual string AIGeneratedImage { get; set; }
```

### 4. Build & Restart

```bash
dotnet build
```

That's it! The extension is ready to use.

---

## For Developers: Building from Source

### Prerequisites

- Visual Studio 2022 or later
- .NET 6.0 SDK
- Optimizely Commerce 14 & CMS 12

### Build Steps

1. **Clone or Copy the Project**

```bash
cd c:\Users\Juan\Dropbox\Projekt\Menigo\ImageGenerator\OptimizelyExtension
```

2. **Build the Project**

```bash
dotnet build -c Release
```

3. **Create NuGet Package**

```bash
dotnet pack -c Release
```

The `.nupkg` file will be created in `bin/Release/`

### Local Development

1. **Reference in Customer Project**

Add to customer's `.csproj`:

```xml
<ItemGroup>
  <ProjectReference Include="path\to\AIImageGenerator.csproj" />
</ItemGroup>
```

2. **Or Use Local NuGet Feed**

```bash
dotnet nuget add source C:\LocalNuGetFeed --name LocalFeed
dotnet nuget push bin\Release\AIImageGenerator.Optimizely.1.0.0.nupkg --source LocalFeed
```

### Testing

1. Create a test Commerce 14 project
2. Install the extension
3. Configure API key
4. Test on a product with images

---

## File Structure

```
OptimizelyExtension/
├── ClientResources/
│   └── Scripts/
│       ├── AIImageGeneratorWidget.js    # Main widget UI
│       └── Initializer.js                # Module initializer
├── Controllers/
│   └── AIImageGeneratorController.cs     # API endpoint
├── EditorDescriptors/
│   └── AIImageGeneratorEditorDescriptor.cs  # UI registration
├── Initialization/
│   ├── AIImageGeneratorInitialization.cs    # Module init
│   └── ServiceCollectionExtensions.cs       # DI setup
├── Models/
│   ├── ImageGenerationRequest.cs         # Request DTO
│   └── ImageGenerationResponse.cs        # Response DTO
├── Services/
│   ├── IAIImageGeneratorService.cs       # Service interface
│   └── AIImageGeneratorService.cs        # Service implementation
├── UIDescriptors/
│   └── ProductUIDescriptor.cs            # Product UI config
├── module.config                          # Module configuration
├── AIImageGenerator.csproj               # Project file
└── README.md                             # Documentation
```

## Configuration Options

### appsettings.json

```json
{
  "AIImageGenerator": {
    "ApiKey": "required-your-api-key",
    "Endpoint": "optional-custom-endpoint-url"
  }
}
```

### Environment Variables (Alternative)

```bash
set AIImageGenerator__ApiKey=your-key
set AIImageGenerator__Endpoint=your-endpoint
```

## Security Notes

- ✅ API key stored in appsettings.json (not in code)
- ✅ Authorization required (WebEditors, WebAdmins, Administrators)
- ✅ HTTPS enforced for API calls
- ✅ Input validation on all requests
- ⚠️ API key transmitted in Authorization header

## Performance

- Async/await throughout
- HttpClient factory for connection pooling
- No database queries (except product data)
- Client-side image preview (no storage until save)

## Browser Support

For support, please contact:
- Email: support@genieai.com
- Chrome/Edge 90+
- Firefox 88+
- Safari 14+

## Known Limitations

- Requires product to have at least one image
- Maximum image size depends on API limits
- Network timeout set to default HttpClient timeout
- Widget appears only with UIHint="AIImageGenerator"

