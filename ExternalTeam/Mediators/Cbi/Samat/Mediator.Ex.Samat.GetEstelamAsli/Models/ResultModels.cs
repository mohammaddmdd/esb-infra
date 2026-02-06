using System.Linq;
using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Samat.GetEstelamAsli.Models.SubModels;
using ResultDataModel = Mediator.Ex.Samat.GetEstelamAsli.Models.SubModels.ResultData;
using Mediator.Ex.Samat.GetEstelamAsli.Shared;

namespace Mediator.Ex.Samat.GetEstelamAsli.Models
{
    public interface IResult { }

    #region

    public class Result : IResult
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public object ResultData { get; set; }

        public static Result Set(Message message, ReturnValueResponse returnValueResponse, List<ErrorItem> errors = null)
        {
            if (message == null)
                return null;

            return new Result()
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ErrorList = errors,
                ResultData = ResultDataModel.Set(returnValueResponse)
            };
        }

        public static Result SetNewVersion(Message message, ReturnValueResponse returnValueResponse, List<ErrorItem> errors = null)
        {
            if (message == null)
                return null;

            return new Result()
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ErrorList = errors,
                ResultData = NewResultData.Set(returnValueResponse)
            };
        }
    }

    #endregion

    #region PureResult

    public class PureArrayResult : IResult
    {
        public List<PureErrorResult> Errors { get; set; }

        public string HasError { get; set; }

        public object ReturnValue { get; set; }

        public static PureArrayResult Set(GetEstelamAsliResultResponse getEstelamAsliResultResponse)
        {
            if (getEstelamAsliResultResponse is null)
                return null;

            return new PureArrayResult()
            {
                Errors = getEstelamAsliResultResponse.Errors?.Error != null && getEstelamAsliResultResponse.Errors.Error.Any() ? getEstelamAsliResultResponse.Errors.Error.Select(PureErrorResult.Set).ToList() : null,
                HasError = getEstelamAsliResultResponse.HasError.ToSafeString(),
                ReturnValue = PureResultReturnValue.Set(getEstelamAsliResultResponse.ReturnValue)
            };
        }

        public static PureArrayResult SetNewVersion(GetEstelamAsliResultResponse getEstelamAsliResultResponse)
        {
            if (getEstelamAsliResultResponse is null)
                return null;

            return new PureArrayResult()
            {
                Errors = getEstelamAsliResultResponse.Errors?.Error != null && getEstelamAsliResultResponse.Errors.Error.Any() ? getEstelamAsliResultResponse.Errors.Error.Select(PureErrorResult.Set).ToList() : null,
                HasError = getEstelamAsliResultResponse.HasError.ToSafeString(),
                ReturnValue = NewPureResultReturnValue.Set(getEstelamAsliResultResponse.ReturnValue) 
            };
        }
    }

    public class PureObjectResult : IResult
    {
        public ErrorResult Errors { get; set; }

        public string HasError { get; set; }

        public object ReturnValue { get; set; }

        public static PureObjectResult Set(GetEstelamAsliResultResponse getEstelamAsliResultResponse)
        {
            if (getEstelamAsliResultResponse is null) return null;

            return new PureObjectResult
            {
                Errors = getEstelamAsliResultResponse.Errors?.Error != null && getEstelamAsliResultResponse.Errors.Error.Any() ? ErrorResult.Set(getEstelamAsliResultResponse.Errors.Error.FirstOrDefault()) : null,
                HasError = getEstelamAsliResultResponse.HasError,
                ReturnValue = PureResultReturnValue.Set(getEstelamAsliResultResponse.ReturnValue)
            };
        }

        public static PureObjectResult SetNewVersion(GetEstelamAsliResultResponse getEstelamAsliResultResponse)
        {
            return new PureObjectResult
            {
                Errors = getEstelamAsliResultResponse.Errors?.Error != null && getEstelamAsliResultResponse.Errors.Error.Any() ? ErrorResult.Set(getEstelamAsliResultResponse.Errors.Error.FirstOrDefault()) : null,
                HasError = getEstelamAsliResultResponse.HasError,
                ReturnValue = NewPureResultReturnValue.Set(getEstelamAsliResultResponse.ReturnValue) 
            };
        }
    }

    public class PureErrorObjectResult : IResult
    {
        public ErrorResult Errors { get; set; }

        public string HasError { get; set; }

        public object ReturnValue { get; set; }        
    }

    #endregion
}
