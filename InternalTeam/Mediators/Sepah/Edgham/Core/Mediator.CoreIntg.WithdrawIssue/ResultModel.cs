using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.CoreIntg.WithdrawIssue
{
    public interface IResultModel
    {
        int RsCode { get; set; }
        string UID { get; set; }
        string Message { get; set; }
        bool IsSuccess { get; set; }
    }

    public class ResultModel : IResultModel
    {
        public int RsCode { get; set; }
        public string UID { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }

        public static IResultModel Set(int rsCode, string uid, GeneralVO model)
        {
            return new SuccessResultModel
            {
                IsSuccess = rsCode == 1,
                RsCode = rsCode,
                Message = model.errorMessage,
                UID = uid
            };
        }
    }

    public class SuccessResultModel : ResultModel
    {
        public ResultDataModel ResultData { get; set; }
        public static IResultModel Set(int rsCode, string uid, TransferMoneyReturnVO model)
        {
            return new SuccessResultModel
            {
                IsSuccess = rsCode == 1,
                RsCode = rsCode,
                Message = model.errorMessage,
                UID = uid,
                ResultData= ResultDataModel.Set(model)
            };
        }
    }
    public class ResultDataModel
    {
        public string TransactionCode { get; set; }
        public long CurrentAmount { get; set; }
        public static ResultDataModel Set(TransferMoneyReturnVO model)
        {
            if (model == null)
                return null;
            return new ResultDataModel {
                TransactionCode = model.transactionCode,
                CurrentAmount = model.currentAmount.ToSafeLong()
            };
        }
    }

}
