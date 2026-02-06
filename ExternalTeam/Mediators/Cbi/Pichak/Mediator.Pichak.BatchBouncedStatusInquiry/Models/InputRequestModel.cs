using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace Mediator.Pichak.BatchBouncedStatusInquiry.Models
{
    public class InputRequest
    {
        [Description("لیستی از اطلاعات هویتی مشتری")]
        [JsonProperty(Required = Required.Always)]
        public List<InputRequestCustomer> Customers { get; set; }

        internal void Validate(int maxCount)
        {
            var errorList = new List<ErrorItem>();

            if (!Customers.Any())
                errorList.Add(new ErrorItemWithValue() { Code = 1313, ParamName = "Customers", ParamPath = "Customers", Values = null });

            if (Customers.Count > maxCount)
                errorList.Add(new ErrorItemWithValue() { Code = 3556, ParamName = "Customers", ParamPath = "Customers", Values = new List<object> { Customers } });
                 
            if (errorList.Any())
                throw new MediatorException("InvalidRequest", 1038, errorList);
        }
    }

    public class InputRequestCustomer
    {
        [Description("کد شناسایی مشتری")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string IdCode { get; set; }

        [Description("نوع کد شناسایی")]
        [JsonProperty(Required = Required.Always)]
        public int IdType { get; set; }
    }
}
