namespace RevitAIMaterial.Models
{
    public class MaterialGenerationRequest
    {
        public string Prompt { get; set; }
        public string NegativePrompt { get; set; }
        public string MaterialName { get; set; }
        public string Category { get; set; }
        public double Transparency { get; set; }
        public double Shininess { get; set; }
        public double Smoothness { get; set; }
    }
}
