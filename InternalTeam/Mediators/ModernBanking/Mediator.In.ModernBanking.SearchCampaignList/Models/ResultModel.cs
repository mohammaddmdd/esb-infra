using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.SearchCampaignList.Models
{
    public interface IResponseBody { }

    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public ResultDataModel ResultData { get; set; }



        public static string Create(Message message, List<BatchSearchCampaignResponse> responseModel = null, ErrorResponseModel errorResponseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ErrorList = GenerateErrorList(errorResponseModel),
                ResultData = ResultDataModel.Create(responseModel)
            }.ToJson();
        }

        private static List<ErrorItem> GenerateErrorList(ErrorResponseModel errorResponseModel)
        {
            if (errorResponseModel == null || errorResponseModel.Errors == null || errorResponseModel.Errors.Count == 0)
            {
                return null;
            }

            var errorItems = new List<ErrorItem>();

            foreach (var error in errorResponseModel.Errors)
            {
                foreach (var item in error.Value)
                {
                    errorItems.Add(new ErrorItem { Code = 1038, Desc = item, ParamName = error.Key, ParamPath = error.Key });
                }
            }
            return errorItems;
        }
    }
}
