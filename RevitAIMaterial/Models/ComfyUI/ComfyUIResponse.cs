using System.Collections.Generic;
using Newtonsoft.Json;

namespace RevitAIMaterial.Models.ComfyUI
{
    /// <summary>
    /// ComfyUI API响应模型
    /// </summary>
    public class ComfyUIResponse
    {
        /// <summary>
        /// 提示ID
        /// </summary>
        [JsonProperty("prompt_id")]
        public string PromptId { get; set; }

        /// <summary>
        /// 节点错误信息
        /// </summary>
        [JsonProperty("node_errors")]
        public Dictionary<string, NodeError> NodeErrors { get; set; }

        /// <summary>
        /// 错误信息
        /// </summary>
        [JsonProperty("error")]
        public string Error { get; set; }

        /// <summary>
        /// 检查响应是否包含错误
        /// </summary>
        public bool HasError()
        {
            return !string.IsNullOrEmpty(Error) || (NodeErrors?.Count > 0);
        }
    }

    /// <summary>
    /// 节点错误信息
    /// </summary>
    public class NodeError
    {
        /// <summary>
        /// 错误类型
        /// </summary>
        [JsonProperty("type")]
        public string Type { get; set; }

        /// <summary>
        /// 错误信息
        /// </summary>
        [JsonProperty("message")]
        public string Message { get; set; }

        /// <summary>
        /// 详细信息
        /// </summary>
        [JsonProperty("details")]
        public string Details { get; set; }
    }
}
