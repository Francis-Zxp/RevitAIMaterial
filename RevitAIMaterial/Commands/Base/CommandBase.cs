using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace RevitAIMaterial.Commands.Base;

public abstract class CommandBase : IExternalCommand
{
    protected UIApplication UiApp { get; private set; }
    protected UIDocument UiDoc { get; private set; }
    protected Document Doc { get; private set; }

    public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
    {
        UiApp = commandData.Application;
        UiDoc = UiApp.ActiveUIDocument;
        Doc = UiDoc.Document;

        try
        {
            return ExecuteCommand();
        }
        catch (Exception ex)
        {
            message = ex.Message;
            return Result.Failed;
        }
    }

    protected abstract Result ExecuteCommand();
}
