using System.Windows;
using RevitAIMaterial.UI.ViewModels;

namespace RevitAIMaterial.UI.Views.Windows
{
    public partial class MaterialGeneratorWindow : Window
    {
        public MaterialGeneratorWindow()
        {
            InitializeComponent();
            DataContext = new MaterialGeneratorViewModel();
        }
    }
}
