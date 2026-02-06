using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.IranNara.GetBlankChequesOfBranch
{
    public interface IResultModel
    {
        int RsCode { get; set; }
        string Message { get; set; }
        bool IsSuccess { get; set; }
    }

    public class SuccessResultModel : IResultModel
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public ResultDataModel ResultData { get; set; }

        public static SuccessResultModel Set(Message message, ResponseModel model)
        {
            return new SuccessResultModel
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == 1,
                ResultData = ResultDataModel.Set(model)
            };
        }
    }
    public class ResultDataModel 
    {
        public List<ChequeSheet> chequeSheets { get; set; }
        public string transactionCode { get; set; }

        public static ResultDataModel Set(ResponseModel model)
        {
            if (model == null)
                return null;
            else
            {
                return new ResultDataModel
                {
                    chequeSheets = model.ChequeSheetList?.ChequeSheet,                 
                    transactionCode = model?.TransactionCode
                };
            }
        }
    }

    public class FailedResultModel : IResultModel
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }

        public static FailedResultModel Set(Message message)
        {
            return new FailedResultModel
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == 1
            };
        }
    }
}
