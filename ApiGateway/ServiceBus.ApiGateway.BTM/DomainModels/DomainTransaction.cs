using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.EntityFrameworkCore.Internal;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace ServiceBus.ApiGateway.BTM.DomainModels
{
    public interface ITransactionObject { }

    [Serializable]
    public class SearchTransactionDateTimePeriodModel
    {
        public DateTime FromDateTime { get; set; }
        public DateTime ToDateTime { get; set; }
        public int ClientId { get; set; }
    }

    [Serializable]
    public class SearchTransactionModel
    {
        public string TransactionId { get; set; }
        public string UID { get; set; }
    }

    [Serializable]
    public class DomainTransaction
    {
        [JsonProperty("TransactionId")]
        public string TransactionId { get; set; }
        [JsonProperty("ClientId")]
        public int ClientId { get; set; }
        [JsonProperty("Index")]
        public int Index { get; set; }
        [JsonProperty("DataKind")]
        public int DataKind { get; set; }
        [JsonProperty("DataKindName")]
        public string DataKindName { get; set; }
        [JsonProperty("RequestId")]
        public string RequestId { get; set; }
        [JsonProperty("RequestZone")]
        public int RequestZone { get; set; }
        [JsonProperty("RsCode")]
        public int RsCode { get; set; }
        [JsonProperty("CreateDateTime")]
        public DateTime CreateDateTime { get; set; }
        [JsonProperty("SkipFailedReverse")]
        public bool SkipFailedReverse { get; set; }
        [JsonProperty("Irreversible")]
        public bool Irreversible { get; set; }
        [JsonProperty("PaymentTimeout")]
        public int PaymentTimeout { get; set; }
        [JsonProperty("ExtraData")]
        public string ExtraData { get; set; }
        [JsonProperty("IsAllSubTrxSuccess")]
        public bool IsAllSubTrxSuccess { get; set; }
        [JsonProperty("State")]
        public TransactionState? State { get; set; }
    }

    public class EdghamTransactionStatusModel
    {
        [JsonProperty("TransactionCode")]
        public string TransactionCode { get; set; }
        [JsonProperty("TransactionDate")]
        public DateTime TransactionDate { get; set; }
        [JsonProperty("TransactionStatus")]
        public string TransactionStatus { get; set; }
    }

    public enum TransactionStatus
    {
        UnSuccess, Success, Reversing, Reversed
    }

    public class EdghamTransactionPeriodModel
    {
        [JsonProperty("UID")]
        public string UID { get; set; }
        [JsonProperty("ServiceType")]
        public string ServiceType { get; set; }
        [JsonProperty("Status")]
        public string Status { get; set; }
        [JsonProperty("Date")]
        public string Date { get; set; }
        [JsonProperty("Amount")]
        public string Amount { get; set; }

        public static List<EdghamTransactionPeriodModel> Set(List<Transaction> models)
        {
            if (models == null || !models.Any())
                return null;

            var result = new List<EdghamTransactionPeriodModel>();
            foreach (var model in models)
            {
                if (model.IssueTransactions != null && model.IssueTransactions.Any())
                    SetIssueModel(model, result);
                else if (model.InstallmentPaymentTransactions != null && model.InstallmentPaymentTransactions.Any())
                    SetInstallmentModel(model, result);
                else if (model.ChequeWithrawTransactions != null && model.ChequeWithrawTransactions.Any())
                    SetChequeWithrawModel(model, result);
            }
            return result;
        }

        public static void SetIssueModel(Transaction model,List<EdghamTransactionPeriodModel> result)
        {
            bool successReverse = false;
            //Check Success Reverse Transaction
            if (model.IssueTransactions.Any(a => a.IsSuccess && a.TransactionType == TransactionKind.IssueDocumentReverse))
            {
                var itemOriginal = model.IssueTransactions.LastOrDefault(l => l.IsSuccess && l.TransactionType == TransactionKind.IssueDocument);
                //Check Exists Success Transaction 
                if (itemOriginal != null)
                    result.Add(SetSingleModel(itemOriginal.TransactionId, itemOriginal.InsertDate, EdghamServiceType.ORIGINAL, EdghamTransactionStatus.REVERSED, itemOriginal.TotalAmount.ToZeroDefault()));
                else
                {
                    //TimeOut Transaction but Success Reverse
                    var item = model.IssueTransactions.LastOrDefault(l => !l.IsSuccess && l.TransactionType == TransactionKind.IssueDocument);
                    if (item != null)
                        result.Add(SetSingleModel(item.TransactionId, item.InsertDate, EdghamServiceType.ORIGINAL, EdghamTransactionStatus.FAILED, item.TotalAmount.ToZeroDefault()));
                }
                var itemReverse = model.IssueTransactions.Last(l => l.IsSuccess && l.TransactionType == TransactionKind.IssueDocumentReverse);
                result.Add(SetSingleModel(itemReverse.TransactionId, itemReverse.InsertDate, EdghamServiceType.REVERSE, EdghamTransactionStatus.SUCCESS, itemReverse.TotalAmount.ToZeroDefault()));

                successReverse = true;
            }
            //Check Success  Transaction
            else if (model.IssueTransactions.Any(a => a.IsSuccess && a.TransactionType == TransactionKind.IssueDocument))
            {
                var item = model.IssueTransactions.Last(l => l.IsSuccess && l.TransactionType == TransactionKind.IssueDocument);
                result.Add(SetSingleModel(item.TransactionId, item.InsertDate, EdghamServiceType.ORIGINAL, EdghamTransactionStatus.SUCCESS,item.TotalAmount.ToZeroDefault()));
            }
            else
            {
                //Failed Transaction
                var item = model.IssueTransactions.LastOrDefault(l => !l.IsSuccess && l.TransactionType == TransactionKind.IssueDocument);
                if (item != null)
                    result.Add(SetSingleModel(item.TransactionId, item.InsertDate, EdghamServiceType.ORIGINAL, EdghamTransactionStatus.FAILED, item.TotalAmount.ToZeroDefault()));
            }
            //Check Failed Reverse Transaction
            if (!successReverse && model.IssueTransactions.Any(a => !a.IsSuccess && a.TransactionType == TransactionKind.IssueDocumentReverse))
            {
                var item = model.IssueTransactions.Last(l => !l.IsSuccess && l.TransactionType == TransactionKind.IssueDocumentReverse);
                result.Add(SetSingleModel(item.TransactionId, item.InsertDate, EdghamServiceType.REVERSE, EdghamTransactionStatus.FAILED, item.TotalAmount.ToZeroDefault()));
            }
        }

        public static void SetInstallmentModel(Transaction model,List<EdghamTransactionPeriodModel> result)
        {
            bool successReverse = false;
            //Check Success Reverse Transaction
            if (model.InstallmentPaymentTransactions.Any(a => a.IsSuccess && a.TransactionType == TransactionKind.InstallmentPaymentReverse))
            {
                var itemOriginal = model.InstallmentPaymentTransactions.LastOrDefault(l => l.IsSuccess && l.TransactionType == TransactionKind.InstallmentPayment);
                //Check Exists Success Transaction 
                if (itemOriginal != null)
                    result.Add(SetSingleModel(itemOriginal.TransactionId, itemOriginal.InsertDate, EdghamServiceType.ORIGINAL, EdghamTransactionStatus.REVERSED, itemOriginal.Amount.ToZeroDefault()));
                else
                {
                    //TimeOut Transaction but Success Reverse
                    var item = model.InstallmentPaymentTransactions.LastOrDefault(l => !l.IsSuccess && l.TransactionType == TransactionKind.InstallmentPayment);
                    if (item != null)
                        result.Add(SetSingleModel(item.TransactionId, item.InsertDate, EdghamServiceType.ORIGINAL, EdghamTransactionStatus.FAILED, item.Amount.ToZeroDefault()));
                }
                var itemReverse = model.InstallmentPaymentTransactions.Last(l => l.IsSuccess && l.TransactionType == TransactionKind.InstallmentPaymentReverse);
                result.Add(SetSingleModel(itemReverse.TransactionId, itemReverse.InsertDate, EdghamServiceType.REVERSE, EdghamTransactionStatus.SUCCESS, itemReverse.Amount.ToZeroDefault()));

                successReverse = true;
            }
            //Check Success  Transaction
            else if (model.InstallmentPaymentTransactions.Any(a => a.IsSuccess && a.TransactionType == TransactionKind.InstallmentPayment))
            {
                var item = model.InstallmentPaymentTransactions.Last(l => l.IsSuccess && l.TransactionType == TransactionKind.InstallmentPayment);
                result.Add(SetSingleModel(item.TransactionId, item.InsertDate, EdghamServiceType.ORIGINAL, EdghamTransactionStatus.SUCCESS, item.Amount.ToZeroDefault()));
            }
            else
            {
                //Failed Transaction
                var item = model.InstallmentPaymentTransactions.LastOrDefault(l => !l.IsSuccess && l.TransactionType == TransactionKind.InstallmentPayment);
                if (item != null)
                    result.Add(SetSingleModel(item.TransactionId, item.InsertDate, EdghamServiceType.ORIGINAL, EdghamTransactionStatus.FAILED,item.Amount.ToZeroDefault()));
            }
            //Check Failed Reverse Transaction
            if (!successReverse && model.InstallmentPaymentTransactions.Any(a => !a.IsSuccess && a.TransactionType == TransactionKind.InstallmentPaymentReverse))
            {
                var item = model.InstallmentPaymentTransactions.Last(l => !l.IsSuccess && l.TransactionType == TransactionKind.InstallmentPaymentReverse);
                result.Add(SetSingleModel(item.TransactionId, item.InsertDate, EdghamServiceType.REVERSE, EdghamTransactionStatus.FAILED, item.Amount.ToZeroDefault()));
            }
        }

        public static void SetChequeWithrawModel(Transaction model,List<EdghamTransactionPeriodModel> result)
        {
            bool successReverse = false;
            //Check Success Reverse Transaction
            if (model.ChequeWithrawTransactions.Any(a => a.IsSuccess && a.TransactionType == TransactionKind.ChequeWithrawReverse))
            {
                var itemOriginal = model.ChequeWithrawTransactions.LastOrDefault(l => l.IsSuccess && l.TransactionType == TransactionKind.ChequeWithraw);
                //Check Exists Success Transaction 
                if (itemOriginal != null)
                    result.Add(SetSingleModel(itemOriginal.TransactionId, itemOriginal.InsertDate, EdghamServiceType.ORIGINAL, EdghamTransactionStatus.REVERSED,itemOriginal.Amount.ToZeroDefault()));
                else
                {
                    //TimeOut Transaction but Success Reverse
                    var item = model.ChequeWithrawTransactions.LastOrDefault(l => !l.IsSuccess && l.TransactionType == TransactionKind.ChequeWithraw);
                    if (item != null)
                        result.Add(SetSingleModel(item.TransactionId, item.InsertDate, EdghamServiceType.ORIGINAL, EdghamTransactionStatus.FAILED, item.Amount.ToZeroDefault()));
                }
                var itemReverse = model.ChequeWithrawTransactions.Last(l => l.IsSuccess && l.TransactionType == TransactionKind.ChequeWithrawReverse);
                result.Add(SetSingleModel(itemReverse.TransactionId, itemReverse.InsertDate, EdghamServiceType.REVERSE, EdghamTransactionStatus.SUCCESS,itemReverse.Amount.ToZeroDefault()));

                successReverse = true;
            }
            //Check Success  Transaction
            else if (model.ChequeWithrawTransactions.Any(a => a.IsSuccess && a.TransactionType == TransactionKind.ChequeWithraw))
            {
                var item = model.ChequeWithrawTransactions.Last(l => l.IsSuccess && l.TransactionType == TransactionKind.ChequeWithraw);
                result.Add(SetSingleModel(item.TransactionId, item.InsertDate, EdghamServiceType.ORIGINAL, EdghamTransactionStatus.SUCCESS, item.Amount.ToZeroDefault()));
            }
            else
            {
                //Failed Transaction
                var item = model.ChequeWithrawTransactions.LastOrDefault(l => !l.IsSuccess && l.TransactionType == TransactionKind.ChequeWithraw);
                if (item != null)
                    result.Add(SetSingleModel(item.TransactionId, item.InsertDate, EdghamServiceType.ORIGINAL, EdghamTransactionStatus.FAILED, item.Amount.ToZeroDefault()));
            }
            //Check Failed Reverse Transaction
            if (!successReverse && model.ChequeWithrawTransactions.Any(a => !a.IsSuccess && a.TransactionType == TransactionKind.ChequeWithrawReverse))
            {
                var item = model.ChequeWithrawTransactions.Last(l => !l.IsSuccess && l.TransactionType == TransactionKind.ChequeWithrawReverse);
                result.Add(SetSingleModel(item.TransactionId, item.InsertDate, EdghamServiceType.REVERSE, EdghamTransactionStatus.FAILED,item.Amount.ToZeroDefault()));
            }
        }

        public static EdghamTransactionPeriodModel SetSingleModel(string tid, DateTime tranDateTime,EdghamServiceType serviceType, EdghamTransactionStatus transactionType,string amount)
        {
            return new EdghamTransactionPeriodModel
            {
                UID = tid,
                ServiceType = serviceType.ToString(),
                Status = transactionType.ToString(),
                Date = new PersianDateTimeHelper(tranDateTime).ToString("yyyyMMdd"),
                Amount = amount + ".00"
            };
        }

        public override string ToString()
        {
            return $"{UID},{ServiceType},{Status},{Date},{Amount}";
        }
    }

    public enum EdghamServiceType
    {
        ORIGINAL, REVERSE
    }

    public enum EdghamTransactionStatus
    {
        SUCCESS, REVERSED, FAILED
    }

}
