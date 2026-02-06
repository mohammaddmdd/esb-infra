using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Ex.Samat.SendTashilatNewAsli.Shared;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.Samat.SendTashilatNewAsli.Models
{
    public interface IResult { }

    #region EsbResult

    public class EsbResult : IResult
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static EsbResult Set(Message message, List<ErrorItem> errors = null)
        {
            if (message == null)
                return null;

            return new EsbResult()
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ErrorList = errors
            };
        }
    }

    public class EsbPureResult : IResult
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }
        public List<SamatError> ProviderErrorList { get; set; }
        public static EsbPureResult Set(SendTashilatNewAsliResult tashilat, Message message, List<ErrorItem> errors = null)
        {
            if (message == null)
                return null;

            return new EsbPureResult()
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ErrorList = errors,
                ProviderErrorList = tashilat?.Errors?.Error != null && tashilat.Errors.Error.Count != 0 ? SamatError.Set(tashilat.Errors.Error) : null,
            };
        }
    }

    #endregion

    #region SamatResult

    public class SamatResult : IResult
    {
        public SamatError Errors { get; set; }

        public string HasError { get; set; }

        public string ReturnValue { get; set; }

        public static SamatResult Set(SendTashilatNewAsliResult tashilat)
        {
            return new SamatResult
            {
                Errors = tashilat?.Errors != null && tashilat.Errors.Error.Any() ? SamatError.Set(tashilat.Errors.Error.FirstOrDefault()) : null,
                HasError = tashilat?.HasError != null ? tashilat?.HasError.ToSafeString() : null,
                ReturnValue = tashilat?.ReturnValue != null ? tashilat.ReturnValue.ToSafeString() : null
            };
        }
    }

    public class SamatError
    {
        public string ErrorCd { get; set; }

        public string ErrorDsc { get; set; }

        public static SamatError Set(Error error)
        {
            return new SamatError
            {
                ErrorCd = error.ErrorCd,
                ErrorDsc =  error.ErrorDsc
            };
        }
        public static List<SamatError> Set(List<Error> errors)
        {
            if (errors == null) return null;
            return [.. errors.Select(p => new SamatError { ErrorCd = p.ErrorCd?.Trim(), ErrorDsc = p.ErrorDsc?.Trim() })];
        }        
    }
    #endregion
}
