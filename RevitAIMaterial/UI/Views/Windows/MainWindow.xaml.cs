using Microsoft.Extensions.DependencyInjection;
using RevitAIMaterial.UI.ViewModels;
using System.Windows;

namespace RevitAIMaterial.UI.Views.Windows
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = App.ServiceProvider.GetRequiredService<MainViewModel>();
        }
    }
}
