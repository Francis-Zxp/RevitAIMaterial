using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Media;
using RevitAIMaterial.Models;
using RevitAIMaterial.Services.Interfaces;
using MediaColor = System.Windows.Media.Color;

namespace RevitAIMaterial.Services.Implementations
{
    public class MaterialPresetService : IMaterialPresetService
    {
        private readonly Dictionary<string, MaterialParameters> _defaultPresets;
        private readonly Dictionary<string, MaterialPreset> _presets;

        public MaterialPresetService()
        {
            _presets = InitializePresets();
            _defaultPresets = InitializeDefaultPresets();
        }

        private Dictionary<string, MaterialParameters> InitializeDefaultPresets()
        {
            return new Dictionary<string, MaterialParameters>
            {
                // 1. 木材类 - 特点：中高粗糙度，强纹理
                {"Wood", MaterialParameters.CreateWoodPreset(0.7)},
                {"Oak", MaterialParameters.CreateWoodPreset(0.75)},      // 橡木较粗糙
                {"Maple", MaterialParameters.CreateWoodPreset(0.65)},    // 枫木较光滑
                {"Walnut", MaterialParameters.CreateWoodPreset(0.7)},    // 胡桃木中等
                {"Pine", MaterialParameters.CreateWoodPreset(0.8)},      // 松木最粗糙
                {"Cedar", MaterialParameters.CreateWoodPreset(0.75)},    // 雪松较粗糙

                // 2. 石材类 - 特点：高粗糙度，强法线
                {"Stone", MaterialParameters.CreateStonePreset(0.8)},
                {"Marble", MaterialParameters.CreateMarblePreset()},     // 大理石可抛光
                {"Granite", MaterialParameters.CreateGranitePreset()},   // 花岗岩结晶体
                {"Limestone", new MaterialParameters                     // 石灰岩多孔
                {
                    Roughness = 0.85,
                    Metallic = 0.0,
                    NormalStrength = 0.8,
                    ClearcoatStrength = 0.1
                }},
                {"Sandstone", new MaterialParameters                     // 砂岩最粗糙
                {
                    Roughness = 0.9,
                    Metallic = 0.0,
                    NormalStrength = 0.85
                }},

                // 3. 金属类 - 特点：金属度=1.0，可抛光
                {"Metal", MaterialParameters.CreateMetalPreset(0.2)},
                {"Steel", MaterialParameters.CreateMetalPreset(0.2)},
                {"Aluminum", MaterialParameters.CreateMetalPreset(0.15)},
                {"Copper", MaterialParameters.CreateMetalPreset(0.25)},
                {"Brass", MaterialParameters.CreateMetalPreset(0.3)},
                {"Stainless Steel", MaterialParameters.CreateMetalPreset(0.1)},

                // 4. 玻璃类 - 特点：高透明度，低粗糙度
                {"Glass", MaterialParameters.CreateGlassPreset(0.95)},
                {"Clear Glass", MaterialParameters.CreateGlassPreset(0.95)},
                {"Frosted Glass", new MaterialParameters
                {
                    Transparency = 0.8,
                    Roughness = 0.5,
                    Metallic = 0.0,
                    ClearcoatStrength = 0.3
                }},
                {"Colored Glass", new MaterialParameters
                {
                    Transparency = 0.9,
                    Roughness = 0.1,
                    Metallic = 0.0,
                    ClearcoatStrength = 0.8
                }},

                // 5. 布料类 - 特点：高粗糙度，强纹理
                {"Fabric", new MaterialParameters
                {
                    Roughness = 0.9,
                    Metallic = 0.0,
                    NormalStrength = 0.7
                }},
                {"Cotton", new MaterialParameters
                {
                    Roughness = 0.95,
                    Metallic = 0.0,
                    NormalStrength = 0.6
                }},
                {"Silk", new MaterialParameters
                {
                    Roughness = 0.3,
                    Metallic = 0.0,
                    NormalStrength = 0.4,
                    ClearcoatStrength = 0.2
                }},
                {"Wool", new MaterialParameters
                {
                    Roughness = 1.0,
                    Metallic = 0.0,
                    NormalStrength = 0.8
                }},

                // 6. 塑料类 - 特点：低粗糙度，有清漆
                {"Plastic", new MaterialParameters
                {
                    Roughness = 0.3,
                    Metallic = 0.0,
                    ClearcoatStrength = 0.5
                }},
                {"ABS", new MaterialParameters
                {
                    Roughness = 0.4,
                    Metallic = 0.0,
                    ClearcoatStrength = 0.3
                }},
                {"PVC", new MaterialParameters
                {
                    Roughness = 0.5,
                    Metallic = 0.0,
                    ClearcoatStrength = 0.2
                }},
                {"Acrylic", new MaterialParameters
                {
                    Roughness = 0.15,
                    Metallic = 0.0,
                    Transparency = 0.9,
                    ClearcoatStrength = 0.8
                }},

                // 7. 混凝土类 - 特点：高粗糙度
                {"Concrete", new MaterialParameters
                {
                    Roughness = 0.9,
                    Metallic = 0.0,
                    NormalStrength = 0.6
                }},
                {"Plain", new MaterialParameters
                {
                    Roughness = 0.85,
                    Metallic = 0.0,
                    NormalStrength = 0.7
                }},
                {"Polished", new MaterialParameters
                {
                    Roughness = 0.4,
                    Metallic = 0.0,
                    ClearcoatStrength = 0.2,
                    NormalStrength = 0.5
                }},

                // 8. 陶瓷类 - 特点：可抛光，高清漆
                {"Ceramic", new MaterialParameters
                {
                    Roughness = 0.3,
                    Metallic = 0.0,
                    ClearcoatStrength = 0.6
                }},
                {"Porcelain", new MaterialParameters
                {
                    Roughness = 0.1,
                    Metallic = 0.0,
                    ClearcoatStrength = 0.8
                }},
                {"Terracotta", new MaterialParameters
                {
                    Roughness = 0.8,
                    Metallic = 0.0,
                    NormalStrength = 0.7
                }},

                // 9. 皮革类 - 特点：中高粗糙度
                {"Leather", new MaterialParameters
                {
                    Roughness = 0.8,
                    Metallic = 0.0,
                    NormalStrength = 0.7
                }},
                {"Full Grain", new MaterialParameters
                {
                    Roughness = 0.7,
                    Metallic = 0.0,
                    NormalStrength = 0.8,
                    ClearcoatStrength = 0.2
                }},
                {"Suede", new MaterialParameters
                {
                    Roughness = 0.9,
                    Metallic = 0.0,
                    NormalStrength = 0.5
                }},

                // 10. 橡胶类 - 特点：高粗糙度
                {"Rubber", new MaterialParameters
                {
                    Roughness = 0.9,
                    Metallic = 0.0,
                    NormalStrength = 0.4
                }},
                {"Natural", new MaterialParameters
                {
                    Roughness = 0.85,
                    Metallic = 0.0,
                    NormalStrength = 0.5
                }},
                {"Synthetic", new MaterialParameters
                {
                    Roughness = 0.8,
                    Metallic = 0.0,
                    NormalStrength = 0.4
                }},

                // 11. 复合材料类 - 特点：多样化
                {"Composite", new MaterialParameters
                {
                    Roughness = 0.4,
                    Metallic = 0.1,
                    NormalStrength = 0.6
                }},
                {"Carbon Fiber", new MaterialParameters
                {
                    Roughness = 0.3,
                    Metallic = 0.2,
                    NormalStrength = 0.9
                }},
                {"Fiberglass", new MaterialParameters
                {
                    Roughness = 0.5,
                    Metallic = 0.0,
                    NormalStrength = 0.7,
                    Transparency = 0.3
                }},

                // 12. 涂料类 - 特点：可变粗糙度
                {"Paint", new MaterialParameters
                {
                    Roughness = 0.4,
                    Metallic = 0.0,
                    ClearcoatStrength = 0.5
                }},
                {"Matte", new MaterialParameters
                {
                    Roughness = 0.9,
                    Metallic = 0.0,
                    ClearcoatStrength = 0.0
                }},
                {"Glossy", new MaterialParameters
                {
                    Roughness = 0.1,
                    Metallic = 0.0,
                    ClearcoatStrength = 0.9
                }},
                {"Metallic Paint", new MaterialParameters
                {
                    Roughness = 0.3,
                    Metallic = 0.8,
                    ClearcoatStrength = 0.7
                }}
            };
        }

