using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RevitAIMaterial.Services.Interfaces;
using RevitAIMaterial.Models;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace RevitAIMaterial.UI.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly IAIService _aiService;
        private readonly IMaterialService _materialService;
        private readonly IErrorHandler _errorHandler;

        [ObservableProperty]
        private string description = string.Empty;

        [ObservableProperty]
        private string materialName = string.Empty;

        [ObservableProperty]
        private string selectedCategory = "Generic";

        [ObservableProperty]
        private string properties = string.Empty;

        [ObservableProperty]
        private double shininess;

        [ObservableProperty]
        private double roughness;

        [ObservableProperty]
        private double transparency;

        public ObservableCollection<string> Categories { get; } = new();

        public MainViewModel(
            IAIService aiService,
            IMaterialService materialService,
            IErrorHandler errorHandler)
        {
            _aiService = aiService;
            _materialService = materialService;
            _errorHandler = errorHandler;

            // 初始化材质类别
            Categories.Add("Generic");
            Categories.Add("Metal");
            Categories.Add("Glass");
            Categories.Add("Wood");
            Categories.Add("Stone");
            Categories.Add("Plastic");
            SelectedCategory = Categories[0];
        }

        [RelayCommand]
        private async Task GenerateAsync()
        {
            await _errorHandler.HandleAsync(async () =>
            {
                var request = new MaterialGenerationRequest
                {
                    Prompt = Description,
                    MaterialName = MaterialName,
                    Category = SelectedCategory,
                    Shininess = Shininess,
                    Roughness = Roughness,
                    Transparency = Transparency
                };
                var result = await _aiService.GenerateMaterialAsync(request);
                MaterialName = result.MaterialName;
                Properties = System.Text.Json.JsonSerializer.Serialize(result.AdditionalProperties, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
                Shininess = result.Shininess;
                Roughness = result.Roughness;
                Transparency = result.Transparency;
            }, "生成材质时发生错误");
        }

        [RelayCommand]
        private async Task ApplyAsync()
        {
            await _errorHandler.HandleAsync(async () =>
            {
                var result = new MaterialGenerationResult
                {
                    MaterialName = MaterialName,
                    Category = SelectedCategory,
                    AdditionalProperties = System.Text.Json.JsonSerializer.Deserialize<System.Collections.Generic.Dictionary<string, object>>(Properties),
                    Shininess = Shininess,
                    Roughness = Roughness,
                    Transparency = Transparency
                };
                await _materialService.CreateMaterialAsync(result);
                await _materialService.ApplyMaterialToSelectionAsync(MaterialName);
            }, "应用材质时发生错误");
        }
    }
}
