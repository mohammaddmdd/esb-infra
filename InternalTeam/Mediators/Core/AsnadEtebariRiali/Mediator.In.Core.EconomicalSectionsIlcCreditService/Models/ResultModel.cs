using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Linq;

namespace Mediator.In.Core.EconomicalSectionsIlcCreditService.Models
{
    public class ResultModel
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModel ResultData { get; set; }

        public static string Create(Message message, List responseModel)
        {
            if (responseModel?.IlcCreditEconomicalSectionsVO == null || !responseModel.IlcCreditEconomicalSectionsVO.Any())
            {
                return new ResultModel()
                {
                    IsSuccess = message.RsCode == 1,
                    RsCode = message.RsCode,
                    Message = message.FaMessage,
                }.ToJson();

            }
            else
            {
                return new ResultModel()
                {
                    IsSuccess = message.RsCode == 1,
                    RsCode = message.RsCode,
                    Message = message.FaMessage,
                    ResultData = ResultDataModel.Create(responseModel)
                }.ToJson(); 
            }
        }
    }
}
