using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.SearchPayaDetails.Models
{
    public class ResultDataModel
    {
        public string RefrenceNumber { get; set; }
        public string ExecutionDate { get; set; }
        public string TransactionDateTime { get; set; }
        public string Amount { get; set; }
        public string BankSwiftCode { get; set; }
        public string State { get; set; }
        public string BranchCode { get; set; }
        public string SourceIban { get; set; }
        public string SourceDepositNumber { get; set; }
        public string DestinationIban { get; set; }
        public string SourceComment { get; set; }
        public string AccountName { get; set; }
        public string NewFormatState { get; set; }
        public string DocumentNumber { get; set; }
        public string TransactionNumber { get; set; }
        public string DestinationBankCode { get; set; }
        public string DestinationBankName { get; set; }
        public string TransferMoneyBillNumber { get; set; }
        public string PersianState { get; set; }
        public string ForeignState { get; set; }
        public string SrcTMBillNumber { get; set; }
        public string RegisterTime { get; set; }


        public static List<ResultDataModel> Set(List<SearchAchDetailsVO> responseModel)
        {
            if (responseModel == null)
                return null;

            return responseModel.Select(x => new ResultDataModel
            {
                RefrenceNumber = x.EndNew,
                ExecutionDate = x.ExecDate,
                TransactionDateTime = x.Datetime,
                Amount = x.Amount,
                BankSwiftCode = x.Bank,
                State = x.State,
                BranchCode = x.Branch,
                SourceIban = x.Sheb,
                SourceDepositNumber = x.Acc,
                DestinationIban = x.Accsheb,
                SourceComment = x.SrcComment,
                AccountName = x.Accname,
                NewFormatState = x.NewFormatState,
                DocumentNumber = x.DocumentNumber,
                TransactionNumber = x.TransactionNumber,
                DestinationBankCode = x.DestBankCode,
                DestinationBankName = x.DestBankName,
                TransferMoneyBillNumber = x.TransferMoneyBillNumber,
                ForeignState = x.ForeignState,
                PersianState = x.PersianState, 
                SrcTMBillNumber= x.SrcTMBillNumber,
                RegisterTime = x.RegisterTime,  
                
            }).ToList();

        }
    }

   
}
