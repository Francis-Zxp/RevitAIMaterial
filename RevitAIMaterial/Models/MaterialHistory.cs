using System.Windows.Media;
using RevitAIMaterial.Models.Enums;

namespace RevitAIMaterial.Models
{
    public class MaterialHistory
    {
        public string Name { get; set; }
        public string Prompt { get; set; }
        public MaterialType Type { get; set; }
        public DateTime CreatedTime { get; set; }
        public ImageSource PreviewImage { get; set; }
    }
} 