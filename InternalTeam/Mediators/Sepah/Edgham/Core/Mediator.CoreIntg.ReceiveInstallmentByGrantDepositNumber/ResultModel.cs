using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.CoreIntg.ReceiveInstallmentByGrantDepositNumber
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
        public object ResultData { get; set; }

        public static ResultModel Set(int rsCode, string uid,string transactionCode,string message)
        {
            return new ResultModel
            {
                IsSuccess = rsCode == 1,
                RsCode = rsCode,
                Message = message,
                UID = uid,
                ResultData = new
                {
                    TransactionCode = transactionCode
                }

            };
        }
      
    }
}
