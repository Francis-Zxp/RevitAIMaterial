using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RevitAIMaterial.Models.Enums;
using RevitAIMaterial.Services.Interfaces;
using RevitAIMaterial.Models;
using System.Collections.ObjectModel;
using RevitAIMaterial.UI.ViewModels.Base;
using System.Windows.Media;
using System.Windows.Input;
using System.Windows.Forms;
using MediaColor = System.Windows.Media.Color;
using DrawingColor = System.Drawing.Color;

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

        public ObservableCollection<MaterialGroup> MaterialGroups { get; } = new();

        [ObservableProperty]
        private string prompt;

        [ObservableProperty]
        private string materialName;

        [ObservableProperty]
        private ImageSource previewImage;

        [ObservableProperty]
        private ObservableCollection<string> promptTemplates = new();

        [ObservableProperty]
        private ObservableCollection<MaterialHistory> history = new();

        [ObservableProperty]
        private ObservableCollection<MaterialPreset> materialPresets = new();

        [ObservableProperty]
        private MaterialPreview currentPreview;

        [ObservableProperty]
        private MediaColor selectedColor;

        public ICommand ShowColorDialogCommand { get; }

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
                // 添加实际的异步操作
                await Task.Run(async () => {
                    await _materialService.ApplyMaterialToSelectionAsync(Description);
                });
            }
            catch (Exception ex)
            {
                _errorHandler.HandleError(ex);
                throw;
            }
        }

        [RelayCommand]
        private void SavePromptTemplate()
        {
            if (!string.IsNullOrEmpty(Prompt))
            {
                PromptTemplates.Add(Prompt);
            }
        }

        [RelayCommand]
        private async Task RotateTextureAsync()
        {
            try
            {
                await _errorHandler.HandleAsync(async () =>
                {
                    // 实现纹理旋转逻辑
                    await Task.CompletedTask;
                });
            }
            catch (Exception)
            {
                // 错误已被处理
            }
        }

        [RelayCommand]
        private async Task LoadFromHistoryAsync(MaterialHistory history)
        {
            if (history == null) return;

            MaterialName = history.Name;
            Prompt = history.Prompt;
            SelectedMaterialType = history.Type;
            PreviewImage = history.PreviewImage;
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

            InitializeMaterialGroups();
            InitializeMaterialPresets();

            ShowColorDialogCommand = new RelayCommand(ShowColorDialog);
        }

        private void InitializeMaterialGroups()
        {
            var groups = new[]
            {
                new MaterialGroup { Name = "金属" },
                new MaterialGroup { Name = "木材" },
                new MaterialGroup { Name = "石材" },
                new MaterialGroup { Name = "玻璃" },
                // ...
            };

            foreach (var group in groups)
            {
                MaterialGroups.Add(group);
            }
        }

        private void InitializeMaterialPresets()
        {
            MaterialPresets.Add(new MaterialPreset { Name = "金属-钢材", Type = MaterialType.Metal });
            MaterialPresets.Add(new MaterialPreset { Name = "金属-铝材", Type = MaterialType.Metal });
            MaterialPresets.Add(new MaterialPreset { Name = "木材-橡木", Type = MaterialType.Wood });
            MaterialPresets.Add(new MaterialPreset { Name = "木材-松木", Type = MaterialType.Wood });
            // ... 添加更多预设
        }

        private async Task UpdatePreviewAsync()
        {
            try
            {
                await _errorHandler.HandleAsync(async () =>
                {
                    // 更新预览图
                    PreviewImage = await _materialService.GeneratePreviewAsync(MaterialName);
                    
                    // 添加到历史记录
                    History.Insert(0, new MaterialHistory
                    {
                        Name = MaterialName,
                        Prompt = Prompt,
                        Type = SelectedMaterialType,
                        CreatedTime = DateTime.Now,
                        PreviewImage = PreviewImage
                    });
                });
            }
            catch (Exception)
            {
                // 错误已处理
            }
        }

        // 在生成材质成功后调用
        private void AddToHistory(MaterialGenerationResult result)
        {
            var historyItem = new MaterialHistory
            {
                Name = MaterialName,
                Prompt = Prompt,
                Type = SelectedMaterialType,
                CreatedTime = DateTime.Now,
                PreviewImage = PreviewImage
            };

            History.Insert(0, historyItem);
            
            // 限制历史记录数量
            while (History.Count > 20)
            {
                History.RemoveAt(History.Count - 1);
            }
        }

        private void ShowColorDialog()
        {
            var dialog = new ColorDialog();
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                DrawingColor drawingColor = dialog.Color;
                SelectedColor = MediaColor.FromRgb(
                    drawingColor.R,
                    drawingColor.G,
                    drawingColor.B
                );
                OnPropertyChanged(nameof(SelectedColor));
            }
        }
    }
}
