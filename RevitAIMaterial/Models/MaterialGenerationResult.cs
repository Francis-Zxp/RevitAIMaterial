using System.Collections.Generic;

namespace RevitAIMaterial.Models
{
    public class MaterialGenerationResult
    {
        public string? MaterialName { get; set; }
        public string? Category { get; set; }
        public double Transparency { get; set; }
        public double Shininess { get; set; }
        public double Roughness { get; set; }
        public byte[]? DiffuseMap { get; set; }
        public byte[]? NormalMap { get; set; }
        public byte[]? RoughnessMap { get; set; }
        public Dictionary<string, object> AdditionalProperties { get; set; } = new();
    }
}
