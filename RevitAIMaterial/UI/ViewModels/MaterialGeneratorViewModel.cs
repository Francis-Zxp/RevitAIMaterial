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
using RevitAIMaterial.Extensions;
using System.Linq;

namespace RevitAIMaterial.UI.ViewModels
{
    public partial class MaterialGeneratorViewModel : ViewModelBase
    {
        private readonly IAIService _aiService;
        private readonly IMaterialService _materialService;
        private readonly IMaterialPresetService _presetService;
        private readonly IErrorHandler _errorHandler;

        [ObservableProperty]
        private string description;

        [ObservableProperty]
        private string selectedCategory;

        [ObservableProperty]
        private string selectedSubCategory;

        [ObservableProperty]
        private double roughness;

        [ObservableProperty]
        private double metallic;

        [ObservableProperty]
        private double transparency;

        [ObservableProperty]
        private double normalStrength;

        [ObservableProperty]
        private double clearcoat;

        [ObservableProperty]
        private double emission;

        [ObservableProperty]
        private MediaColor selectedColor;

        [ObservableProperty]
        private ObservableCollection<MaterialCategory> materialCategories = new();

        public ObservableCollection<MaterialPreset> MaterialPresets { get; } = new();
        public ObservableCollection<string> Categories { get; } = new();
        public ObservableCollection<string> SubCategories { get; } = new();

        public MaterialGeneratorViewModel(
            IAIService aiService,
            IMaterialService materialService,
            IMaterialPresetService presetService,
            IErrorHandler errorHandler)
        {
            _aiService = aiService;
            _materialService = materialService;
            _presetService = presetService;
            _errorHandler = errorHandler;

            InitializeMaterialCategories();
            InitializeAsync().FireAndForget();
        }

        private async Task InitializeAsync()
        {
            try
            {
                var presets = await _presetService.GetAllPresetsAsync();
                Categories.Clear();
                Categories.AddRange(presets.Select(p => p.Category).Distinct());
                
                // 设置默认值
                ResetToDefaults();
            }
            catch (Exception ex)
            {
                _errorHandler.HandleError(ex);
            }
        }

        partial void OnSelectedCategoryChanged(string value)
        {
            UpdateSubCategories(value);
            ApplyPresetAsync(value).FireAndForget();
        }

        partial void OnSelectedSubCategoryChanged(string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                ApplyPresetAsync(SelectedCategory, value).FireAndForget();
            }
        }

        private void UpdateSubCategories(string category)
        {
            SubCategories.Clear();
            if (!string.IsNullOrEmpty(category))
            {
                var subCategories = MaterialPresets
                    .Where(p => p.Category == category && !string.IsNullOrEmpty(p.SubCategory))
                    .Select(p => p.SubCategory)
                    .Distinct();
                SubCategories.AddRange(subCategories);
            }
        }

        private async Task ApplyPresetAsync(string category, string subCategory = null)
        {
            try
            {
                var preset = await _presetService.GetPresetAsync(category, subCategory);
                if (preset != null)
                {
                    ApplyPreset(preset);
                }
            }
            catch (Exception ex)
            {
                _errorHandler.HandleError(ex);
            }
        }

        private void ApplyPreset(MaterialPreset preset)
        {
            Roughness = preset.Roughness;
            Metallic = preset.Metallic;
            Transparency = preset.Transparency;
            NormalStrength = preset.NormalStrength;
            Clearcoat = preset.Clearcoat;
            Emission = preset.Emission;
            SelectedColor = preset.BaseColor;
        }

        [RelayCommand]
        private void ResetToDefaults()
        {
            Roughness = 0.5;
            Metallic = 0.0;
            Transparency = 0.0;
            NormalStrength = 1.0;
            Clearcoat = 0.0;
            Emission = 0.0;
            SelectedColor = Colors.White;
        }

        [RelayCommand]
        private async Task SavePresetAsync()
        {
            try
            {
                var preset = new MaterialPreset
                {
                    Name = "Custom",
                    Category = SelectedCategory,
                    SubCategory = SelectedSubCategory,
                    Roughness = Roughness,
                    Metallic = Metallic,
                    Transparency = Transparency,
                    NormalStrength = NormalStrength,
                    Clearcoat = Clearcoat,
                    Emission = Emission,
                    BaseColor = SelectedColor
                };

                await _presetService.SaveCustomPresetAsync(preset);
            }
            catch (Exception ex)
            {
                _errorHandler.HandleError(ex);
            }
        }

        [RelayCommand]
        private void MaterialTypeSelected(object selectedItem)
        {
            if (selectedItem is MaterialCategory category)
            {
                if (category.SubCategories.Count == 0)
                {
                    // 如果是叶子节点
                    SelectedSubCategory = category.Name;
                    ApplyPresetAsync(category.Name).FireAndForget();
                }
                else
                {
                    // 如果是父节点
                    SelectedCategory = category.Name;
                    UpdateSubCategories(category.Name);
                }
            }
        }

