
using ServiceBus.ApiGateway.Core.Business.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class ClientInfoServiceMappingApis
    {
        public int Id { get; set; }
        public string EsbApiId { get; set; }
        public string ClientInfoServiceId { get; set; }
        public string ModuleName { get; set; }
        public string ApiName { get; set; }
        public string OperationId { get; set; }


    }
}