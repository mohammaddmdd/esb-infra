using System.Text.RegularExpressions;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Deployment.NCU.AppCmdModels;

public class App
{
    public string Name { get; set; }
    public string AppPool { get; set; }

    public App Convert(string text)
    {
        //APP "Ashkan.DashboardV2/" (applicationPool:Ashkan.DashboardV2)
        Name = Regex.Match(text, "\"(.*?)\"").Value.Replace("\"", "");
        AppPool = Regex.Match(text, "applicationPool:(.*?)\\)").Value.Replace("applicationPool:", "").Replace(")", "");

        return this;
    }
}
