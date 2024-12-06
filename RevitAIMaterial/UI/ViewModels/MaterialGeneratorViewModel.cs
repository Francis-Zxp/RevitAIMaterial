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

        [RelayCommand]
        private void MaterialTypeSelected(object selectedItem)
        {
            if (selectedItem is MaterialCategory category)
            {
                if (category.SubCategories.Count == 0)
                {
                    // 如果是叶子节点，直接应用子类别预设
                    SelectedCategory = category.Parent?.Name;  // 需要添加 Parent 属性
                    SelectedSubCategory = category.Name;
                    ApplyPresetAsync(SelectedCategory, category.Name).FireAndForget();
                }
                else
                {
                    // 如果是父节点，应用父类别预设
                    SelectedCategory = category.Name;
                    SelectedSubCategory = null;
                    UpdateSubCategories(category.Name);
                    ApplyPresetAsync(category.Name).FireAndForget();
                }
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
                    // 确保属性名称匹配
                    Roughness = preset.Roughness;
                    Metallic = preset.Metallic;
                    Transparency = preset.Transparency;
                    NormalStrength = preset.NormalStrength;
                    Clearcoat = preset.ClearcoatStrength;  // 使用正确的属性名
                    Emission = preset.EmissionStrength;     // 使用正确的属性名
                }
            }
            catch (Exception ex)
            {
                _errorHandler.HandleError(ex);
            }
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

        private void InitializeMaterialCategories()
        {
            MaterialCategories.Clear();
            
            // 1. 木材类 - 基于真实木材物理特性
            var wood = new MaterialCategory("Wood", "Wood");

            // 橡木 - 深色、粗糙纹理、较高强度
            var oak = new MaterialCategory("Oak", "Oak") { 
                Parent = wood,
                DefaultParameters = new MaterialParameters {
                    Roughness = 0.75,        // 较粗糙表面
                    Metallic = 0.0,         // 非金属
                    Transparency = 0.0,     // 不透明
                    NormalStrength = 0.85,  // 明显的木纹纹理
                    ClearcoatStrength = 0.1,// 轻微自然光泽
                    Color = Colors.Sienna   // 赤褐色
                }
            };

            // 枫木 - 浅色、细腻纹理
            var maple = new MaterialCategory("Maple", "Maple") { 
                Parent = wood,
                DefaultParameters = new MaterialParameters {
                    Roughness = 0.65,       // 较光滑
                    Metallic = 0.0,
                    Transparency = 0.0,
                    NormalStrength = 0.75,  // 较细腻的纹理
                    ClearcoatStrength = 0.15,
                    Color = Colors.Tan      // 棕褐色
                }
            };

            // 胡桃木 - 深色、优雅纹理
            var walnut = new MaterialCategory("Walnut", "Walnut") { 
                Parent = wood,
                DefaultParameters = new MaterialParameters {
                    Roughness = 0.7,
                    Metallic = 0.0,
                    Transparency = 0.0,
                    NormalStrength = 0.8,   // 中等纹理
                    ClearcoatStrength = 0.2,
                    Color = Colors.SaddleBrown // 深棕色
                }
            };

            // 松木 - 浅色、明显纹理
            var pine = new MaterialCategory("Pine", "Pine") { 
                Parent = wood,
                DefaultParameters = new MaterialParameters {
                    Roughness = 0.8,        // 较软木材
                    Metallic = 0.0,
                    Transparency = 0.0,
                    NormalStrength = 0.7,   // 较明显的年轮纹理
                    ClearcoatStrength = 0.05,
                    Color = Colors.Wheat    // 浅黄褐色
                }
            };

            // 雪松 - 红褐色、均匀纹理
            var cedar = new MaterialCategory("Cedar", "Cedar") { 
                Parent = wood,
                DefaultParameters = new MaterialParameters {
                    Roughness = 0.75,
                    Metallic = 0.0,
                    Transparency = 0.0,
                    NormalStrength = 0.75,  // 均匀的纹理
                    ClearcoatStrength = 0.1,
                    Color = Colors.Peru     // 红褐色
                }
            };

            wood.SubCategories.Add(oak);
            wood.SubCategories.Add(maple);
            wood.SubCategories.Add(walnut);
            wood.SubCategories.Add(pine);
            wood.SubCategories.Add(cedar);
            MaterialCategories.Add(wood);

            // 2. 石材
            var stone = new MaterialCategory("Stone", "Stone");
            var marble = new MaterialCategory("Marble", "Marble") { Parent = stone };
            var granite = new MaterialCategory("Granite", "Granite") { Parent = stone };
            var limestone = new MaterialCategory("Limestone", "Limestone") { Parent = stone };
            var sandstone = new MaterialCategory("Sandstone", "Sandstone") { Parent = stone };
            var slate = new MaterialCategory("Slate", "Slate") { Parent = stone };
            stone.SubCategories.Add(marble);
            stone.SubCategories.Add(granite);
            stone.SubCategories.Add(limestone);
            stone.SubCategories.Add(sandstone);
            stone.SubCategories.Add(slate);
            MaterialCategories.Add(stone);

            // 3. 金属
            var metal = new MaterialCategory("Metal", "Metal");
            var steel = new MaterialCategory("Steel", "Steel") { Parent = metal };
            var aluminum = new MaterialCategory("Aluminum", "Aluminum") { Parent = metal };
            var copper = new MaterialCategory("Copper", "Copper") { Parent = metal };
            var brass = new MaterialCategory("Brass", "Brass") { Parent = metal };
            var stainlessSteel = new MaterialCategory("Stainless Steel", "Stainless Steel") { Parent = metal };
            metal.SubCategories.Add(steel);
            metal.SubCategories.Add(aluminum);
            metal.SubCategories.Add(copper);
            metal.SubCategories.Add(brass);
            metal.SubCategories.Add(stainlessSteel);
            MaterialCategories.Add(metal);

            // 4. 玻璃
            var glass = new MaterialCategory("Glass", "Glass");
            glass.SubCategories.Add(new MaterialCategory("Clear Glass", "Clear Glass"));
            glass.SubCategories.Add(new MaterialCategory("Frosted Glass", "Frosted Glass"));
            glass.SubCategories.Add(new MaterialCategory("Colored Glass", "Colored Glass"));
            glass.SubCategories.Add(new MaterialCategory("Coated Glass", "Coated Glass"));
            MaterialCategories.Add(glass);

            // 5. 布料
            var fabric = new MaterialCategory("Fabric", "Fabric");
            fabric.SubCategories.Add(new MaterialCategory("Cotton", "Cotton"));
            fabric.SubCategories.Add(new MaterialCategory("Silk", "Silk"));
            fabric.SubCategories.Add(new MaterialCategory("Wool", "Wool"));
            fabric.SubCategories.Add(new MaterialCategory("Leather", "Leather"));
            MaterialCategories.Add(fabric);

            // 6. 塑料
            var plastic = new MaterialCategory("Plastic", "Plastic");
            plastic.SubCategories.Add(new MaterialCategory("ABS", "ABS"));
            plastic.SubCategories.Add(new MaterialCategory("PVC", "PVC"));
            plastic.SubCategories.Add(new MaterialCategory("Acrylic", "Acrylic"));
            plastic.SubCategories.Add(new MaterialCategory("Polycarbonate", "Polycarbonate"));
            MaterialCategories.Add(plastic);

            // 7. 混凝土
            var concrete = new MaterialCategory("Concrete", "Concrete");
            concrete.SubCategories.Add(new MaterialCategory("Plain", "Plain"));
            concrete.SubCategories.Add(new MaterialCategory("Exposed", "Exposed"));
            concrete.SubCategories.Add(new MaterialCategory("Polished", "Polished"));
            concrete.SubCategories.Add(new MaterialCategory("Stamped", "Stamped"));
            MaterialCategories.Add(concrete);

            // 8. 陶瓷
            var ceramic = new MaterialCategory("Ceramic", "Ceramic");
            ceramic.SubCategories.Add(new MaterialCategory("Porcelain", "Porcelain"));
            ceramic.SubCategories.Add(new MaterialCategory("Terracotta", "Terracotta"));
            ceramic.SubCategories.Add(new MaterialCategory("Glazed", "Glazed"));
            MaterialCategories.Add(ceramic);

            // 9. 皮革
            var leather = new MaterialCategory("Leather", "Leather");
            leather.SubCategories.Add(new MaterialCategory("Full Grain", "Full Grain"));
            leather.SubCategories.Add(new MaterialCategory("Top Grain", "Top Grain"));
            leather.SubCategories.Add(new MaterialCategory("Suede", "Suede"));
            MaterialCategories.Add(leather);

            // 10. 橡胶
            var rubber = new MaterialCategory("Rubber", "Rubber");
            rubber.SubCategories.Add(new MaterialCategory("Natural", "Natural"));
            rubber.SubCategories.Add(new MaterialCategory("Synthetic", "Synthetic"));
            rubber.SubCategories.Add(new MaterialCategory("Silicone", "Silicone"));
            MaterialCategories.Add(rubber);

            // 11. 复合材料
            var composite = new MaterialCategory("Composite", "Composite");
            composite.SubCategories.Add(new MaterialCategory("Carbon Fiber", "Carbon Fiber"));
            composite.SubCategories.Add(new MaterialCategory("Fiberglass", "Fiberglass"));
            composite.SubCategories.Add(new MaterialCategory("Kevlar", "Kevlar"));
            MaterialCategories.Add(composite);

            // 12. 涂料
            var paint = new MaterialCategory("Paint", "Paint");
            paint.SubCategories.Add(new MaterialCategory("Matte", "Matte"));
            paint.SubCategories.Add(new MaterialCategory("Glossy", "Glossy"));
            paint.SubCategories.Add(new MaterialCategory("Metallic", "Metallic"));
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
