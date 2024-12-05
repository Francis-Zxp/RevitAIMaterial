using System;
using System.Threading.Tasks;

namespace RevitAIMaterial.Extensions
{
    public static class TaskExtensions
    {
        /// <summary>
        /// 执行异步任务但不等待结果
        /// </summary>
        /// <param name="task">要执行的任务</param>
        public static async void FireAndForget(this Task task)
        {
            try
            {
                await task;
            }
            catch (Exception ex)
            {
                // 记录错误但不抛出
                // 可以通过依赖注入获取 IErrorHandler，但为了避免复杂性，这里直接使用日志
                System.Diagnostics.Debug.WriteLine($"FireAndForget Error: {ex}");
            }
        }
    }
} 