        private Dictionary<string, MaterialPreset> InitializePresets()
        {
            return new Dictionary<string, MaterialPreset>
            {
                // 木材预设
                ["Wood"] = new MaterialPreset 
                { 
                    Name = "Wood",
                    Category = "Wood",
                    Roughness = 0.7,
                    Metallic = 0.0,
                    Transparency = 0.0,
                    NormalStrength = 1.0,
                    Clearcoat = 0.0,
                    Emission = 0.0,
                    BaseColor = Colors.SaddleBrown
                },
                ["Wood_Oak"] = CreateWoodPreset("Oak", Colors.Sienna, 0.65),
                ["Wood_Maple"] = CreateWoodPreset("Maple", Colors.Tan, 0.6),
                // ... 其他木材预设

                // 石材预设
                ["Stone"] = new MaterialPreset 
                { 
                    Name = "Stone",
                    Category = "Stone",
                    Roughness = 0.8,
                    Metallic = 0.0,
                    Transparency = 0.0,
                    NormalStrength = 1.0,
                    Clearcoat = 0.0,
                    Emission = 0.0,
                    BaseColor = Colors.Gray
                },
                // ... 其他石材预设

                // ... 保留其他所有预设
            };
        }

        // 保留所有辅助方法
        private MaterialPreset CreateWoodPreset(string name, MediaColor color, double roughness)
        {
            return new MaterialPreset
            {
                Name = name,
                Category = "Wood",
                SubCategory = name,
                Roughness = roughness,
                Metallic = 0.0,
                Transparency = 0.0,
                NormalStrength = 1.0,
                Clearcoat = 0.1,
                Emission = 0.0,
                BaseColor = color
            };
        }

