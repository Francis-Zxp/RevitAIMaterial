using Autodesk.Revit.UI;
using Autodesk.Revit.ApplicationServices;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using RevitAIMaterial.Services.Implementations;
using RevitAIMaterial.Services.Interfaces;
using System;
using System.IO;
using System.Threading.Tasks;
using Serilog;
using Serilog.Extensions.Logging;
using RevitAIMaterial.UI.ViewModels;

namespace RevitAIMaterial
{
    public class App : IExternalApplication
    {
        public static IServiceProvider ServiceProvider { get; private set; }
        private static UIControlledApplication _uiControlledApplication;
        private static string LogPath => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
            "Autodesk", "Revit", "Addins", "2025", "RevitAIMaterial", "logs", "log.txt");

        public Result OnStartup(UIControlledApplication application)
        {
            try
            {
                _uiControlledApplication = application;

                // 确保日志目录存在
                Directory.CreateDirectory(Path.GetDirectoryName(LogPath));

                // 配置 Serilog
                var serilogLogger = new LoggerConfiguration()
                    .MinimumLevel.Debug()
                    .WriteTo.File(LogPath, rollingInterval: RollingInterval.Day)
                    .CreateLogger();

                // 配置依赖注入
                var services = new ServiceCollection();
                ConfigureServices(services, serilogLogger);
                ServiceProvider = services.BuildServiceProvider();

                // 初始化服务
                var aiService = ServiceProvider.GetRequiredService<IAIService>();
                Task.Run(async () => await aiService.InitializeAsync()).Wait();

                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                TaskDialog.Show("Error", $"Failed to initialize plugin: {ex.Message}");
                return Result.Failed;
            }
        }

        public Result OnShutdown(UIControlledApplication application)
        {
            if (ServiceProvider != null)
            {
                try
                {
                    var aiService = ServiceProvider.GetRequiredService<IAIService>();
                    Task.Run(async () => await aiService.DisposeAsync()).Wait();
                }
                catch (Exception ex)
                {
                    TaskDialog.Show("Error", $"Error during shutdown: {ex.Message}");
                }
            }
            if (ServiceProvider is IDisposable disposable)
            {
                disposable.Dispose();
            }
            return Result.Succeeded;
        }

        private void ConfigureServices(IServiceCollection services, Serilog.ILogger serilogLogger)
        {
            // 添加日志服务
            services.AddLogging(builder =>
            {
                builder.AddSerilog(serilogLogger, dispose: true);
            });

            // 添加 Revit 服务
            services.AddSingleton(_uiControlledApplication);
            
            // 添加错误处理服务
            services.AddSingleton<IErrorHandler, ErrorHandler>();
            services.AddSingleton<IProgressNotifier, ProgressNotifier>();

            // 添加业务服务
            services.AddScoped<IAIService>(sp =>
            {
                var errorHandler = sp.GetRequiredService<IErrorHandler>();
                var progressNotifier = sp.GetRequiredService<IProgressNotifier>();
                var comfyUIUrl = "http://127.0.0.1:8188";  // 从配置文件读取
                var workflowPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                    "Autodesk", "Revit", "Addins", "2025", "RevitAIMaterial", "Config", "WorkFlowAPI.json"
                );
                return new AIService(errorHandler, progressNotifier, comfyUIUrl, workflowPath);
            });
            services.AddScoped<IMaterialService, MaterialService>();

            // 添加 ViewModels
            services.AddTransient<MainViewModel>();
        }
    }
}
