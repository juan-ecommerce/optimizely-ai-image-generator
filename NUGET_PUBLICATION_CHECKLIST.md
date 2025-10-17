# NuGet.org Publication Checklist

Follow this checklist before publishing to NuGet.org.

## ✅ Required Files

### 1. Package Icon (icon.png)
- [ ] Created 128x128 PNG with transparent background
- [ ] Placed at: `OptimizelyExtension\icon.png`
- [ ] See `ICON_NEEDED.txt` for instructions

### 2. README.md
- [x] Already exists and is comprehensive
- [x] Describes what the package does
- [x] Includes installation instructions
- [x] Has usage examples

### 3. LICENSE.txt
- [x] Already exists (Commercial license)
- [ ] **Review and update** if needed for your licensing terms
- [ ] Consider if open source or proprietary

## ✅ Update Package URLs

Edit `AIImageGenerator.csproj` and update these URLs:

```xml
<PackageProjectUrl>https://github.com/menigo/ai-image-generator</PackageProjectUrl>
<RepositoryUrl>https://github.com/menigo/ai-image-generator</RepositoryUrl>
```

Replace with:
- Your actual GitHub repository URL, or
- Your company website URL, or
- Product documentation URL

**Current placeholders need to be updated!**

## ✅ NuGet Package Metadata (All Set!)

Following Microsoft Best Practices:

- [x] **PackageId**: AIImageGenerator.Optimizely (unique, descriptive)
- [x] **Version**: 1.0.0 (SemVer format)
- [x] **Authors**: GenieAI (your company name)
- [x] **Description**: Comprehensive, searchable description
- [x] **Copyright**: Copyright © 2024 GenieAI
- [x] **Tags**: Relevant keywords for discoverability
- [x] **ProjectUrl**: Added (update with real URL)
- [x] **RepositoryUrl**: Added (update with real URL)
- [x] **RepositoryType**: git
- [x] **README**: Configured to include README.md
- [x] **Icon**: Configured (need to create icon.png)
- [x] **ReleaseNotes**: Added for v1.0.0
- [x] **License**: Configured to include LICENSE.txt
- [x] **RequireLicenseAcceptance**: true (users must accept)

## ✅ Pre-Build Steps

### 1. Create the Icon
```powershell
# Create a 128x128 PNG icon and save as:
# c:\Users\Juan\Dropbox\Projekt\Menigo\ImageGenerator\OptimizelyExtension\icon.png
```

### 2. Update URLs in .csproj
```powershell
# Open AIImageGenerator.csproj
# Update PackageProjectUrl and RepositoryUrl with real URLs
```

### 3. Review License Terms
```powershell
# Open LICENSE.txt
# Ensure licensing terms match your business model
```

### 4. Test Build Locally
```powershell
cd c:\Users\Juan\Dropbox\Projekt\Menigo\ImageGenerator\OptimizelyExtension
.\build.ps1 -Version 1.0.0
```

## ✅ Build the Package

```powershell
# Clean build
dotnet clean

# Restore dependencies
dotnet restore

# Build and pack
dotnet pack -c Release -p:PackageVersion=1.0.0

# Verify package contents
# Check: bin\Release\AIImageGenerator.Optimizely.1.0.0.nupkg
```

## ✅ Verify Package Contents

Before publishing, verify the .nupkg contains:

1. **DLL files** (compiled code)
2. **module.config** (embedded)
3. **ClientResources/** (embedded JavaScript/CSS)
4. **README.md** (at package root)
5. **LICENSE.txt** (at package root)
6. **icon.png** (at package root)

Use NuGet Package Explorer to inspect:
```powershell
# Download from: https://github.com/NuGetPackageExplorer/NuGetPackageExplorer
# Or install from Microsoft Store
```

## ✅ Test Installation Locally

Before publishing to NuGet.org:

```powershell
# 1. Create local NuGet source
dotnet nuget add source "c:\Users\Juan\Dropbox\Projekt\Menigo\ImageGenerator\OptimizelyExtension\bin\Release" --name "LocalTest"

# 2. Create test Optimizely project
dotnet new web -n TestCommerceSite

# 3. Install your package
cd TestCommerceSite
dotnet add package AIImageGenerator.Optimizely --version 1.0.0 --source LocalTest

# 4. Verify installation works
dotnet build
```

## ✅ Publish to NuGet.org

### 1. Get API Key from NuGet.org
- Go to: https://www.nuget.org/account/apikeys
- Create new API key with "Push" permissions
- Copy the key (only shown once!)

### 2. Publish the Package
```powershell
dotnet nuget push bin\Release\AIImageGenerator.Optimizely.1.0.0.nupkg \
  --source https://api.nuget.org/v3/index.json \
  --api-key YOUR_NUGET_API_KEY
```

### 3. Wait for Package Validation
- NuGet.org will scan your package (~10-15 minutes)
- Check status at: https://www.nuget.org/packages/AIImageGenerator.Optimizely

### 4. Verify Published Package
- Search on NuGet.org
- Check icon displays correctly
- Verify README renders properly
- Test installation from NuGet.org

## ✅ Post-Publication

### 1. Reserve Package ID Prefix (Optional)
- Apply for prefix reservation: https://learn.microsoft.com/en-us/nuget/nuget-org/id-prefix-reservation
- Example: Reserve "AIImageGenerator.*" or "GenieAI.*"
- Gets verified checkmark on NuGet.org

### 2. Update Documentation
- [ ] Add NuGet badge to README
- [ ] Update installation instructions with real NuGet command
- [ ] Create release announcement

### 3. Monitor Usage
- Check download statistics
- Review feedback and issues
- Plan next version

## 📊 NuGet.org Best Practices Summary

✅ **Package Naming**: Clear, unique, descriptive
✅ **Versioning**: SemVer (1.0.0, 1.1.0, 2.0.0)
✅ **Description**: Detailed, searchable (4000 char limit)
✅ **Tags**: Relevant keywords for search
✅ **Icon**: 128x128 PNG, transparent background
✅ **README**: Clear instructions and examples
✅ **License**: Properly defined
✅ **Project URL**: Link to documentation/repo
✅ **Repository**: Source link if open source
✅ **Release Notes**: Document changes
✅ **Copyright**: Protect your work

## 🚨 Common Issues to Avoid

❌ **Missing icon** → Package looks unprofessional
❌ **No README** → Users don't know how to use it
❌ **Vague description** → Poor search ranking
❌ **No license** → Legal ambiguity
❌ **Broken URLs** → Loss of trust
❌ **No tags** → Reduced discoverability
❌ **Wrong version** → Breaking changes in minor version

## 📞 Support

- NuGet.org Help: https://learn.microsoft.com/en-us/nuget/
- Package Not Showing: Wait 10-15 minutes for indexing
- Upload Failed: Check API key permissions
- Validation Error: Check package with NuGet Package Explorer

---

**Ready to publish?** Complete all checklist items above! ✨
