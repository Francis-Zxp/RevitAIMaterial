using RevitAIMaterial.Models;
using RevitAIMaterial.Services.Interfaces;
using System;
using System.IO;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace RevitAIMaterial.Services.Implementations
{
    public class AIService : IAIService
    {
        private readonly IErrorHandler _errorHandler;
        private readonly IProgressNotifier _progressNotifier;
        private readonly string _comfyUIUrl;
        private readonly string _workflowPath;
        private ComfyUIClient _comfyUIClient;

        public AIService(
            IErrorHandler errorHandler,
            IProgressNotifier progressNotifier,
            string comfyUIUrl,
            string workflowPath)
        {
            _errorHandler = errorHandler ?? throw new ArgumentNullException(nameof(errorHandler));
            _progressNotifier = progressNotifier ?? throw new ArgumentNullException(nameof(progressNotifier));
            _comfyUIUrl = comfyUIUrl ?? throw new ArgumentNullException(nameof(comfyUIUrl));
            _workflowPath = workflowPath ?? throw new ArgumentNullException(nameof(workflowPath));
        }

        public async Task InitializeAsync()
        {
            try
            {
                _comfyUIClient = new ComfyUIClient(_comfyUIUrl, _errorHandler, _progressNotifier);
                await _comfyUIClient.ConnectWebSocketAsync();
            }
            catch (Exception ex)
            {
                _errorHandler.HandleError(ex);
                throw;
            }
        }

        public async Task<bool> ValidateDescriptionAsync(string description)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(description))
                {
                    return false;
                }

                // 基本验证：描述长度至少10个字符
                if (description.Length < 10)
                {
                    return false;
                }

                // TODO: 可以添加更多验证逻辑，比如关键词检查等

                return true;
            }
            catch (Exception ex)
            {
                _errorHandler.HandleError(ex);
                throw;
            }
        }

        public async Task<MaterialGenerationResult> GenerateMaterialAsync(MaterialGenerationRequest request)
        {
            try
            {
                // 加载工作流
                var workflow = await _comfyUIClient.LoadWorkflowAsync(_workflowPath);
                
                // 提交工作流并获取promptId
                var promptId = await _comfyUIClient.SubmitWorkflowAsync(
                    workflow,
                    request.Prompt,
                    request.NegativePrompt
                );

                // 获取生成的图片
                var imageData = await _comfyUIClient.GetImageAsync(promptId);

                // TODO: 使用AI分析生成的图片，提取合适的材质参数
                // 目前使用请求中的参数
                return new MaterialGenerationResult
                {
                    MaterialName = request.MaterialName,
                    Category = request.Category,
                    Transparency = request.Transparency,
                    Shininess = request.Shininess,
                    Smoothness = request.Smoothness,
                    DiffuseMap = imageData,
                    // TODO: 生成其他贴图
                    NormalMap = null,
                    RoughnessMap = null,
                    AdditionalProperties = null
                };
            }
            catch (Exception ex)
            {
                _errorHandler.HandleError(ex);
                throw;
            }
        }

        public async ValueTask DisposeAsync()
        {
            if (_comfyUIClient != null)
            {
                await _comfyUIClient.CloseAsync();
            }
        }
    }
}
