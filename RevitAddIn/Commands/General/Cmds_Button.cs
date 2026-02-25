using Autodesk.Revit.Attributes;
using Autodesk.Revit.UI;
using RevitAddIn.Extensions;
using forms = RevitAddIn.Forms;

// Associate with general commands
namespace RevitAddIn.Cmds_Button
{
    // Example command
    [Transaction(TransactionMode.Manual)]
    public class Cmd_Button : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            // Collect the document
            UIApplication uiApp = commandData.Application;
            UIDocument uiDoc = uiApp.ActiveUIDocument;
            Document doc = uiDoc.Document;

            #region Collectors
            //// Collect all walls
            //var walls = new FilteredElementCollector(doc)
            //    .OfClass(typeof(Wall))
            //    .WhereElementIsNotElementType()
            //    .ToElements();

            //// Show the message
            //TaskDialog.Show(doc.Title, $"We have {walls.Count} walls in the model.");

            //// Construct a filter
            //var parameterId = new ElementId(BuiltInParameter.WALL_USER_HEIGHT_PARAM);
            //var provider = new ParameterValueProvider(parameterId);
            //var rule = new FilterNumericLess();
            //var passesRule = new FilterDoubleRule(provider, rule, 12, 0.1);
            //var paramFilter = new ElementParameterFilter(passesRule);

            //// Collect all walls lower than 12 feet
            //var wallsFiltered = new FilteredElementCollector(doc)
            //    .OfCategory(BuiltInCategory.OST_Walls)
            //    .WhereElementIsNotElementType()
            //    .WherePasses(paramFilter)
            //    .ToElements();

            //// Show the message
            //TaskDialog.Show(doc.Title, $"We have {wallsFiltered.Count} walls less than 12 ft in the model.");

            //// Collect all sheets
            //var sheets = doc.Ext_GetSheets(sorted: true, includePlaceholders: false);
            //var revisions = doc.Ext_GetRevisions();

            //// Show the message
            //TaskDialog.Show(doc.Title, $"We have {sheets.Count} sheets in the model.");

            //// Show the message
            //TaskDialog.Show(doc.Title, $"We have {revisions.Count} revisions in the model.");
            #endregion

            // Show some forms
            forms.Custom.Message(message: "This is a message form.");
            var yesNoResult = forms.Custom.Message(message: "This is a YesNo form.", yesNo: true);
            if (yesNoResult.Cancelled)
            {
                return forms.Custom.Cancelled("No was chosen.");
            }

            forms.Custom.Error("An error occured.");

            // Final return
            return forms.Custom.Completed("Script completed.");
        }
    }
}