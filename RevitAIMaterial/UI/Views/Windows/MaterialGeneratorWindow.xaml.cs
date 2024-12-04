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
        }
    }
}
