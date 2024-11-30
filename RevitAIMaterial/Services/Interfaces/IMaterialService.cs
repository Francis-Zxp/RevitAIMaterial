using RevitAIMaterial.Models;
using System.Threading.Tasks;

namespace RevitAIMaterial.Services.Interfaces
{
    public interface IMaterialService
    {
        /// <summary>
        /// 创建材质
        /// </summary>
        /// <param name="result">材质生成结果</param>
        Task CreateMaterialAsync(MaterialGenerationResult result);

        /// <summary>
        /// 应用材质到选中的元素
        /// </summary>
        /// <param name="materialName">材质名称</param>
        Task ApplyMaterialToSelectionAsync(string materialName);

        /// <summary>
        /// 检查材质是否存在
        /// </summary>
        /// <param name="materialName">材质名称</param>
        /// <returns>是否存在</returns>
        Task<bool> MaterialExistsAsync(string materialName);

        /// <summary>
        /// 删除材质
        /// </summary>
        /// <param name="materialName">材质名称</param>
        Task DeleteMaterialAsync(string materialName);

        /// <summary>
        /// 从Revit项目加载材质
        /// </summary>
        /// <param name="materialName">材质名称</param>
        /// <returns>加载的材质</returns>
        Task<MaterialGenerationResult> LoadMaterialFromProjectAsync(string materialName);
    }
}
