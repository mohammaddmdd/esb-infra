using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Deployment.NCU.AppCmdModels;

public class Site
{
    public string Name { get; set; }
    public int Id { get; set; }
    public List<string> Bindings { get; set; } = new List<string>();
    public string State { get; set; }

    public Site Convert(string text)
    {
        //SITE "UAT.ArchBranchUser" (id:24,bindings:http/10.100.8.18:12027:,http/10.100.8.22:12027:,state:Stopped)
        Name = Regex.Match(text, "\"(.*?)\"").Value.Replace("\"", "");
        Id = int.Parse(Regex.Match(text, "id:(.*?),").Value.Replace("id:", "").Replace(",", ""));
        Bindings = Regex.Matches(text, "http(.*?),").Select(m => m.Value.Replace(":,", "")).ToList();
        State = Regex.Match(text, "state:(.*?)\\)").Value.Replace("state:", "").Replace(")", "");

        return this;
    }
}
