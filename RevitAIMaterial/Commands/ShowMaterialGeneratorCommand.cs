using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using RevitAIMaterial.UI.Views.Windows;
using System;

namespace RevitAIMaterial.Commands
{
    [Transaction(TransactionMode.Manual)]
    public class ShowMaterialGeneratorCommand : IExternalCommand
    {
        private static MaterialGeneratorWindow? _window;

        public Result Execute(ExternalCommandData? commandData, ref string? message, ElementSet elements)
        {
            try
            {
                if (_window != null)
                {
                    _window.Activate();
                    return Result.Succeeded;
                }

                _window = new MaterialGeneratorWindow();
                _window.Closed += (s, e) => _window = null;
                _window.Show();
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
