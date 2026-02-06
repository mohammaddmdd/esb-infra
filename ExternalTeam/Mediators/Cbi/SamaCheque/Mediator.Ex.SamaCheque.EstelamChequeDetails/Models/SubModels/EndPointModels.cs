
namespace Mediator.Ex.SamaCheque.EstelamChequeDetails.Models.SubModels
{
    public class EndPointResult
    {
        public ReturnValueResult ReturnValue { get; set; }
        public bool? HasError { get; set; }
        public string ErrorCode { get; set; }
        public string ErrorMsg { get; set; }
        public static EndPointResult Create(Response response,ReturnValueResult? returnValue, string msg, int rscode)
        {
            return new EndPointResult
            {
                ErrorCode = rscode.ToString(),
                ErrorMsg = msg,
                HasError = !response.IsSuccess,
                ReturnValue = returnValue
            };
        }
        public static EndPointResult Create(string errorCode, string errorMsg, bool hasError, ReturnValueResult? returnValue)
        {
            return new EndPointResult
            {
                ErrorCode = errorCode,
                ErrorMsg = errorMsg,
                HasError = hasError,
                ReturnValue = returnValue
            };
        }
    }
}
