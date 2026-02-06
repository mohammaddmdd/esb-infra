using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Deployment.NCU.Version;

public class CompareFileAndCurrent
{
    public class Request
    {
        public string AppName { get; set; }
        public string NodeKey { get; set; }
        public int AppSettingFileId{ get; set; }
    }

    public class Result
    {
        public Dictionary<string, object> Addeds { get; set; }
        public Dictionary<string, object> Exists { get; set; }
        public Dictionary<string, object> Deleteds { get; set; }
    }
}
