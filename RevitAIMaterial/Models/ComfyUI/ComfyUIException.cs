using System;

namespace RevitAIMaterial.Models.ComfyUI
{
    /// <summary>
    /// ComfyUI异常
    /// </summary>
    public class ComfyUIException : Exception
    {
        /// <summary>
        /// 节点ID
        /// </summary>
        public string NodeId { get; }

        /// <summary>
        /// 错误类型
        /// </summary>
        public string ErrorType { get; }

        /// <summary>
        /// 创建ComfyUI异常
        /// </summary>
        /// <param name="message">错误信息</param>
        public ComfyUIException(string message) : base(message)
        {
        }

        /// <summary>
        /// 创建ComfyUI异常
        /// </summary>
        /// <param name="message">错误信息</param>
        /// <param name="nodeId">节点ID</param>
        /// <param name="errorType">错误类型</param>
        public ComfyUIException(string message, string nodeId, string errorType) 
            : base(message)
        {
            NodeId = nodeId;
            ErrorType = errorType;
        }

        /// <summary>
        /// 创建ComfyUI异常
        /// </summary>
        /// <param name="message">错误信息</param>
        /// <param name="innerException">内部异常</param>
        public ComfyUIException(string message, Exception innerException) 
            : base(message, innerException)
        {
        }
    }
}
