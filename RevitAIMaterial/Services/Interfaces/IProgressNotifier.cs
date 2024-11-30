using System;

namespace RevitAIMaterial.Services.Interfaces
{
    /// <summary>
    /// 进度通知接口
    /// </summary>
    public interface IProgressNotifier
    {
        /// <summary>
        /// 进度更新事件
        /// </summary>
        event EventHandler<ProgressEventArgs> ProgressUpdated;

        /// <summary>
        /// 更新进度
        /// </summary>
        /// <param name="progress">进度值(0-100)</param>
        /// <param name="message">进度消息</param>
        void UpdateProgress(int progress, string message);
    }

    /// <summary>
    /// 进度事件参数
    /// </summary>
    public class ProgressEventArgs : EventArgs
    {
        /// <summary>
        /// 进度值(0-100)
        /// </summary>
        public int Progress { get; }

        /// <summary>
        /// 进度消息
        /// </summary>
        public string Message { get; }

        /// <summary>
        /// 创建进度事件参数
        /// </summary>
        /// <param name="progress">进度值</param>
        /// <param name="message">消息</param>
        public ProgressEventArgs(int progress, string message)
        {
            Progress = progress;
            Message = message;
        }
    }
}
