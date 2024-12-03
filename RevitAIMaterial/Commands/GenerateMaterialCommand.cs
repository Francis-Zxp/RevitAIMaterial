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
                var window = new MaterialGeneratorWindow();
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
