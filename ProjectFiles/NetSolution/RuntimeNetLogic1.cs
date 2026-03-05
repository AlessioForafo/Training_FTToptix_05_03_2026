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

public class RuntimeNetLogic1 : BaseNetLogic
{
    private PeriodicTask myPeriodicTask;
    private IUAVariable variable1;

    public override void Start()
    {
        // Insert code to be executed when the user-defined logic is started
        variable1 = Project.Current.GetVariable("Model/DataLoggerVariables/Variable1");
        Log.Info("Start project!");
        myPeriodicTask = new PeriodicTask(IncrementVariable, 1000, LogicObject);
        myPeriodicTask.Start();

        variable1.VariableChange += Variable1_VariableChange;
    }

    private void Variable1_VariableChange(object sender, VariableChangeEventArgs e)
    {
        if (e.NewValue == 20)
            variable1.Value = 0;
    }

    public override void Stop()
    {
        // Insert code to be executed when the user-defined logic is stopped
        Log.Info("Stop project!");
        myPeriodicTask.Dispose();
        variable1.VariableChange -= Variable1_VariableChange;
    }

    [ExportMethod]
    public void scriviLog()
    {
        Log.Info("Metodo richiamato da un pulsante!");
    }

    [ExportMethod]
    public void scriviLogDinamico(string testo)
    {
        Log.Info(testo);
    }

    private void IncrementVariable()
    {        
        variable1.Value = variable1.Value + 1;
    }

    [ExportMethod]
    public void ChangeColorRectangle()
    {
        var mioRettangolo = Project.Current.Get<Label>("UI/Screens/Screen8/Rectangle1/Label1");
        //mioRettangolo.FillColor = Colors.Red;
        mioRettangolo.Text = "ciao ciao";
       
    }
}
