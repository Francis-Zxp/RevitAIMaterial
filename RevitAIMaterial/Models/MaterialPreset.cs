using System.Windows.Media;
using MediaColor = System.Windows.Media.Color;

namespace RevitAIMaterial.Models
{
    public class MaterialPreset
    {
        public string Name { get; set; }
        public string Category { get; set; }
        public string SubCategory { get; set; }
        public double Roughness { get; set; }
        public double Metallic { get; set; }
        public double Transparency { get; set; }
        public double NormalStrength { get; set; }
        public double Clearcoat { get; set; }
        public double Emission { get; set; }
        public MediaColor BaseColor { get; set; }
        public bool IsCustom { get; set; }
    }
} 