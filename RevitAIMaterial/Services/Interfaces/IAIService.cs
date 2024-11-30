using RevitAIMaterial.Models;
using System;
using System.Threading.Tasks;

namespace RevitAIMaterial.Services.Interfaces
{
    /// <summary>
    /// AI服务接口
    /// </summary>
    public interface IAIService : IAsyncDisposable
    {
        /// <summary>
        /// 初始化AI服务
        /// </summary>
        Task InitializeAsync();

        /// <summary>
        /// 验证材质描述
        /// </summary>
        /// <param name="description">材质描述</param>
        /// <returns>是否有效</returns>
        Task<bool> ValidateDescriptionAsync(string description);

        /// <summary>
        /// 生成材质
        /// </summary>
        /// <param name="request">生成请求</param>
        /// <returns>生成结果</returns>
        Task<MaterialGenerationResult> GenerateMaterialAsync(MaterialGenerationRequest request);

        ValueTask DisposeAsync();
    }
}