        private void InitializeMaterialCategories()
        {
            MaterialCategories.Clear();
            
            // 1. 木材
            var wood = new MaterialCategory("Wood", "나무");
            wood.SubCategories.Add(new MaterialCategory("Oak", "참나무"));
            wood.SubCategories.Add(new MaterialCategory("Maple", "단풍나무"));
            wood.SubCategories.Add(new MaterialCategory("Walnut", "호두나무"));
            wood.SubCategories.Add(new MaterialCategory("Pine", "소나무"));
            wood.SubCategories.Add(new MaterialCategory("Cedar", "삼나무"));
            MaterialCategories.Add(wood);

            // 2. 石材
            var stone = new MaterialCategory("Stone", "돌");
            stone.SubCategories.Add(new MaterialCategory("Marble", "대리석"));
            stone.SubCategories.Add(new MaterialCategory("Granite", "화강암"));
            stone.SubCategories.Add(new MaterialCategory("Limestone", "석회암"));
            stone.SubCategories.Add(new MaterialCategory("Sandstone", "사암"));
            stone.SubCategories.Add(new MaterialCategory("Slate", "점판암"));
            MaterialCategories.Add(stone);

            // 3. 金属
            var metal = new MaterialCategory("Metal", "금속");
            metal.SubCategories.Add(new MaterialCategory("Steel", "강철"));
            metal.SubCategories.Add(new MaterialCategory("Aluminum", "알루미늄"));
            metal.SubCategories.Add(new MaterialCategory("Copper", "구리"));
            metal.SubCategories.Add(new MaterialCategory("Brass", "황동"));
            metal.SubCategories.Add(new MaterialCategory("Stainless Steel", "스테인레스 강철"));
            MaterialCategories.Add(metal);

            // 4. 玻璃
            var glass = new MaterialCategory("Glass", "유리");
            glass.SubCategories.Add(new MaterialCategory("Clear Glass", "투명 유리"));
            glass.SubCategories.Add(new MaterialCategory("Frosted Glass", "유리 마스크"));
            glass.SubCategories.Add(new MaterialCategory("Colored Glass", "컬러 유리"));
            glass.SubCategories.Add(new MaterialCategory("Coated Glass", "코팅 유리"));
            MaterialCategories.Add(glass);

            // 5. 布料
            var fabric = new MaterialCategory("Fabric", "천");
            fabric.SubCategories.Add(new MaterialCategory("Cotton", "면천"));
            fabric.SubCategories.Add(new MaterialCategory("Silk", "모피"));
            fabric.SubCategories.Add(new MaterialCategory("Wool", "양모"));
            fabric.SubCategories.Add(new MaterialCategory("Leather", "가죽"));
            MaterialCategories.Add(fabric);

            // 6. 塑料
            var plastic = new MaterialCategory("Plastic", "플라스틱");
            plastic.SubCategories.Add(new MaterialCategory("ABS", "ABS"));
            plastic.SubCategories.Add(new MaterialCategory("PVC", "PVC"));
            plastic.SubCategories.Add(new MaterialCategory("Acrylic", "아크릴"));
            plastic.SubCategories.Add(new MaterialCategory("Polycarbonate", "폴리카보네이트"));
            MaterialCategories.Add(plastic);

            // 7. 混凝土
            var concrete = new MaterialCategory("Concrete", "콘크리트");
            concrete.SubCategories.Add(new MaterialCategory("Plain", "일반 콘크리트"));
            concrete.SubCategories.Add(new MaterialCategory("Exposed", "청수 콘크리트"));
            concrete.SubCategories.Add(new MaterialCategory("Polished", "폴시 콘크리트"));
            concrete.SubCategories.Add(new MaterialCategory("Stamped", "디자인 콘크리트"));
            MaterialCategories.Add(concrete);

            // 8. 陶瓷
            var ceramic = new MaterialCategory("Ceramic", "도자기");
            ceramic.SubCategories.Add(new MaterialCategory("Porcelain", "자기"));
            ceramic.SubCategories.Add(new MaterialCategory("Terracotta", "테라코타"));
            ceramic.SubCategories.Add(new MaterialCategory("Glazed", "유약"));
            MaterialCategories.Add(ceramic);

            // 9. 皮革
            var leather = new MaterialCategory("Leather", "가죽");
            leather.SubCategories.Add(new MaterialCategory("Full Grain", "풀 그레인"));
            leather.SubCategories.Add(new MaterialCategory("Top Grain", "탑 그레인"));
            leather.SubCategories.Add(new MaterialCategory("Suede", "스웨이드"));
            MaterialCategories.Add(leather);

            // 10. 橡胶
            var rubber = new MaterialCategory("Rubber", "고무");
            rubber.SubCategories.Add(new MaterialCategory("Natural", "천연 고무"));
            rubber.SubCategories.Add(new MaterialCategory("Synthetic", "합성 고무"));
            rubber.SubCategories.Add(new MaterialCategory("Silicone", "실리콘"));
            MaterialCategories.Add(rubber);

            // 11. 复合材料
            var composite = new MaterialCategory("Composite", "복합재료");
            composite.SubCategories.Add(new MaterialCategory("Carbon Fiber", "탄소 섬유"));
            composite.SubCategories.Add(new MaterialCategory("Fiberglass", "유리 섬유"));
            composite.SubCategories.Add(new MaterialCategory("Kevlar", "케블라"));
            MaterialCategories.Add(composite);

            // 12. 涂料
            var paint = new MaterialCategory("Paint", "페인트");
            paint.SubCategories.Add(new MaterialCategory("Matte", "무광"));
            paint.SubCategories.Add(new MaterialCategory("Glossy", "유광"));
            paint.SubCategories.Add(new MaterialCategory("Metallic", "메탈릭"));
            MaterialCategories.Add(paint);

            System.Diagnostics.Debug.WriteLine($"Initialized categories: {MaterialCategories.Count}");
            foreach (var category in MaterialCategories)
            {
                System.Diagnostics.Debug.WriteLine($"Category: {category.Name}, SubCategories: {category.SubCategories.Count}");
            }
        }

        partial void OnMaterialCategoriesChanged(ObservableCollection<MaterialCategory> value)
        {
            OnPropertyChanged(nameof(MaterialCategories));
        }
    }
}
