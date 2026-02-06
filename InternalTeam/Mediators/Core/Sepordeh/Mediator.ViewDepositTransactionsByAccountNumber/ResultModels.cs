using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.ViewDepositTransactionsByAccountNumber
{
    public interface IResultModel
    {

    }
    public class ResultModel
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public List<IResultModel> ResultData { get; set; }

        public static ResultModel Set(Message message, List<IResultModel> model)
        {
            return new ResultModel
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == 1,
                ResultData = model
            };
        }
    }
    public class SuccessResultModel : ViewDepositTransactionsBase, IResultModel
    {
        public string SideImd { get; set; }
        public string TerminalNumber { get; set; }
        public string AcquirerImd { get; set; }
        public string SideCardNumber { get; set; }
        public string PursuitNumber { get; set; }
        public string CoreTime { get; set; }
        public string SideName { get; set; }
        public string SideAccountNumber { get; set; }
        public string CoreDate { get; set; }
        public string BillSerialNumber { get; set; }
        public string RRN { get; set; }
        public string OptionalDescription { get; set; }
        public string CardNumber { get; set; }
        public static SuccessResultModel Set(ViewDepositTransactionsInfoVO model)
        {

            if (model == null)
            {
                return null;
            }
            else
            {
                return new SuccessResultModel
                {
                    AccountNumber = model.AccountNumber,
                    BalanceAmount = model.BalanceAmount,
                    Bed = string.IsNullOrWhiteSpace(model.Bed) ? "0" : "1",
                    Bes = string.IsNullOrWhiteSpace(model.Bes) ? "0" : "1",
                    TransactionDate = model.TransactionDate,
                    TransactionTime = model.TransactionTime,
                    SideNationalCode = model.SideNationalCode,
                    DocNumber = model.DocNumber,
                    OperatorCode = model.OperatorCode,
                    SpecialNumber = model.SpecialNumber,
                    TransactionCode = model.TransactionCode,
                    SideImd = model.OtherValues.GetValue("sideImd"),
                    TerminalNumber = model.OtherValues.GetValue("terminalNumber"),
                    AcquirerImd = model.OtherValues.GetValue("acquirerImd"),
                    SideCardNumber = model.OtherValues.GetValue("sideCardNumber"),
                    PursuitNumber = model.OtherValues.GetValue("pursuitNumber"),
                    CoreTime = model.OtherValues.GetValue("coreTime"),
                    SideName = model.OtherValues.GetValue("sideName"),
                    SideAccountNumber = model.OtherValues.GetValue("sideAccountNumber"),
                    CoreDate = model.OtherValues.GetValue("coreDate"),
                    BillSerialNumber = model?.OtherValues.GetValue("secondaryBillSerialNumber"),
                    RRN = model.OtherValues.GetValue("rrn"),
                    OptionalDescription = model.OtherValues.GetValue("optionalDescription"),
                    CardNumber = model.OtherValues.GetValue("cardNumber")
                };
            }
        }
    }
    public static class DictionaryGetValue
    {
        public static TValue GetValue<TKey, TValue>(this IDictionary<TKey, TValue> dict, TKey key, TValue defaultValue = default(TValue))
        {
            TValue value;
            return dict.TryGetValue(key, out value) ? value : defaultValue;
        }
    }
}
