using System.Collections.ObjectModel;
using System.Windows.Media;  // 用于 ImageSource
using RevitAIMaterial.Models.Enums;  // 用于 MaterialType

namespace RevitAIMaterial.Models
{
    public class MaterialGroup
    {
        public string Name { get; set; }
        public ObservableCollection<MaterialItem> Materials { get; set; } = new();
    }

    public class MaterialItem
    {
        public string Name { get; set; }
        public ImageSource PreviewImage { get; set; }
        public MaterialType Type { get; set; }
    }
} 