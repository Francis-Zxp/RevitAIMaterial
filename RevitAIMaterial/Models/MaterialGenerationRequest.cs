using System;

namespace RevitAIMaterial.Models
{
    public class MaterialGenerationRequest
    {
        public string Prompt { get; set; } = string.Empty;
        public string NegativePrompt { get; set; } = string.Empty;
        public string MaterialName { get; set; } = string.Empty;
        public string Category { get; set; } = "Generic";
        public double Transparency { get; set; }
        public double Shininess { get; set; }
        public double Roughness { get; set; }
    }
}
