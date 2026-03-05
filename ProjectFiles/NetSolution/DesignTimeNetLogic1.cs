#region Using directives
using System;
using UAManagedCore;
using OpcUa = UAManagedCore.OpcUa;
using FTOptix.UI;
using FTOptix.HMIProject;
using FTOptix.NativeUI;
using FTOptix.Retentivity;
using FTOptix.CoreBase;
using FTOptix.Core;
using FTOptix.NetLogic;
using FTOptix.WebUI;
using FTOptix.DataLogger;
using FTOptix.Store;
using FTOptix.SQLiteStore;
using FTOptix.ODBCStore;
using FTOptix.Recipe;
using FTOptix.OPCUAServer;
using FTOptix.Alarm;
#endregion

public class DesignTimeNetLogic1 : BaseNetLogic
{
    [ExportMethod]
    public void Test()
    {
        // Insert code to be executed by the method
        Log.Info("This is an info message");
        Log.Info(LogicObject.GetVariable("Testo").Value);
        LogicObject.GetVariable("Orologio").Value = DateTime.Now;
    }

    [ExportMethod]
    public void Test2()
    {
        // Insert code to be executed by the method
        if (Project.Current.Get("Alarms/Allarme1") == null)
        {
            var mioAllarme = InformationModel.Make<DigitalAlarm>("Allarme1");
            mioAllarme.AutoAcknowledge = true;
            mioAllarme.AutoConfirm = true;
            mioAllarme.Message = "Testo allarme 1";
            mioAllarme.InputValueVariable.SetDynamicLink(Project.Current.GetVariable("Model/AllarmeVariable"), DynamicLinkMode.Read);

            Project.Current.Get("Alarms").Add(mioAllarme);
        }
           
        else
            Log.Error("Allarme già presente!");
    }

    [ExportMethod]
    public void CancellaAllarmi()
    {
        foreach (var item in Project.Current.Get("Alarms").Children)
        {
            item.Delete();
        }
    }
}
