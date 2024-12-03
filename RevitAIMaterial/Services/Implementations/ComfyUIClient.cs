using System;
using System.IO;
using System.Net.Http;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RevitAIMaterial.Models;
using RevitAIMaterial.Models.ComfyUI;
using RevitAIMaterial.Services.Interfaces;

namespace RevitAIMaterial.Services.Implementations
{
    /// <summary>
    /// ComfyUI API客户端
    /// </summary>
    public class ComfyUIClient : IDisposable
    {
        private readonly string _baseUrl;
        private readonly HttpClient _httpClient;
        private readonly IErrorHandler _errorHandler;
        private readonly IProgressNotifier _progressNotifier;
        private ClientWebSocket? _webSocket;
        private const int MaxRetries = 3;
        private const int RetryDelayMs = 1000;

        public ComfyUIClient(string baseUrl, IErrorHandler errorHandler, IProgressNotifier progressNotifier)
        {
            _baseUrl = baseUrl.TrimEnd('/');
            _httpClient = new HttpClient();
            _errorHandler = errorHandler;
            _progressNotifier = progressNotifier;
            _webSocket = new ClientWebSocket();
        }

        /// <summary>
        /// 连接到WebSocket以接收进度更新
        /// </summary>
        public async Task ConnectWebSocketAsync()
        {
            try
            {
                _webSocket = new ClientWebSocket();
                var wsUrl = _baseUrl.Replace("http://", "ws://") + "/ws";
                await _webSocket.ConnectAsync(new Uri(wsUrl), CancellationToken.None);
            }
            catch (Exception ex)
            {
                _errorHandler.HandleError(ex);
                throw new ComfyUIException("Failed to connect to ComfyUI WebSocket", ex);
            }
        }

        /// <summary>
        /// 提交工作流
        /// </summary>
        public async Task<string> SubmitWorkflowAsync(JObject workflow, string prompt, string negativePrompt)
        {
            try
            {
                _progressNotifier?.UpdateProgress(0, "正在准备生成材质...");

                // 更新提示词 - 添加空检查
                if (workflow["13"]?["inputs"] is JObject inputs13)
                {
                    inputs13["text"] = prompt;
                }
                if (workflow["14"]?["inputs"] is JObject inputs14)
                {
                    inputs14["text"] = negativePrompt;
                }

                // 生成随机种子 - 添加空检查
                if (workflow["10"]?["inputs"] is JObject inputs10)
                {
                    inputs10["seed"] = new Random().Next();
                }

                _progressNotifier?.UpdateProgress(20, "正在提交生成请求...");

                var response = await _httpClient.PostAsync(
                    $"{_baseUrl}/prompt",
                    new StringContent(workflow.ToString(), Encoding.UTF8, "application/json")
                );

                response.EnsureSuccessStatusCode();
                var result = await response.Content.ReadAsStringAsync();
                var comfyResponse = JsonConvert.DeserializeObject<ComfyUIResponse>(result);

                if (comfyResponse.HasError())
                {
                    throw new ComfyUIException(comfyResponse.Error ?? "Unknown error occurred");
                }

                _progressNotifier?.UpdateProgress(40, "请求已提交，正在生成...");
                return comfyResponse.PromptId;
            }
            catch (ComfyUIException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _errorHandler.HandleError(ex);
                throw new ComfyUIException("Failed to submit workflow", ex);
            }
        }

        /// <summary>
        /// 获取生成的图片
        /// </summary>
        public async Task<byte[]> GetImageAsync(string promptId)
        {
            try
            {
                for (int retry = 0; retry < MaxRetries; retry++)
                {
                    _progressNotifier?.UpdateProgress(
                        40 + ((retry + 1) * 15),
                        $"正在检查生成进度... ({retry + 1}/{MaxRetries})"
                    );

                    var response = await _httpClient.GetAsync($"{_baseUrl}/history/{promptId}");
                    if (!response.IsSuccessStatusCode)
                    {
                        if (retry == MaxRetries - 1)
                        {
                            throw new ComfyUIException($"Failed to get history after {MaxRetries} attempts");
                        }
                        await Task.Delay(RetryDelayMs);
                        continue;
                    }

                    var result = await response.Content.ReadAsStringAsync();
                    var history = JsonConvert.DeserializeObject<Dictionary<string, ComfyUIHistory>>(result);

                    if (history.TryGetValue(promptId, out var promptHistory) &&
                        promptHistory.Outputs?.TryGetValue("16", out var output) == true &&
                        output.Images?.Count > 0)
                    {
                        _progressNotifier?.UpdateProgress(90, "正在下载生成的材质...");
                        var imageName = output.Images[0].Filename;
                        var imageResponse = await _httpClient.GetAsync($"{_baseUrl}/view?filename={imageName}");
                        imageResponse.EnsureSuccessStatusCode();
                        var imageData = await imageResponse.Content.ReadAsByteArrayAsync();
                        _progressNotifier?.UpdateProgress(100, "材质生成完成！");
                        return imageData;
                    }

                    if (retry < MaxRetries - 1)
                    {
                        await Task.Delay(RetryDelayMs);
                    }
                }

                throw new ComfyUIException("Image generation timeout or failed");
            }
            catch (ComfyUIException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _errorHandler.HandleError(ex);
                throw new ComfyUIException("Failed to get generated image", ex);
            }
        }

        /// <summary>
        /// 加载工作流
        /// </summary>
        public async Task<JObject> LoadWorkflowAsync(string workflowPath)
        {
            try
            {
                var json = await File.ReadAllTextAsync(workflowPath);
                return JObject.Parse(json);
            }
            catch (Exception ex)
            {
                _errorHandler.HandleError(ex);
                throw new ComfyUIException("Failed to load workflow file", ex);
            }
        }

        /// <summary>
        /// 关闭连接
        /// </summary>
        public async Task CloseAsync()
        {
            if (_webSocket != null)
            {
                try
                {
                    await _webSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Closing", CancellationToken.None);
                }
                catch (Exception ex)
                {
                    _errorHandler.HandleError(ex);
                }
                finally
                {
                    _webSocket.Dispose();
                }
            }
            _httpClient.Dispose();
        }

        public void Dispose()
        {
            CloseAsync().Wait();
        }
    }
}
