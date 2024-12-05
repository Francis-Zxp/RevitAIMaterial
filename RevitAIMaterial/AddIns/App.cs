using Autodesk.Revit.UI;
using Autodesk.Revit.ApplicationServices;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using RevitAIMaterial.Services.Implementations;
using RevitAIMaterial.Services.Interfaces;
using System;
using System.IO;
using System.Threading.Tasks;
using RevitAIMaterial.UI.ViewModels;
using RevitTaskDialog = Autodesk.Revit.UI.TaskDialog;
using System.Reflection;
using System.Windows.Media.Imaging;
using RevitAIMaterial.Commands;  // 添加命令命名空间
using RevitAIMaterial.UI.Views.Windows;
using Serilog;

namespace RevitAIMaterial
{
    public class App : IExternalApplication
    {
        private static IServiceProvider _serviceProvider;
        public static IServiceProvider ServiceProvider => 
            _serviceProvider ?? throw new InvalidOperationException("ServiceProvider not initialized");
        
        private static UIControlledApplication _uiControlledApplication;

        public Result OnStartup(UIControlledApplication application)
        {
            try
            {
                _uiControlledApplication = application;

                // 创建顶部标签页
                application.CreateRibbonTab("AIMX");  // 创建新的标签页

                // 在标签页下创建面板
                RibbonPanel panel = application.CreateRibbonPanel("AIMX", "Material");
                
                // 创建按钮
                PushButtonData buttonData = new PushButtonData(
                    "GenerateMaterial",          // 内部名称
                    "AIMX",                      // 使用 AIMX 作为按钮文本
                    Assembly.GetExecutingAssembly().Location,
                    "RevitAIMaterial.Commands.ShowMaterialGeneratorCommand"
                );

                // 设置图标 - 使用 128x128 图标但缩放到 100x100
                var image = new BitmapImage();
                image.BeginInit();
                image.UriSource = new Uri("pack://application:,,,/RevitAIMaterial;component/Resources/Images/Icons/logo_128.png", UriKind.Absolute);
                image.DecodePixelHeight = 100;  // 缩放到 100x100
                image.DecodePixelWidth = 100;
                image.EndInit();

                buttonData.LargeImage = image;

                // 设置按钮样式和提示
                buttonData.ToolTip = "AI Material Generator";
                buttonData.LongDescription = "Generate materials using AI";

                // 加按钮到面板
                panel.AddItem(buttonData);

                // 配置依赖注入
                var services = new ServiceCollection();
                
                // 使用基本的 Microsoft.Extensions.Logging
                Log.Logger = new LoggerConfiguration()
                    .MinimumLevel.Debug()
                    .WriteTo.Debug()
                    .WriteTo.File("Logs/RevitAIMaterial-.log", 
                        rollingInterval: RollingInterval.Day,
                        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
                    .CreateLogger();

                services.AddLogging(builder =>
                {
                    builder.AddSerilog(dispose: true);
                });

                // 其他服务配置
                ConfigureServices(services);
                _serviceProvider = services.BuildServiceProvider();

                // 初始化服务
                var aiService = ServiceProvider.GetRequiredService<IAIService>();
                Task.Run(async () => await aiService.InitializeAsync()).Wait();

                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                RevitTaskDialog.Show("Error", $"Failed to initialize plugin: {ex.Message}");
                return Result.Failed;
            }
        }

        public Result OnShutdown(UIControlledApplication application)
        {
            try
            {
                if (ServiceProvider != null)
                {
                    // 处理异步释放
                    if (ServiceProvider is IAsyncDisposable asyncDisposable)
                    {
                        Task.Run(async () => await asyncDisposable.DisposeAsync()).Wait();
                    }
                    // 处理同步释放
                    else if (ServiceProvider is IDisposable disposable)
                    {
                        disposable.Dispose();
                    }
                    
                    // 清理服务提供者
                    _serviceProvider = null;
                }
                
                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                RevitTaskDialog.Show("Error", $"Error during shutdown: {ex.Message}");
                return Result.Failed;
            }
        }

        private void ConfigureServices(IServiceCollection services)
        {
            // 添加 Revit 服务
            services.AddSingleton(
                _uiControlledApplication ?? throw new InvalidOperationException("UIControlledApplication is null")
            );
            
            // 添加错误处理服务
            services.AddSingleton<IErrorHandler, ErrorHandler>();
            services.AddSingleton<IProgressNotifier, ProgressNotifier>();

            // 添加业务服务
            services.AddScoped<IAIService>(sp =>
            {
                var errorHandler = sp.GetRequiredService<IErrorHandler>();
                var progressNotifier = sp.GetRequiredService<IProgressNotifier>();
                var comfyUIUrl = "http://127.0.0.1:8188";
                var workflowPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                    "Autodesk", "Revit", "Addins", "2025", "RevitAIMaterial", "Config", "WorkFlowAPI.json"
                );
                return new AIService(errorHandler, progressNotifier, comfyUIUrl, workflowPath);
            });
            services.AddScoped<IMaterialService, MaterialService>();

            // 添加 ViewModels
            services.AddTransient<MaterialGeneratorViewModel>();
            services.AddTransient<MaterialEditorViewModel>();
            services.AddTransient<MainViewModel>();

            // 添加材料预设服务
            services.AddSingleton<IMaterialPresetService, MaterialPresetService>();
        }
    }
}
