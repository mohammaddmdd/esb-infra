using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.Core.LoadCategoryTypes.Models
{
    public interface IResponseBody { }
    public class ResultModel<T>: IResponseBody
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<T> ResultData { get; set; }

        public static string Set(Message message, List<CustomerBasicInfoVO> responseModel = null)
        {
            return new ResultModel<ResultDataModel>
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultDataModel.Create(responseModel)
                            
            }.ToJson();
        }
        public static string SetJobResult(Message message, List<JobTypeVO> responseModel = null)
        {
            return new ResultModel<ResultDataModelJob>
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultDataModelJob.Create(responseModel)

            }.ToJson();
        }
    }

    
}
