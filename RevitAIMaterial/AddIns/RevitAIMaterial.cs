using Autodesk.Revit.UI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using RevitAIMaterial.UI.Views.Windows;
using RevitAIMaterial.UI.ViewModels;
using System.IO;
using RevitAIMaterial.Commands;
using System.Globalization;
using System.Threading;

namespace RevitAIMaterial.AddIns;

public class RevitAIMaterial : IExternalApplication
{
    private static ILogger<RevitAIMaterial> _logger = null!;
    private readonly ILoggerFactory _loggerFactory;

    public RevitAIMaterial()
    {
        _loggerFactory = LoggerFactory.Create(builder =>
        {
            builder.AddDebug();
            builder.AddConsole();
            builder.SetMinimumLevel(LogLevel.Debug);
        });
        _logger = _loggerFactory.CreateLogger<RevitAIMaterial>();
    }
    
    public Result OnStartup(UIControlledApplication application)
    {
        try
        {
            Thread.CurrentThread.CurrentUICulture = new CultureInfo("en-US");
            Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
            
            _logger.LogInformation("RevitAIMaterial plugin starting up...");
            
            CreateRibbonButtons(application);
            
            return Result.Succeeded;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during plugin startup");
            return Result.Failed;
        }
    }

    public Result OnShutdown(UIControlledApplication application)
    {
        try
        {
            _logger.LogInformation("RevitAIMaterial plugin shutting down...");
            return Result.Succeeded;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during plugin shutdown");
            return Result.Failed;
        }
    }

    private void CreateRibbonButtons(UIControlledApplication application)
    {
        try
        {
            string tabName = "AI Material";
            try { application.CreateRibbonTab(tabName); } catch { /* Tab might already exist */ }
            
            RibbonPanel panel = application.CreateRibbonPanel(tabName, "Material Generator");
            
            string assemblyLocation = typeof(RevitAIMaterial).Assembly.Location;
            _logger.LogDebug("Assembly Location: {Location}", assemblyLocation);
            
            PushButtonData buttonData = new PushButtonData(
                "MaterialGenerator",
                "Generate\nMaterial",
                assemblyLocation,
                typeof(ShowMaterialGeneratorCommand).FullName);
            
            PushButton button = panel.AddItem(buttonData) as PushButton;
            _logger.LogInformation("Ribbon buttons created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create ribbon buttons");
            throw;
        }
    }
}