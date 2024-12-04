using RevitAIMaterial.Models.Enums;

namespace RevitAIMaterial.Models
{
    public class MaterialPreset
    {
        public string Name { get; set; }
        public MaterialType Type { get; set; }
        public Dictionary<string, double> Properties { get; set; } = new();
    }
} 