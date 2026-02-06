using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class GetCertificateModel
    {
        public byte[] Certificate { get; set; }
        public string ContentType { get; set; }
    }
}
