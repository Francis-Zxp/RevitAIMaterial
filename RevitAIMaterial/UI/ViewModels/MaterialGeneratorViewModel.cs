using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RevitAIMaterial.Models;
using RevitAIMaterial.Services.Interfaces;
using RevitAIMaterial.UI.ViewModels.Base;

namespace RevitAIMaterial.UI.ViewModels
{
    /// <summary>
    /// 材质生成器的ViewModel
    /// </summary>
    public partial class MaterialGeneratorViewModel : ViewModelBase
    {
        private readonly IAIService _aiService;
        private readonly IMaterialService _materialService;
        private readonly IErrorHandler _errorHandler;

        [ObservableProperty]
        private string _prompt = string.Empty;

        [ObservableProperty]
        private string _negativePrompt = string.Empty;

        [ObservableProperty]
        private bool _isGenerating;

        [ObservableProperty]
        private string _materialName = string.Empty;

        [ObservableProperty]
        private string _selectedCategory = "Generic";

        [ObservableProperty]
        private double _transparency;

        [ObservableProperty]
        private double _shininess;

        [ObservableProperty]
        private double _smoothness;

        [ObservableProperty]
        private bool _isComfyUIConnected;

        [ObservableProperty]
        private string _comfyUIStatus = "未连接";

        [ObservableProperty]
        private string _generationProgress = string.Empty;

        public List<string> Categories { get; } = new List<string>
        {
            "Generic",
            "Concrete",
            "Metal",
            "Glass",
            "Wood",
            "Stone",
            "Plastic",
            "Paint",
            "Fabric"
        };

        public MaterialGeneratorViewModel(
            IAIService aiService,
            IMaterialService materialService,
            IErrorHandler errorHandler)
        {
            _aiService = aiService ?? throw new ArgumentNullException(nameof(aiService));
            _materialService = materialService ?? throw new ArgumentNullException(nameof(materialService));
            _errorHandler = errorHandler ?? throw new ArgumentNullException(nameof(errorHandler));

            // 初始化ComfyUI连接
            InitializeComfyUIConnection();
        }

        private async void InitializeComfyUIConnection()
        {
            try
            {
                await _aiService.InitializeAsync();
                IsComfyUIConnected = true;
                ComfyUIStatus = "已连接";
            }
            catch (Exception ex)
            {
                _errorHandler.HandleError(ex);
                IsComfyUIConnected = false;
                ComfyUIStatus = $"连接失败: {ex.Message}";
            }
        }

        /// <summary>
        /// 生成材质命令
        /// </summary>
        [RelayCommand(CanExecute = nameof(CanGenerateMaterial))]
        private async Task GenerateMaterialAsync()
        {
            if (string.IsNullOrWhiteSpace(Prompt))
            {
                SetError("请输入材质描述");
                return;
            }

            if (string.IsNullOrWhiteSpace(MaterialName))
            {
                SetError("请输入材质名称");
                return;
            }

            try
            {
                IsGenerating = true;
                SetLoading(true);
                GenerationProgress = "正在准备生成...";

                // 调用AI服务生成材质
                var result = await _aiService.GenerateMaterialAsync(new MaterialGenerationRequest
                {
                    Prompt = Prompt,
                    NegativePrompt = NegativePrompt,
                    MaterialName = MaterialName,
                    Category = SelectedCategory,
                    Transparency = Transparency,
                    Shininess = Shininess,
                    Smoothness = Smoothness
                });

                // 创建Revit材质
                await _materialService.CreateMaterialAsync(result);
                
                SetSuccess("材质生成成功！");
            }
            catch (Exception ex)
            {
                _errorHandler.HandleError(ex);
                SetError(ex.Message);
            }
            finally
            {
                IsGenerating = false;
                SetLoading(false);
                GenerationProgress = string.Empty;
            }
        }

        /// <summary>
        /// 应用材质命令
        /// </summary>
        [RelayCommand]
        private async Task ApplyMaterialAsync()
        {
            try
            {
                SetLoading(true);
                await _materialService.ApplyMaterialToSelectionAsync(MaterialName);
                SetSuccess("材质应用成功！");
            }
            catch (Exception ex)
            {
                _errorHandler.HandleError(ex);
                SetError(ex.Message);
            }
            finally
            {
                SetLoading(false);
            }
        }

        private bool CanGenerateMaterial()
        {
            return !string.IsNullOrWhiteSpace(Prompt) && 
                   !string.IsNullOrWhiteSpace(MaterialName) && 
                   !IsGenerating && 
                   IsComfyUIConnected;
        }
    }
}
