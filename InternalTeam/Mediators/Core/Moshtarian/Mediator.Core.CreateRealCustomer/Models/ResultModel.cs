using Mediator.Core.CreateRealCustomer.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Core.CreateRealCustomer
{
    public interface IResponseBody { }
    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CustomerNumber { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<CustomerIdentificationDoc> CustomerIdentificationDocs { get; set; }

        public static string Set(string message, int rsCode, string customerNumber = null, List<ErrorItem> errorItems = null)
        {

            return new ResultModel
            {
                IsSuccess = rsCode == 1,
                Message = message,
                RsCode = rsCode,
                CustomerNumber = customerNumber,
                ErrorList = errorItems
            }.ToJson();
        }

        public static string Set(Message message, KarafarinResponseModel karafarinResponseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                CustomerNumber = karafarinResponseModel?.CustomerNumber,
                CustomerIdentificationDocs = karafarinResponseModel?.CustomerIdentificationDocs?.CustomerIdentificationDocsVO?.Select(item => new CustomerIdentificationDoc
                {
                    IdentificationDocsTypeId = item.IdentificationDocsTypeId,
                    IdentificationId = item.IdentificationId,
                    IdentificationDocsCode = item.IdentificationDocsCode
                }).ToList()
            }.ToJson();
        }
    }

    public class CustomerIdentificationDoc
    {
        public string IdentificationDocsTypeId { get; set; }
        public string IdentificationId { get; set; }
        public string IdentificationDocsCode { get; set; }
    }
}