        // ... 保留其他创建预设的方法

        public Task<MaterialParameters> GetPresetAsync(string category, string subCategory = null)
        {
            // 先尝试获取标准化参数
            var key = string.IsNullOrEmpty(subCategory) ? category : subCategory;
            if (_defaultPresets.TryGetValue(key, out var parameters))
            {
                return Task.FromResult(parameters);
            }

            // 如果没有标准化参数，尝试从预设中获取
            string presetKey = string.IsNullOrEmpty(subCategory) ? category : $"{category}_{subCategory}";
            if (_presets.TryGetValue(presetKey, out var preset))
            {
                return Task.FromResult(new MaterialParameters
                {
                    Roughness = preset.Roughness,
                    Metallic = preset.Metallic,
                    Transparency = preset.Transparency,
                    NormalStrength = preset.NormalStrength,
                    ClearcoatStrength = preset.Clearcoat,
                    EmissionStrength = preset.Emission
                });
            }

            return Task.FromResult(new MaterialParameters());
        }

        public async Task<IEnumerable<MaterialPreset>> GetAllPresetsAsync()
        {
            return await Task.FromResult(_presets.Values);
        }

        public async Task SaveCustomPresetAsync(MaterialPreset preset)
        {
            if (preset == null) throw new ArgumentNullException(nameof(preset));
            
            preset.IsCustom = true;
            _presets[$"Custom_{preset.Name}"] = preset;
            await Task.CompletedTask;
        }
    }
} 