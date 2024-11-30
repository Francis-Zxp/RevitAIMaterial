using System.Collections.Generic;
using Newtonsoft.Json;

namespace RevitAIMaterial.Models.ComfyUI
{
    /// <summary>
    /// ComfyUI历史记录响应
    /// </summary>
    public class ComfyUIHistory
    {
        /// <summary>
        /// 输出信息
        /// </summary>
        [JsonProperty("outputs")]
        public Dictionary<string, NodeOutput> Outputs { get; set; }
    }

    /// <summary>
    /// 节点输出信息
    /// </summary>
    public class NodeOutput
    {
        /// <summary>
        /// 生成的图片信息
        /// </summary>
        [JsonProperty("images")]
        public List<ImageInfo> Images { get; set; }
    }

    /// <summary>
    /// 图片信息
    /// </summary>
    public class ImageInfo
    {
        /// <summary>
        /// 文件名
        /// </summary>
        [JsonProperty("filename")]
        public string Filename { get; set; }

        /// <summary>
        /// 类型
        /// </summary>
        [JsonProperty("type")]
        public string Type { get; set; }

        /// <summary>
        /// 子类型
        /// </summary>
        [JsonProperty("subfolder")]
        public string Subfolder { get; set; }
    }
}
