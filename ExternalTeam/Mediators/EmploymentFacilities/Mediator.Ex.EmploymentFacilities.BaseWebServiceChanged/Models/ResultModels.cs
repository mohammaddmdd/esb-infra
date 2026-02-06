using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.EmploymentFacilities.BaseWebServiceChanged.Shared;
using ResultData = Mediator.Ex.EmploymentFacilities.BaseWebServiceChanged.Models.SubModels.ResultData;

namespace Mediator.Ex.EmploymentFacilities.BaseWebServiceChanged.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result Create(Message message, Response response = null)
        {
            if (message == null) 
                return null;

            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult || message.RsCode == (int)RsCodeType.RecordNotFoundGeneral,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultData.Create(response?.Result)
            };
        }
    }
}
