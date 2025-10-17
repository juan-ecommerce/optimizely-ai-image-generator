# Changelog

All notable changes to the AI Image Generator for Optimizely Commerce will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.0] - 2024-10-17

### Added
- Initial release of AI Image Generator for Optimizely Commerce 14
- AI-powered product image generation
- Integration with n8n webhook API
- Custom prompt support for tailored image generation
- Lifestyle image blending capability
- Secure API key management via appsettings.json
- Modern, responsive UI widget for Commerce edit mode
- Real-time image preview before saving
- Loading states and user feedback
- Authorization support (WebEditors, WebAdmins, Administrators)
- Comprehensive logging and error handling
- Complete NuGet package with easy installation
- Full documentation and examples
- Support for Optimizely Commerce 14 and CMS 12

### Features
- **Server-side API Controller** - Secure endpoint for image generation requests
- **Dojo Widget** - Native Optimizely UI component
- **HttpClient Factory** - Efficient HTTP connection pooling
- **Async/Await** - Non-blocking operations throughout
- **Dependency Injection** - Clean, testable architecture
- **Configuration-based** - API key stored securely in appsettings.json
- **Authorization Header** - API-key format authentication
- **Error Handling** - Graceful degradation with user-friendly messages
- **TypeScript/JavaScript** - Modern client-side code
- **CSS Styling** - Beautiful, inline styles matching Optimizely theme

### Developer Experience
- Easy installation via NuGet
- Minimal configuration required
- Drop-in integration with existing Commerce sites
- Comprehensive examples and documentation
- Well-structured, maintainable codebase

### Documentation
- README.md - Complete feature overview and usage guide
- INSTALLATION.md - Step-by-step installation instructions
- GETTING_STARTED.md - Quick start guide for new users
- Examples folder - Real-world implementation examples
- Inline code comments throughout

### Security
- API key never exposed to client
- Server-side API calls only
- Role-based authorization
- HTTPS enforced
- Input validation

### Performance
- Async operations prevent blocking
- HttpClient factory for connection reuse
- Client-side preview (no unnecessary storage)
- Efficient JSON serialization

## [Unreleased]

### Planned
- Image history/versioning
- Batch generation for multiple products
- Scheduled job for automatic generation
- Image quality presets (draft/production)
- Custom style templates
- Integration with Optimizely DAM
- Usage analytics dashboard
- Multi-language support
- Image variation A/B testing
- Advanced caching strategies

### Under Consideration
- Support for video generation
- Integration with other AI providers
- Custom model training
- Bulk import/export
- API rate limiting UI
- Image editing capabilities
- Cloud storage integration (Azure Blob, AWS S3)

---

## Version History

| Version | Release Date | Key Features |
|---------|--------------|--------------|
| 1.0.0   | 2024-10-17  | Initial release with core functionality |

---

For upgrade instructions and migration guides, see [INSTALLATION.md](INSTALLATION.md).

For support and questions, contact support@genieai.com.
