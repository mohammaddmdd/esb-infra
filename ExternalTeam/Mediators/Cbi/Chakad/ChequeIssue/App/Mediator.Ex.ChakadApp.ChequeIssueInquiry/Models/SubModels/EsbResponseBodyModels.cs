using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.ChakadApp.ChequeIssueInquiry.Models.SubModels
{
    public class EsbResponseBody
    {
        public bool? IsSuccess { get; set; }
        public string Message { get; set; }
        public int? RsCode { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public EsbResponseResultData ResultData { get; set; }

        public static EsbResponseBody Set(EsbResponseBody responseBody)
        {
            if (responseBody is null) return null;

            return new EsbResponseBody
            {
                IsSuccess = responseBody.IsSuccess,
                Message = responseBody.Message,
                RsCode = responseBody.RsCode,
                ErrorList = responseBody.ErrorList,
                ResultData = responseBody.ResultData
            };
        }
    }
}
