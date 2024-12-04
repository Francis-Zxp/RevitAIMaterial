using System.Windows.Media;
using RevitAIMaterial.Models.Enums;

namespace RevitAIMaterial.Models
{
    public class MaterialPreview
    {
        public string Name { get; set; }
        public ImageSource Image { get; set; }
        public MaterialType Type { get; set; }
    }
} 