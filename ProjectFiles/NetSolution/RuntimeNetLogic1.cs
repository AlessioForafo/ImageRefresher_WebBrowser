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
using System.IO;
using System.Xml.Linq;
#endregion

public class RuntimeNetLogic1 : BaseNetLogic
{
    private PeriodicTask myPeriodicTask;
    bool switchImage = false;

    public override void Start()
    {
        // Insert code to be executed when the user-defined logic is started
        myPeriodicTask = new PeriodicTask(FileCopy_1, 5000, LogicObject);
        myPeriodicTask.Start();
    }

    public override void Stop()
    {
        // Insert code to be executed when the user-defined logic is stopped
        myPeriodicTask.Dispose();
    }

    [ExportMethod]
    public void FileCopy_1()
    {
        if (switchImage)
        {
            File.Copy(ResourceUri.FromProjectRelativePath("").Uri + @"\_MG_001.jpg", ResourceUri.FromProjectRelativePath("").Uri + @"\Image\_MG_001.jpg", true);            
        }
        else
        {
            File.Copy(ResourceUri.FromProjectRelativePath("").Uri + @"\_MG_002.jpg", ResourceUri.FromProjectRelativePath("").Uri + @"\Image\_MG_001.jpg", true);
        }
        switchImage = !switchImage;
    }
 
}
