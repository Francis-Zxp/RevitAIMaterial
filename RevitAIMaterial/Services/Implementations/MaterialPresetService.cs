using RevitAIMaterial.Models;
using RevitAIMaterial.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Media;
using MediaColor = System.Windows.Media.Color;

namespace RevitAIMaterial.Services.Implementations
{
    public class MaterialPresetService : IMaterialPresetService
    {
        private readonly Dictionary<string, MaterialPreset> _presets;

        public MaterialPresetService()
        {
            _presets = InitializePresets();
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
                ["Wood_Walnut"] = CreateWoodPreset("Walnut", Colors.SaddleBrown, 0.7),
                ["Wood_Pine"] = CreateWoodPreset("Pine", Colors.Wheat, 0.55),
                ["Wood_Cedar"] = CreateWoodPreset("Cedar", Colors.Peru, 0.6),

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
                ["Stone_Marble"] = CreateStonePreset("Marble", Colors.WhiteSmoke, 0.3),
                ["Stone_Granite"] = CreateStonePreset("Granite", Colors.DarkGray, 0.7),
                ["Stone_Limestone"] = CreateStonePreset("Limestone", Colors.Beige, 0.75),
                ["Stone_Sandstone"] = CreateStonePreset("Sandstone", Colors.Tan, 0.8),
                ["Stone_Slate"] = CreateStonePreset("Slate", Colors.DarkSlateGray, 0.6),

                // 金属预设
                ["Metal"] = new MaterialPreset 
                { 
                    Name = "Metal",
                    Category = "Metal",
                    Roughness = 0.1,
                    Metallic = 1.0,
                    Transparency = 0.0,
                    NormalStrength = 1.0,
                    Clearcoat = 0.5,
                    Emission = 0.0,
                    BaseColor = Colors.Silver
                },
                ["Metal_Steel"] = CreateMetalPreset("Steel", Colors.LightSlateGray, 0.2),
                ["Metal_Aluminum"] = CreateMetalPreset("Aluminum", Colors.Gainsboro, 0.15),
                ["Metal_Copper"] = CreateMetalPreset("Copper", Colors.Peru, 0.2),
                ["Metal_Brass"] = CreateMetalPreset("Brass", Colors.DarkGoldenrod, 0.25),
                ["Metal_StainlessSteel"] = CreateMetalPreset("Stainless Steel", Colors.LightGray, 0.1),

                // 玻璃预设
                ["Glass"] = new MaterialPreset 
                { 
                    Name = "Glass",
                    Category = "Glass",
                    Roughness = 0.0,
                    Metallic = 0.0,
                    Transparency = 0.9,
                    NormalStrength = 0.5,
                    Clearcoat = 1.0,
                    Emission = 0.0,
                    BaseColor = Colors.White
                },
                ["Glass_Clear"] = CreateGlassPreset("Clear", Colors.White, 0.95),
                ["Glass_Frosted"] = CreateGlassPreset("Frosted", Colors.WhiteSmoke, 0.5, 0.3),
                ["Glass_Colored"] = CreateGlassPreset("Colored", Colors.LightBlue, 0.8),
                ["Glass_Coated"] = CreateGlassPreset("Coated", Colors.LightGray, 0.9, 0.1),

                // 更多预设...
            };
        }

        // 辅助方法来创建特定类型的预设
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

        private MaterialPreset CreateStonePreset(string name, MediaColor color, double roughness)
        {
            return new MaterialPreset
            {
                Name = name,
                Category = "Stone",
                SubCategory = name,
                Roughness = roughness,
                Metallic = 0.0,
                Transparency = 0.0,
                NormalStrength = 1.0,
                Clearcoat = 0.0,
                Emission = 0.0,
                BaseColor = color
            };
        }

        private MaterialPreset CreateMetalPreset(string name, MediaColor color, double roughness)
        {
            return new MaterialPreset
            {
                Name = name,
                Category = "Metal",
                SubCategory = name,
                Roughness = roughness,
                Metallic = 1.0,
                Transparency = 0.0,
                NormalStrength = 0.8,
                Clearcoat = 0.5,
                Emission = 0.0,
                BaseColor = color
            };
        }

        private MaterialPreset CreateGlassPreset(string name, MediaColor color, double transparency, double roughness = 0.0)
        {
            return new MaterialPreset
            {
                Name = name,
                Category = "Glass",
                SubCategory = name,
                Roughness = roughness,
                Metallic = 0.0,
                Transparency = transparency,
                NormalStrength = 0.5,
                Clearcoat = 1.0,
                Emission = 0.0,
                BaseColor = color
            };
        }

        public async Task<MaterialPreset> GetPresetAsync(string category, string subCategory = null)
        {
            string key = string.IsNullOrEmpty(subCategory) ? category : $"{category}_{subCategory}";
            return await Task.FromResult(_presets.TryGetValue(key, out var preset) ? preset : null);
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

        public async Task<bool> DeleteCustomPresetAsync(string name)
        {
            string key = $"Custom_{name}";
            if (_presets.TryGetValue(key, out var preset) && preset.IsCustom)
            {
                return await Task.FromResult(_presets.Remove(key));
            }
            return await Task.FromResult(false);
        }
    }
} 