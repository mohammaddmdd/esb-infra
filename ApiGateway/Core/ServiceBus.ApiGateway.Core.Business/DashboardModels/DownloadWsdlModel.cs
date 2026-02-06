using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class DownloadWsdlModel
    {
        public MemoryStream MemoryStream { get; set; }
        public string FileName { get; set; }

    }
}
