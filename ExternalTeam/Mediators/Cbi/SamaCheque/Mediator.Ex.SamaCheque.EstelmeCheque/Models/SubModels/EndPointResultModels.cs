using Mediator.Ex.SamaCheque.EstelmeCheque.Shared;
using System.Linq;

namespace Mediator.Ex.SamaCheque.EstelmeCheque.Models.SubModels
{
    public class EndPointResult
    {
        public string ReturnValue { get; set; }

        public bool HasError { get; set; }

        public string ErrorCode { get; set; }

        public string ErrorMsg { get; set; }

        public static EndPointResult Create(Response response, string msg, string rscode)
        {
            return new EndPointResult
            {
                ErrorCode = response.IsSuccess ? ((int)RsCodeType.UnknownError).ToString() : rscode,
                ErrorMsg = response.IsSuccess ? string.Empty : (string.IsNullOrWhiteSpace(msg) ? response.Message : msg),
                HasError = !response.IsSuccess,
                ReturnValue = response.IsSuccess ? (((response.ResultData?.Cheques != null && response.ResultData.Cheques.Any()) ? response.ResultData.Cheques.Count : 0)).ToString() : null
            };
        }
        public static EndPointResult Create(string errorCode, string errorMsg, bool hasError, long? returnValue)
        {
            return new EndPointResult
            {
                ErrorCode = errorCode,
                ErrorMsg = errorMsg,
                HasError = hasError,
                ReturnValue = returnValue.ToString()
            };
        }
    }
}
