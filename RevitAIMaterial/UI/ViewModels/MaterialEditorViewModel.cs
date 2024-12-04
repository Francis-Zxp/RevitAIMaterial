using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RevitAIMaterial.Models.Enums;
using RevitAIMaterial.Services.Interfaces;
using RevitAIMaterial.UI.ViewModels.Base;

namespace RevitAIMaterial.UI.ViewModels
{
    public partial class MaterialEditorViewModel : ViewModelBase
    {
        private readonly IMaterialService _materialService;
        private readonly IErrorHandler _errorHandler;

        [ObservableProperty]
        private string materialName;

        [ObservableProperty]
        private MaterialType materialType;

        [RelayCommand]
        private async Task SaveAsync()
        {
            try
            {
                await _materialService.SaveMaterialAsync(MaterialName, MaterialType);
            }
            catch (Exception ex)
            {
                _errorHandler.HandleError(ex);
                throw;
            }
        }

        public MaterialEditorViewModel(IMaterialService materialService, IErrorHandler errorHandler)
        {
            _materialService = materialService ?? throw new ArgumentNullException(nameof(materialService));
            _errorHandler = errorHandler ?? throw new ArgumentNullException(nameof(errorHandler));
        }
    }
} 