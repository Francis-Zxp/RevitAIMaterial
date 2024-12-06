using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace RevitAIMaterial.Models
{
    public partial class MaterialCategory : ObservableObject
    {
        [ObservableProperty]
        private string name;

        [ObservableProperty]
        private string koreanName;

        [ObservableProperty]
        private ObservableCollection<MaterialCategory> subCategories = new();

        [ObservableProperty]
        private MaterialCategory parent;

        [ObservableProperty]
        private string iconPath;

        [ObservableProperty]
        private bool isExpanded;

        [ObservableProperty]
        private MaterialParameters defaultParameters;

        public bool IsLeaf => SubCategories.Count == 0;

        public MaterialCategory(string name, string koreanName)
            : this(name, koreanName, null, false)
        {
        }

        public MaterialCategory(string name, string koreanName, MaterialParameters defaultParams)
            : this(name, koreanName, defaultParams, false)
        {
        }

        public MaterialCategory(string name, string koreanName, MaterialParameters defaultParams, bool isExpanded)
        {
            Name = name;
            KoreanName = koreanName;
            SubCategories = new ObservableCollection<MaterialCategory>();
            DefaultParameters = defaultParams;
            IsExpanded = isExpanded;
            IconPath = $"/Resources/Images/Icons/Materials/{name.ToLower()}.png";
        }

        partial void OnSubCategoriesChanged(ObservableCollection<MaterialCategory> value)
        {
            OnPropertyChanged(nameof(SubCategories));
        }
    }
} 