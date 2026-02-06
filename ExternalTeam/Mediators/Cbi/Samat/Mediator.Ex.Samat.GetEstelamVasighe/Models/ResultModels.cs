using System.Linq;
using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Samat.GetEstelamVasighe.Models.SubModels;

namespace Mediator.Ex.Samat.GetEstelamVasighe.Models
{
    public interface IResult { }

    public class PureObjectResult : IResult
    {
        public ErrorResult Errors { get; set; }

        public string HasError { get; set; }

        public ReturnValueResult ReturnValue { get; set; }

        public static PureObjectResult Set(GetEstelamVasigheResult response)
        {
            if (response is null) return null;

            return new PureObjectResult
            {
                Errors = response.Errors?.Error != null && response.Errors.Error.Any() ? ErrorResult.Set(response.Errors.Error.FirstOrDefault()) : null,
                HasError = response.HasError,
                ReturnValue = ReturnValueResult.Set(response.ReturnValue)
            };
        }
    }

    public class PureArrayResult : IResult
    {
        public List<Error> Errors { get; set; }

        public string HasError { get; set; }

        public ReturnValueResult ReturnValue { get; set; }

        public static PureArrayResult Set(GetEstelamVasigheResult response)
        {
            if (response is null) return null;

            return new PureArrayResult
            {
                Errors = response.Errors?.Error != null && response.Errors.Error.Any() ? response.Errors.Error.Select(Error.Set).ToList() : null,
                HasError = response.HasError,
                ReturnValue = ReturnValueResult.Set(response.ReturnValue)
            };
        }
    }

    public class Result : IResult
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public SubModels.ResultData ResultData { get; set; }

        public static Result Set(Message message, GetEstelamVasigheResult response, List<ErrorItem> errors = null)
        {
            if (message == null || response is null)
                return null;

            return new Result()
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ErrorList = errors,
                ResultData = SubModels.ResultData.Set(response.ReturnValue)
            };
        }
    }

}
