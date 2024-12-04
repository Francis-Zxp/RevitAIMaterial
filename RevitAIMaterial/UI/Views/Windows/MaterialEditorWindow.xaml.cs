using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using RevitAIMaterial.UI.ViewModels;

namespace RevitAIMaterial.UI.Views.Windows
{
    public partial class MaterialEditorWindow : Window
    {
        public MaterialEditorWindow()
        {
            InitializeComponent();
            DataContext = App.ServiceProvider.GetRequiredService<MaterialEditorViewModel>();
        }
    }
} 