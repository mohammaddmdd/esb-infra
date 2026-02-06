using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class SubscriptionApiModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Path { get; set; }
        public string OperationId { get; set; }
        public bool IsEnabled { get; set; }
        public HttpMethodType MethodType { get; set; }
        public int CurrentPrice { get; set; }
    }
}