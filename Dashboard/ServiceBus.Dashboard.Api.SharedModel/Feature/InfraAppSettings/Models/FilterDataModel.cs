using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.InfraAppSettings.Models
{
    public class FilterDataModel
    {
        public string AppName { get; set; }
        public string FromVersion { get; set; }
        public string ToVersion { get; set; }
        public string Search { get; set; }

    }
}
