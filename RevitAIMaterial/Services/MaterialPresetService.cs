using System.Collections.Generic;
using System.Threading.Tasks;
using RevitAIMaterial.Models;
using RevitAIMaterial.Services.Interfaces;

namespace RevitAIMaterial.Services
{
    public class MaterialPresetService : IMaterialPresetService
    {
        private readonly Dictionary<string, MaterialParameters> _defaultPresets;

        public MaterialPresetService()
        {
            _defaultPresets = new Dictionary<string, MaterialParameters>
            {
                // 金属类
                {"Steel", MaterialParameters.CreateMetalPreset(0.2)},
                {"Aluminum", MaterialParameters.CreateMetalPreset(0.15)},
                {"Copper", MaterialParameters.CreateMetalPreset(0.25)},
                {"Brass", MaterialParameters.CreateMetalPreset(0.3)},
                {"Stainless Steel", MaterialParameters.CreateMetalPreset(0.1)},

                // 玻璃类
                {"Clear Glass", MaterialParameters.CreateGlassPreset(0.95)},
                {"Frosted Glass", MaterialParameters.CreateGlassPreset(0.8)},
                
                // ... 其他预设
            };
        }

        public Task<MaterialParameters> GetPresetAsync(string category, string subCategory = null)
        {
            var key = string.IsNullOrEmpty(subCategory) ? category : subCategory;
            return Task.FromResult(_defaultPresets.GetValueOrDefault(key, new MaterialParameters()));
        }

        public async Task<IEnumerable<MaterialPreset>> GetAllPresetsAsync()
        {
            // 返回所有预设
            return await Task.FromResult(new List<MaterialPreset>());  // 临时实现
        }

        public async Task SaveCustomPresetAsync(MaterialPreset preset)
        {
            // 保存自定义预设
            await Task.CompletedTask;  // 临时实现
        }
    }
} 