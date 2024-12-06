using RevitAIMaterial.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RevitAIMaterial.Services.Interfaces
{
    public interface IMaterialPresetService
    {
        Task<MaterialParameters> GetPresetAsync(string category, string subCategory = null);
        Task<IEnumerable<MaterialPreset>> GetAllPresetsAsync();
        Task SaveCustomPresetAsync(MaterialPreset preset);
    }
} 