using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.Cms.GetCustomerCardsList.Models
{
    public interface IResponseBody { }

    internal class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }

        public static string Create(Message message)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode
            }.ToJson();
        }
    }

    internal class StandardResultModel : ResultModel
    {
        public string CustomerNumber { get; set; }
        public List<ResultDataModel> ResultData { get; set; }

        public static string Create(Message message, CardsOfCustomerListVO responseModel)
        {
            return new StandardResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                CustomerNumber = responseModel?.CardsOfCustomerVOs?.CardsOfCustomerVO?.CustomerNumber,
                ResultData = ResultDataModel.Create(responseModel)
            }.ToJson();
        }
    }
}