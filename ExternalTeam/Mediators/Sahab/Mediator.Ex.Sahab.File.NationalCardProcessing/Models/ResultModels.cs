using Mediator.Ex.Sahab.File.NationalCardProcessing.Shared;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using ResultData = Mediator.Ex.Sahab.File.NationalCardProcessing.Models.SubModels.ResultData;

namespace Mediator.Ex.Sahab.File.NationalCardProcessing.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result Create(Message message, Response response, List<ErrorItem> errorList=null)
        {
            if (message == null || response == null) return null;

            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultData.Set(response),
                ErrorList= errorList
            };
        }
    }
}
