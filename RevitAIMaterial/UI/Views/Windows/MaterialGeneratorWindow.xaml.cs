using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using RevitAIMaterial.UI.ViewModels;

namespace RevitAIMaterial.UI.Views.Windows
{
    public partial class MaterialGeneratorWindow : Window
    {
        public MaterialGeneratorWindow()
        {
            InitializeComponent();
            DataContext = App.ServiceProvider.GetRequiredService<MaterialGeneratorViewModel>();
            
            // 保留调试代码
            Loaded += (s, e) =>
            {
                if (DataContext is MaterialGeneratorViewModel vm)
                {
                    System.Diagnostics.Debug.WriteLine($"Window loaded, Categories count: {vm.MaterialCategories.Count}");
                }
            };
        }
    }
}
