define([
    "dojo/_base/declare",
    "dojo/_base/lang",
    "dojo/on",
    "dojo/dom-construct",
    "dojo/dom-class",
    "dojo/dom-style",
    "dijit/_WidgetBase",
    "dijit/_TemplatedMixin",
    "epi/shell/widget/_ValueRequiredMixin"
], function (
    declare,
    lang,
    on,
    domConstruct,
    domClass,
    domStyle,
    _WidgetBase,
    _TemplatedMixin,
    _ValueRequiredMixin
) {
    return declare([_WidgetBase, _TemplatedMixin, _ValueRequiredMixin], {
        templateString: 
            '<div class="ai-image-generator-widget">' +
                '<div class="ai-generator-header">' +
                    '<h3>AI Image Generator</h3>' +
                    '<p class="ai-generator-description">Generate professional product images using AI</p>' +
                '</div>' +
                '<div class="ai-generator-body">' +
                    '<div class="ai-field-group">' +
                        '<label>Lifestyle Image URL (optional)</label>' +
                        '<input type="url" data-dojo-attach-point="lifestyleUrlInput" class="ai-input" placeholder="https://example.com/lifestyle.jpg" />' +
                    '</div>' +
                    '<div class="ai-field-group">' +
                        '<label>Custom Prompt (optional)</label>' +
                        '<textarea data-dojo-attach-point="promptInput" class="ai-textarea" rows="3" placeholder="Describe the desired scene or setting..."></textarea>' +
                    '</div>' +
                    '<div class="ai-actions">' +
                        '<button data-dojo-attach-point="generateButton" class="ai-btn ai-btn-primary">Generate Image</button>' +
                    '</div>' +
                    '<div data-dojo-attach-point="loadingContainer" class="ai-loading" style="display: none;">' +
                        '<div class="ai-spinner"></div>' +
                        '<p>Generating your AI image...</p>' +
                    '</div>' +
                    '<div data-dojo-attach-point="messageContainer" class="ai-message"></div>' +
                    '<div data-dojo-attach-point="previewContainer" class="ai-preview" style="display: none;">' +
                        '<h4>Generated Image</h4>' +
                        '<img data-dojo-attach-point="previewImage" class="ai-preview-image" alt="Generated image" />' +
                        '<p class="ai-preview-info">Image generated successfully! It will be saved with the product.</p>' +
                    '</div>' +
                '</div>' +
            '</div>',

        baseClass: "ai-image-generator-widget",

        // Properties from the content
        productName: "",
        productDescription: "",
        productCode: "",
        primaryImageUrl: "",

        postCreate: function () {
            this.inherited(arguments);
            this._setupEventHandlers();
            this._injectStyles();
        },

        _setupEventHandlers: function () {
            this.own(
                on(this.generateButton, "click", lang.hitch(this, this._onGenerateClick))
            );
        },

        _onGenerateClick: function () {
            this._hideMessage();
            this._hidePreview();

            if (!this.primaryImageUrl) {
                this._showMessage("No product image available. Please add a primary image first.", "error");
                return;
            }

            this._generateImage();
        },

        _generateImage: function () {
            this._showLoading();
            this.generateButton.disabled = true;

            var requestData = {
                itemImageUrl: this.primaryImageUrl,
                itemName: this.productName || "",
                itemDescription: this.productDescription || "",
                itemProductNumber: this.productCode || "",
                imageCombineUrl: this.lifestyleUrlInput.value || null,
                imageCombinePrompt: this.promptInput.value || null
            };

            fetch("/api/aiimagegenerator/generate", {
                method: "POST",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify(requestData)
            })
            .then(lang.hitch(this, function (response) {
                if (!response.ok) {
                    return response.json().then(function (error) {
                        throw new Error(error.errorMessage || "Failed to generate image");
                    });
                }
                return response.json();
            }))
            .then(lang.hitch(this, function (result) {
                this._hideLoading();
                this.generateButton.disabled = false;

                if (result.success && result.imageUrl) {
                    this._showPreview(result.imageUrl);
                    this._showMessage("Image generated successfully!", "success");
                    
                    // Emit the generated image URL so it can be saved
                    this.onChange(result.imageUrl);
                } else {
                    this._showMessage(result.errorMessage || "Failed to generate image", "error");
                }
            }))
            .catch(lang.hitch(this, function (error) {
                this._hideLoading();
                this.generateButton.disabled = false;
                this._showMessage("Error: " + error.message, "error");
                console.error("AI Image Generation Error:", error);
            }));
        },

        _showLoading: function () {
            domStyle.set(this.loadingContainer, "display", "block");
        },

        _hideLoading: function () {
            domStyle.set(this.loadingContainer, "display", "none");
        },

        _showMessage: function (message, type) {
            this.messageContainer.innerHTML = message;
            domClass.remove(this.messageContainer, ["ai-message-success", "ai-message-error"]);
            domClass.add(this.messageContainer, "ai-message-" + type);
            domStyle.set(this.messageContainer, "display", "block");
        },

        _hideMessage: function () {
            domStyle.set(this.messageContainer, "display", "none");
        },

        _showPreview: function (imageUrl) {
            this.previewImage.src = imageUrl;
            domStyle.set(this.previewContainer, "display", "block");
        },

        _hidePreview: function () {
            domStyle.set(this.previewContainer, "display", "none");
        },

        _setValueAttr: function (value) {
            // Called when widget is initialized with existing value
            this._set("value", value);
        },

        _injectStyles: function () {
            if (document.getElementById("ai-generator-styles")) {
                return;
            }

            var style = document.createElement("style");
            style.id = "ai-generator-styles";
            style.textContent = `
                .ai-image-generator-widget {
                    background: #fff;
                    border: 1px solid #ddd;
                    border-radius: 4px;
                    padding: 20px;
                    margin: 10px 0;
                    font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
                }
                .ai-generator-header h3 {
                    margin: 0 0 8px 0;
                    color: #0078d4;
                    font-size: 18px;
                }
                .ai-generator-description {
                    margin: 0 0 20px 0;
                    color: #666;
                    font-size: 13px;
                }
                .ai-field-group {
                    margin-bottom: 16px;
                }
                .ai-field-group label {
                    display: block;
                    font-weight: 600;
                    margin-bottom: 6px;
                    color: #333;
                    font-size: 13px;
                }
                .ai-input, .ai-textarea {
                    width: 100%;
                    padding: 8px 12px;
                    border: 1px solid #ccc;
                    border-radius: 3px;
                    font-size: 13px;
                    font-family: inherit;
                    box-sizing: border-box;
                }
                .ai-textarea {
                    resize: vertical;
                }
                .ai-actions {
                    margin: 20px 0;
                }
                .ai-btn {
                    padding: 10px 20px;
                    border: none;
                    border-radius: 3px;
                    font-size: 14px;
                    font-weight: 600;
                    cursor: pointer;
                    transition: all 0.2s;
                }
                .ai-btn-primary {
                    background-color: #0078d4;
                    color: white;
                }
                .ai-btn-primary:hover {
                    background-color: #005a9e;
                }
                .ai-btn:disabled {
                    background-color: #ccc;
                    cursor: not-allowed;
                }
                .ai-loading {
                    text-align: center;
                    padding: 20px;
                    background: #f5f5f5;
                    border-radius: 4px;
                    margin: 20px 0;
                }
                .ai-spinner {
                    border: 4px solid #f3f3f3;
                    border-top: 4px solid #0078d4;
                    border-radius: 50%;
                    width: 40px;
                    height: 40px;
                    animation: ai-spin 1s linear infinite;
                    margin: 0 auto 12px;
                }
                @keyframes ai-spin {
                    0% { transform: rotate(0deg); }
                    100% { transform: rotate(360deg); }
                }
                .ai-message {
                    padding: 12px;
                    border-radius: 4px;
                    margin: 16px 0;
                    display: none;
                }
                .ai-message-success {
                    background: #d4edda;
                    color: #155724;
                    border: 1px solid #c3e6cb;
                }
                .ai-message-error {
                    background: #f8d7da;
                    color: #721c24;
                    border: 1px solid #f5c6cb;
                }
                .ai-preview {
                    margin-top: 20px;
                    padding: 16px;
                    background: #f9f9f9;
                    border: 1px solid #ddd;
                    border-radius: 4px;
                }
                .ai-preview h4 {
                    margin: 0 0 12px 0;
                    color: #333;
                    font-size: 15px;
                }
                .ai-preview-image {
                    max-width: 100%;
                    height: auto;
                    border: 1px solid #ccc;
                    border-radius: 4px;
                    display: block;
                    margin-bottom: 12px;
                }
                .ai-preview-info {
                    margin: 0;
                    font-size: 12px;
                    color: #666;
                    font-style: italic;
                }
            `;
            document.head.appendChild(style);
        }
    });
});
