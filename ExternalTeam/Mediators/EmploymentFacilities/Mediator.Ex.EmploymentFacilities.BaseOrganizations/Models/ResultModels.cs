using ResultData = Mediator.Ex.EmploymentFacilities.BaseOrganizations.Models.SubModels.ResultData;
using Mediator.Ex.EmploymentFacilities.BaseOrganizations.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Mediator.Ex.EmploymentFacilities.BaseOrganizations.Models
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
            if (message is null) 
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
