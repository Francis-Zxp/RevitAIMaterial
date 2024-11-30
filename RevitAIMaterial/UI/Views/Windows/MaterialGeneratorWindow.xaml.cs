using System.Windows;
using RevitAIMaterial.UI.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace RevitAIMaterial.UI.Views.Windows
{
    public partial class MaterialGeneratorWindow : Window
    {
        public MaterialGeneratorWindow(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            DataContext = serviceProvider.GetRequiredService<MaterialGeneratorViewModel>();
        }
    }
}
