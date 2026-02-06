using System.Linq;
using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.Ex.Samat.GetEstelamRqNo.Shared;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Samat.GetEstelamRqNo.Models.SubModels;

namespace Mediator.Ex.Samat.GetEstelamRqNo.Models
{
    public interface IResult { }
    public class MainResult
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }
    }

    public class NewResult : MainResult, IResult
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public NewResultData ResultData { get; set; }

        public static NewResult Create(Message message, ReturnValueNewResponse returnValueResponse, List<ErrorItem> errors = null)
        {
            if (message is null || returnValueResponse is null)
                return null;

            return new NewResult()
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ErrorList = errors,
                ResultData = NewResultData.Create(returnValueResponse)
            };
        }
    }

    public class OldResult : MainResult, IResult
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public OldResultData ResultData { get; set; }

        public static OldResult Create(Message message, ReturnValueOldResponse returnValueResponse, List<ErrorItem> errors = null)
        {
            if (message is null || returnValueResponse is null)
                return null;

            return new OldResult()
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ErrorList = errors,
                ResultData = OldResultData.Create(returnValueResponse)
            };
        }

    }
    public class NewPureArrayResult : IResult
    {
        public List<PureErrorResult> Errors { get; set; }

        public string HasError { get; set; }

        public NewPureResultReturnValue ReturnValue { get; set; }

        public static NewPureArrayResult Create(GetEstelamRqNoResultNewResponse response)
        {
            if (response is null)
                return null;

            return new NewPureArrayResult()
            {
                Errors = response.Errors?.Error != null && response.Errors.Error.Any() ? response.Errors.Error.Select(PureErrorResult.Set).ToList() : null,
                HasError = response.HasError != null ? response.HasError.ToString() : "false",
                ReturnValue = NewPureResultReturnValue.CreatePure(response.ReturnValue)
            };
        }
    }

    public class NewPureObjectResult : IResult
    {
        public ErrorResult Errors { get; set; }

        public string HasError { get; set; }

        public NewPureResultReturnValue ReturnValue { get; set; }

        public static NewPureObjectResult Create(GetEstelamRqNoResultNewResponse response)
        {
            if (response is null) return null;

            return new NewPureObjectResult
            {
                Errors = response.Errors?.Error != null && response.Errors.Error.Any() ? ErrorResult.Create(response.Errors.Error.FirstOrDefault()) : null,
                HasError = response.HasError != null ? response.HasError.ToString() : "false",
                ReturnValue = NewPureResultReturnValue.CreatePure(response.ReturnValue)
            };
        }
    }

    public class OldPureArrayResult : IResult
    {
        public List<PureErrorResult> Errors { get; set; }

        public string HasError { get; set; }

        public OldPureResultReturnValue ReturnValue { get; set; }

        public static OldPureArrayResult Create(GetEstelamRqNoResultOldResponse response)
        {
            if (response is null)
                return null;

            return new OldPureArrayResult()
            {
                Errors = response.Errors?.Error != null && response.Errors.Error.Any() ? response.Errors.Error.Select(PureErrorResult.Set).ToList() : null,
                HasError = response.HasError != null ? response.HasError.ToString() : "false",
                ReturnValue = OldPureResultReturnValue.CreatePure(response.ReturnValue)
            };
        }
    }

    public class OldPureObjectResult : IResult
    {
        public ErrorResult Errors { get; set; }

        public string HasError { get; set; }

        public OldPureResultReturnValue ReturnValue { get; set; }

        public static OldPureObjectResult Create(GetEstelamRqNoResultOldResponse response)
        {
            if (response is null) return null;

            return new OldPureObjectResult
            {
                Errors = response.Errors?.Error != null && response.Errors.Error.Any() ? ErrorResult.Create(response.Errors.Error.FirstOrDefault()) : null,
                HasError = response.HasError != null ? response.HasError.ToString() : "false",
                ReturnValue = OldPureResultReturnValue.CreatePure(response.ReturnValue)
            };
        }
    }
}
