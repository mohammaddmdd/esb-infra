using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Ach.SearchPayaDetailsFromCore.Models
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

        public static List<ResultDataModel> Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return responseModel.AchDetailsVOS.SearchAchDetailsVOs.Select(item => new ResultDataModel
            {
                RefrenceNumber = item.EndNew,
                ExecutionDate = item.ExecDate,
                TransactionDateTime = item.Datetime,
                Amount = item.Amount,
                BankSwiftCode = item.Bank,
                State = item.State,
                BranchCode = item.Branch,
                SourceIban = item.Sheb,
                SourceDepositNumber = item.Acc,
                DestinationIban = item.Accsheb,
                SourceComment = item.SrcComment,
                AccountName = item.Accname,
                NewFormatState = item.NewFormatState,
                DocumentNumber = item.DocumentNumber,
                TransactionNumber = item.TransactionNumber,
                DestinationBankCode = item.DestBankCode,
                DestinationBankName = item.DestBankName,
                TransferMoneyBillNumber = item.TransferMoneyBillNumber,
                ForeignState = item.ForeignState,
                PersianState = item.PersianState,
                SrcTMBillNumber = item.SrcTMBillNumber,
                RegisterTime = item.RegisterTime,
            }).ToList();
        }
    }
}