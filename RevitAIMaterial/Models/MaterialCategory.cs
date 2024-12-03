using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using RevitAIMaterial.Models;

namespace RevitAIMaterial.Models;

public partial class MaterialCategory : ObservableObject
{
    [ObservableProperty]
    private string _name;

    [ObservableProperty]
    private string _englishName;

    [ObservableProperty]
    private ObservableCollection<MaterialCategory> _subCategories;

    [ObservableProperty]
    private bool _isExpanded;

    [ObservableProperty]
    private MaterialParameters _defaultParameters;

    public MaterialCategory(string name, string englishName, MaterialParameters defaultParams)
        : this(name, englishName, defaultParams, false)
    {
    }

    public MaterialCategory(string name, string englishName, MaterialParameters defaultParams, bool isExpanded)
    {
        Name = name;
        EnglishName = englishName;
        SubCategories = new ObservableCollection<MaterialCategory>();
        DefaultParameters = defaultParams;
        IsExpanded = isExpanded;
    }
} 