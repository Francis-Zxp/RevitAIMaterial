using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using RevitAIMaterial.UI.Views.Windows;
using RevitAIMaterial.UI.ViewModels;
using System;
using Microsoft.Extensions.DependencyInjection;

namespace RevitAIMaterial.Commands
{
    [Transaction(TransactionMode.Manual)]
    public class GenerateMaterialCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            try
            {
                // 获取服务提供者
                var serviceProvider = App.ServiceProvider;
                
                // 创建并显示窗口
                var window = new MaterialGeneratorWindow(serviceProvider);
                window.ShowDialog();
                
                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return Result.Failed;
            }
        }
    }
}
