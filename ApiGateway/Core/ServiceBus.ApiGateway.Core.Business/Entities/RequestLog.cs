using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class RequestLog
    {
        public RequestLog()
        {
            if (Id == Guid.Empty)
                Id = Guid.NewGuid();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }
        public Nullable<int> SubscriptionApiId { get; set; }
        [ForeignKey("SubscriptionApiId")]
        public SubscriptionApi SubscriptionApi { get; set; }
        public Nullable<int> ClientId { get; set; }
        public DateTime ResponseDateTime { get; set; }
        public string RequestUrl { get; set; }
        public Nullable<DateTime> RequestDateTime { get; set; }
        public string RequestBody { get; set; }
        public string ResponseBody { get; set; }
        public Nullable<int> ModuleId { get; set; }
        public Nullable<int> ModuleApiId { get; set; }
        public string EsbRequestZone { get; set; }
        public string RequestIp { get; set; }
        public Nullable<double> TotalResponseTime { get; set; }
        public string EsbResponseTimes { get; set; }
        public string ProxyResponseTimes { get; set; }
        public string RequestId { get; set; }
        public Nullable<bool> IsSuccessStatusCode { get; set; }
        public Nullable<int> HttpStatusCode { get; set; }
        public bool FromCache { get; set; }
        public string HttpRequestCallType { get; set; }
        public string ResponseRsCode { get; set; }
        public string ProxyIp { get; set; }
        public string ProxyEndPointUrl { get; set; }
    }
}
