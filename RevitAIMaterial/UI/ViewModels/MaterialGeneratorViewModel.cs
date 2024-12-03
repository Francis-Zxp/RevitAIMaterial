using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace RevitAIMaterial.UI.ViewModels
{
    public partial class MaterialGeneratorViewModel : ObservableObject
    {
        [ObservableProperty]
        private string title = "Material Generator";

        public MaterialGeneratorViewModel()
        {
            // 初始化逻辑
        }
    }
}
