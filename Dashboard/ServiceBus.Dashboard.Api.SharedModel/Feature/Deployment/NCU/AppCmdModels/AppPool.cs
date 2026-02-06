using System.Text.RegularExpressions;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Deployment.NCU.AppCmdModels;

public class AppPool
{
    public string Name { get; set; }
    public string MgdVersion { get; set; }
    public string MgdMode { get; set; }
    public string State { get; set; }

    public AppPool Convert(string text)
    {
        //APPPOOL "Ashkan.DashboardApi" (MgdVersion:v4.0,MgdMode:Integrated,state:Started)
        Name = Regex.Match(text, "\"(.*?)\"").Value.Replace("\"", "");
        MgdVersion = Regex.Match(text, "MgdVersion:(.*?),").Value.Replace("MgdVersion:", "").Replace(",", "");
        MgdMode = Regex.Match(text, "MgdMode:(.*?),").Value.Replace("MgdMode:", "").Replace(",", "");
        State = Regex.Match(text, "state:(.*?)\\)").Value.Replace("state:", "").Replace(")", "");

        return this;
    }
}
