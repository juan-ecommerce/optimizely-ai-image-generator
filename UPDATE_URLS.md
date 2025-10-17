# Update Package URLs Before Publishing

## Current Placeholder URLs

The `.csproj` file currently has placeholder URLs that **must be updated**:

```xml
<PackageProjectUrl>https://github.com/Genie-AI/ai-image-generator</PackageProjectUrl>
<RepositoryUrl>https://github.com/Genie-AI/ai-image-generator</RepositoryUrl>
```

## What to Update

### Option 1: GitHub Repository (If Open Source)
```xml
<PackageProjectUrl>https://github.com/Genie-AI/YOUR-REPO</PackageProjectUrl>
<RepositoryUrl>https://github.com/Genie-AI/YOUR-REPO</RepositoryUrl>
```

### Option 2: Company Website
```xml
<PackageProjectUrl>https://www.genieai.com/products/ai-image-generator</PackageProjectUrl>
<RepositoryUrl></RepositoryUrl> <!-- Leave empty if not open source -->
```

### Option 3: Documentation Site
```xml
<PackageProjectUrl>https://docs.genieai.com/ai-image-generator</PackageProjectUrl>
<RepositoryUrl></RepositoryUrl>
```

## How to Update

1. Open `AIImageGenerator.csproj`
2. Find lines 21-22
3. Replace with your actual URLs
4. Save the file
5. Rebuild the package

## Example for Menigo

```xml
<!-- If you have a dedicated product page -->
<PackageProjectUrl>https://www.genieai.com/ai-image-generator</PackageProjectUrl>

<!-- If hosted on GitHub -->
<RepositoryUrl>https://github.com/genieai/optimizely-ai-image-generator</RepositoryUrl>

<!-- If private/commercial, you can omit RepositoryUrl or leave it empty -->
<RepositoryUrl></RepositoryUrl>
```

## Important Notes

⚠️ **Don't use placeholder URLs** - NuGet.org may reject or flag your package
⚠️ **URLs must be valid** - They will be checked during package validation
⚠️ **Users click these links** - Make sure they lead somewhere useful

✅ **Best Practice**: Point to a page with:
- Package documentation
- Getting started guide
- API documentation
- Support contact info
- Pricing information (for commercial packages)

## Quick Update Command

```powershell
# Open in your editor
code AIImageGenerator.csproj

# Or notepad
notepad AIImageGenerator.csproj
```

Find and replace:
- `https://github.com/genieai/ai-image-generator` → Your actual URL
