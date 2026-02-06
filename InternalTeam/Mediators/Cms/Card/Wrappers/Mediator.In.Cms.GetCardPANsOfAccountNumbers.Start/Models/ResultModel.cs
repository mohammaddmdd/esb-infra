using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Cms.GetCardPANsOfAccountNumbers.Start.Models
{
    public class ResultModel
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public ResultDataObjectModel ResultData { get; set; }

        public static string Create(Message message, ResponseModel responseModel)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultDataObjectModel.Create(responseModel)
            }.ToJson();
        }
    }

    public class ResultDataObjectModel
    {
        public List<ResultObjectModel> Result { get; set; }

        public static ResultDataObjectModel Create(ResponseModel responseModel)
        {
            return new ResultDataObjectModel
            {
                Result = responseModel.ResultData
                .Select(item => new ResultObjectModel
                {
                    MainAccountNumber = item.ResultData?.DepositNumber,
                    IbanNumber = item.ResultData?.IbanNumber
                })
                .ToList()
            };
        }
    }

    public class ResultObjectModel
    {
        public ResultObjectModel()
        {
            CardNumbers = new List<string>();
        }

        public List<string> CardNumbers { get; set; }
        public string MainAccountNumber { get; set; }
        public string IbanNumber { get; set; }
    }
}