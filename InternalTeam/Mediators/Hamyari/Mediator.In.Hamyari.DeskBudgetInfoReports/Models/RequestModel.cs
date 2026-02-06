using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Hamyari.DeskBudgetInfoReports.Models
{
   public class RequestModel
    {
        public int? DeskBudgetId { get; set; }
        public string LoanTypeCode { get; set; }
           
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string ExpireDateFrom  { get; set; }
       
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string ExpireDateTo { get; set; }
        
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string CreationDateFrom { get; set; }
        
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string CreationDateTo { get; set; }
      
        public string DeskCode { get; set; }
        
        [JsonProperty(Required = Required.Always)]
        public int PageNumber { get; set; }
      
        [JsonProperty(Required = Required.Always)]
        public int PageSize { get; set; }
      
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string BankerCode { get; set; }
    }

    public class HamyaryRequestModel
    {
        [JsonProperty("deskBudgetId", NullValueHandling = NullValueHandling.Ignore)]
        public int? DeskBudgetId { get; set; }

        private string loanTypeCode;
        [JsonProperty("loanTypeCode", NullValueHandling = NullValueHandling.Ignore)]
        public string LoanTypeCode
        {
            get => loanTypeCode;
            set => loanTypeCode = !string.IsNullOrEmpty(value) ? value : null;
        }
        private string expireDateFrom;
        [JsonProperty("expireDateFrom", NullValueHandling = NullValueHandling.Ignore)]
        [JsonConverter(typeof(ESBJsonConverter))]
        public string ExpireDateFrom
        {
            get => expireDateFrom;
            set => expireDateFrom = !string.IsNullOrEmpty(value) ? value : null;
        }
        private string expireDateTo;
        [JsonProperty("expireDateTo", NullValueHandling = NullValueHandling.Ignore)]
        [JsonConverter(typeof(ESBJsonConverter))]
        public string ExpireDateTo
        {
            get => expireDateTo;
            set => expireDateTo = !string.IsNullOrEmpty(value) ? value : null;
        }
        private string creationDateFrom;
        [JsonProperty("creationDateFrom", NullValueHandling = NullValueHandling.Ignore)]
        [JsonConverter(typeof(ESBJsonConverter))]
        public string CreationDateFrom
        {
            get => creationDateFrom;
            set => creationDateFrom = !string.IsNullOrEmpty(value) ? value : null;
        }
        private string creationDateTo;
        [JsonProperty("creationDateTo",NullValueHandling = NullValueHandling.Ignore)]
        [JsonConverter(typeof(ESBJsonConverter))]
        public string CreationDateTo
        {
            get => creationDateTo;
            set => creationDateTo = !string.IsNullOrEmpty(value) ? value : null;
        }
        private string deskCode;
        [JsonProperty("deskCode",NullValueHandling = NullValueHandling.Ignore)]
        public string DeskCode
        {
            get => deskCode;
            set => deskCode = !string.IsNullOrEmpty(value) ? value : null;
        }
        [JsonProperty("pageNumber", Required = Required.Always)]
        public int PageNumber { get; set; }
        [JsonProperty("pageSize", Required = Required.Always)]
        public int PageSize { get; set; }

    }
}
