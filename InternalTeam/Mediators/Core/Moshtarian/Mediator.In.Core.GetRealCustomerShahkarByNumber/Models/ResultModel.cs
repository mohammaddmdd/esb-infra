using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.GetRealCustomerShahkarByNumber.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static string Set(bool isSuccess, string message, int rsCode, RealCustomerShahkarInquiryVO responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = ResultData.Set(responseModel)
            }.ToJson();
        }
    }

    public class ResultData
    {
        public string ShahkarInquiryId { get; set; }
        public string CellPhoneNumber { get; set; }
        public string CustomerNumber { get; set; }
        public string ShahkarMessage { get; set; }
        public bool? IsSuccessMatching { get; set; }

        public static ResultData Set(RealCustomerShahkarInquiryVO responseModel)
        {
            return responseModel == null ? null : new ResultData { 
                ShahkarInquiryId = responseModel.ShahkarInquiryId ,
                CellPhoneNumber= responseModel.CellPhoneNumber,
                CustomerNumber= responseModel.CustomerNumber,
                ShahkarMessage= responseModel.Message,
                IsSuccessMatching = responseModel.IsSuccessMatching
            };
        }
    }
}
