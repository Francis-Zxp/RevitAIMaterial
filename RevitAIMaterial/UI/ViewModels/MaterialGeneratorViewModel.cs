using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RevitAIMaterial.Models.Enums;
using RevitAIMaterial.Services.Interfaces;
using RevitAIMaterial.Models;
using System.Collections.ObjectModel;
using RevitAIMaterial.UI.ViewModels.Base;

namespace RevitAIMaterial.UI.ViewModels
{
    public partial class MaterialGeneratorViewModel : ViewModelBase
    {
        private readonly IAIService _aiService;
        private readonly IMaterialService _materialService;
        private readonly IErrorHandler _errorHandler;

        [ObservableProperty]
        private string description;

        [ObservableProperty]
        private MaterialType selectedMaterialType;

        public ObservableCollection<MaterialType> MaterialTypes { get; } = new();

        [RelayCommand]
        private async Task GenerateAsync()
        {
            try
            {
                await _errorHandler.HandleAsync(async () =>
                {
                    var request = new MaterialGenerationRequest
                    {
                        Description = Description,
                        MaterialType = SelectedMaterialType,
                        MaterialName = $"AI_{SelectedMaterialType}_{DateTime.Now:yyyyMMddHHmmss}",
                        Category = SelectedMaterialType.ToString()
                    };
                    
                    await _aiService.GenerateMaterialAsync(request);
                }, "Failed to generate material");
            }
            catch (Exception)
            {
                // 错误已经被 HandleAsync 处理
            }
        }

        [RelayCommand]
        private async Task ApplyAsync()
        {
            try
            {
                // 使用实际的异步服务调用
                await _materialService.ApplyMaterialToSelectionAsync(Description);
            }
            catch (Exception ex)
            {
                _errorHandler.HandleError(ex);
                throw;
            }
        }

        public MaterialGeneratorViewModel(IAIService aiService, IMaterialService materialService, IErrorHandler errorHandler)
        {
            _aiService = aiService ?? throw new ArgumentNullException(nameof(aiService));
            _materialService = materialService ?? throw new ArgumentNullException(nameof(materialService));
            _errorHandler = errorHandler ?? throw new ArgumentNullException(nameof(errorHandler));

            // 初始化材质类型列表
            foreach (MaterialType type in Enum.GetValues(typeof(MaterialType)))
            {
                MaterialTypes.Add(type);
            }
            SelectedMaterialType = MaterialType.Other;
        }
    }
}
