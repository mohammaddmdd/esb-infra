using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Business;
using ServiceBus.ApiGateway.BTM.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.BTM.DomainModels
{
    public interface IDomainReverseTransaction
    {
        [JsonProperty("TransactionDate")]
        DateTime TransactionDate { get; set; }
        [JsonProperty("TransactionKind")]
        TransactionKind TransactionKind { get; set; }
    }
    public class DomainReverseTransaction : IDomainReverseTransaction
    {
        [JsonProperty("TransactionDate")]
        public DateTime TransactionDate { get; set; }
        [JsonProperty("TransactionKind")]
        public TransactionKind TransactionKind { get; set; }
    }

    public class IssueReverseResult : DomainReverseTransaction
    {
        [JsonProperty("DocNumber")]
        public string DocNumber { get; set; }
        [JsonProperty("TransactionCode")]
        public string TransactionCode { get; set; }
        [JsonProperty("SerialNumber")]
        public string SerialNumber { get; set; }

        public static DomainReverseTransaction Set(IssueTransaction model)
        {
            if (model == null)
                return null;
            return new IssueReverseResult
            {
                DocNumber = model.DocNumber,
                TransactionCode = model.TransactionCode,
                SerialNumber = model.BillSerialNumber,
                TransactionDate = model.InsertDate,
                TransactionKind = model.TransactionType
            };
        }
    }

    public class ArdReverseResult : DomainReverseTransaction
    {
        [JsonProperty("DocNumber")]
        public string DocNumber { get; set; }
        [JsonProperty("TransactionCode")]
        public string TransactionCode { get; set; }
        [JsonProperty("SerialNumber")]
        public string SerialNumber { get; set; }
        [JsonProperty("SecondDocNumber")]
        public string SecondDocNumber { get; set; }
        [JsonProperty("Message")]
        public string Message { get; set; }
        public static DomainReverseTransaction Set(ArdTransaction model)
        {
            if (model == null)
                return null;
            return new ArdReverseResult
            {
                DocNumber = model.DocNumber,
                TransactionCode = model.TransactionCode,
                SerialNumber = model.BillSerialNumber,
                TransactionDate = model.InsertDate,
                TransactionKind = model.TransactionType,
                SecondDocNumber = model.SecondDocNumber,
                Message=model.Message
            };
        }
    }

    public class BillChargeReverseResult : DomainReverseTransaction
    {
        [JsonProperty("DocNumber")]
        public string DocNumber { get; set; }
        [JsonProperty("SerialNumber")]
        public string SerialNumber { get; set; }
        [JsonProperty("RefNumber")]
        public string RefNumber { get; set; }
        [JsonProperty("SeqCounter")]
        public string SeqCounter { get; set; }

        public static DomainReverseTransaction Set(BillChargeTransaction model)
        {
            if (model == null)
                return null;
            return new BillChargeReverseResult
            {
                DocNumber = model.FileNumber,
                SerialNumber = model.BillId,
                RefNumber = model.ReferenceNo,
                SeqCounter = model.TraceNo,
                TransactionDate = model.InsertDate,
                TransactionKind = model.TransactionType
            };
        }
    }

    public class ChargingReverseResult : DomainReverseTransaction
    {
        [JsonProperty("SerialNumber")]
        public string SerialNumber { get; set; }
        [JsonProperty("RefNumber")]
        public string RefNumber { get; set; }
        [JsonProperty("SeqCounter")]
        public string SeqCounter { get; set; }

        public static DomainReverseTransaction Set(ChargingTransaction model)
        {
            if (model == null)
                return null;
            return new ChargingReverseResult
            {
                SerialNumber = model.SerialNum,
                RefNumber = model.ReferenceNo,
                SeqCounter = model.TraceNo,
                TransactionDate = model.InsertDate,
                TransactionKind = model.TransactionType
            };
        }
    }

    public class AssuranceReverseResult : DomainReverseTransaction
    {
        [JsonProperty("TransactionCode")]
        public string TransactionCode { get; set; }
        [JsonProperty("SerialNumber")]
        public string SerialNumber { get; set; }

        public static DomainReverseTransaction Set(AssuranceTransaction model)
        {
            if (model == null)
                return null;
            return new AssuranceReverseResult
            {
                TransactionCode = model.TransactionCode,
                SerialNumber = model.Serial,
                TransactionDate = model.InsertDate,
                TransactionKind = model.TransactionType
            };
        }
    }

    public class SatnaReverseResult : DomainReverseTransaction
    {
        [JsonProperty("RefNumber")]
        public string RefNumber { get; set; }
        [JsonProperty("SeqCounter")]
        public string SeqCounter { get; set; }
        [JsonProperty("TransactionCode")]
        public string TransactionCode { get; set; }

        public static DomainReverseTransaction Set(SatnaTransaction model)
        {
            if (model == null)
                return null;
            return new SatnaReverseResult
            {
                TransactionCode = model.TransactionCode,
                SeqCounter = model.SpecialNumber,
                TransactionDate = model.InsertDate,
                TransactionKind = model.TransactionType,
                RefNumber = model.UserReferenceNumber
            };
        }
    }

    public class PayaReverseResult : DomainReverseTransaction
    {
        [JsonProperty("RefNumber")]
        public string RefNumber { get; set; }
        [JsonProperty("SeqCounter")]
        public string SeqCounter { get; set; }
        [JsonProperty("TransactionCode")]
        public string TransactionCode { get; set; }
        [JsonProperty("SerialNumber")]
        public string SerialNumber { get; set; }

        public static DomainReverseTransaction Set(PayaTransaction model)
        {
            if (model == null)
                return null;
            return new PayaReverseResult
            {
                TransactionCode = model.TransactionCode,
                SerialNumber = model.TransferMoneyBillNumber,
                SeqCounter = model.SpecialNumber,
                TransactionDate = model.InsertDate,
                TransactionKind = model.TransactionType,
                RefNumber = model.EndToEndId
            };
        }
    }

    public class ChequeWithrawReverseResult : DomainReverseTransaction
    {
        [JsonProperty("SeqCounter")]
        public string SeqCounter { get; set; }
        [JsonProperty("TransactionCode")]
        public string TransactionCode { get; set; }
        [JsonProperty("SerialNumber")]
        public string SerialNumber { get; set; }

        public static DomainReverseTransaction Set(ChequeWithrawTransaction model)
        {
            if (model == null)
                return null;
            return new ChequeWithrawReverseResult
            {
                TransactionCode = model.TransactionCode,
                SerialNumber = model.Serial,
                SeqCounter = model.Seri,
                TransactionDate = model.InsertDate,
                TransactionKind = model.TransactionType
            };
        }
    }

    public class AssuranceEditReverseResult : DomainReverseTransaction
    {
        [JsonProperty("TransactionCode")]
        public string TransactionCode { get; set; }
        [JsonProperty("SerialNumber")]
        public string SerialNumber { get; set; }

        public static DomainReverseTransaction Set(AssuranceEditTransaction model)
        {
            if (model == null)
                return null;
            return new AssuranceEditReverseResult
            {
                TransactionCode = model.TransactionCode,
                SerialNumber = model.Serial,
                TransactionDate = model.InsertDate,
                TransactionKind = model.TransactionType
            };
        }
    }

    public class InstallmentPaymentReverseResult : DomainReverseTransaction
    {
        [JsonProperty("DocNumber")]
        public string DocNumber { get; set; }
        [JsonProperty("TransactionCode")]
        public string TransactionCode { get; set; }

        public static DomainReverseTransaction Set(InstallmentPaymentTransaction model)
        {
            if (model == null)
                return null;
            return new InstallmentPaymentReverseResult
            {
                TransactionCode = model.TransactionCode,
                DocNumber = model.FileNumber,
                TransactionDate = model.InsertDate,
                TransactionKind = model.TransactionType
            };
        }
    }

    public class TransferCardReverseResult : DomainReverseTransaction
    {
        [JsonProperty("amount")]
        public long amount { get; set; }

        [JsonProperty("trackingNumber")]
        public string trackingNumber { get; set; }

        public static IDomainReverseTransaction Set(TransferCardTransaction model,int status,string trackingNum)
        {
            if (model == null)
                return null;
            return new TransferCardReverseResult
            {
                amount = model.Amount,
                trackingNumber = trackingNum,
                TransactionDate = model.InsertDate,
                TransactionKind = model.TransactionType
            };
        }

    }

    public class ReceivePodInstallmentReverseResult : DomainReverseTransaction
    {
        [JsonProperty("Number")]
        public string Number { get; set; }
        [JsonProperty("Title")]
        public string Title { get; set; }
        [JsonProperty("RequestDate")]
        public string RequestDate { get; set; }
        [JsonProperty("GrantDate")]
        public string GrantDate { get; set; }
        [JsonProperty("EndDate")]
        public string EndDate { get; set; }
        [JsonProperty("InstallmentCount")]
        public string InstallmentCount { get; set; }
        [JsonProperty("RequestedDuration")]
        public string RequestedDuration { get; set; }
        [JsonProperty("ApprovedDuration")]
        public string ApprovedDuration { get; set; }
        [JsonProperty("LoanTypeCode")]
        public string LoanTypeCode { get; set; }
        [JsonProperty("LoanTypeName")]
        public string LoanTypeName { get; set; }
        [JsonProperty("RequestedAmount")]
        public string RequestedAmount { get; set; }
        [JsonProperty("ApprovedAmount")]
        public string ApprovedAmount { get; set; }
        [JsonProperty("DebtAmount")]
        public string DebtAmount { get; set; }
        [JsonProperty("CurrencyName")]
        public string CurrencyName { get; set; }
        [JsonProperty("CurrencySwiftCode")]
        public string CurrencySwiftCode { get; set; }
        [JsonProperty("FileState")]
        public string FileState { get; set; }
        [JsonProperty("FileStatus")]
        public string FileStatus { get; set; }
        [JsonProperty("PayedAmount")]
        public string PayedAmount { get; set; }
        [JsonProperty("RemainingMainAmount")]
        public string RemainingMainAmount { get; set; }
        [JsonProperty("FirstUnPayedInstallmentNumber")]
        public string FirstUnPayedInstallmentNumber { get; set; }
        [JsonProperty("DeliveryDateFirstUnPayedInstallment")]
        public string DeliveryDateFirstUnPayedInstallment { get; set; }
        [JsonProperty("DiscountAmount")]
        public string DiscountAmount { get; set; }
        [JsonProperty("InstallmentDetails")]
        public List<InstallmentVO> InstallmentDetails { get; set; }

        public static DomainReverseTransaction Set(SearchLoanFile model,DateTime transactionDate, TransactionKind transactionKind)
        {

            if (model == null)
                return null;
            return new ReceivePodInstallmentReverseResult
            {
                Number = model.Number,
                RequestDate = model.RequestDate,
                ApprovedAmount = model.ApprovedAmount,
                ApprovedDuration = model.ApprovedDuration,
                CurrencyName = model.CurrencyName,
                CurrencySwiftCode = model.CurrencySwiftCode,
                DebtAmount = model.DebtAmount,
                DeliveryDateFirstUnPayedInstallment = model.DeliveryDateFirstUnPayedInstallment,
                DiscountAmount = model.DiscountAmount,
                EndDate = model.EndDate,
                FileState = model.FileState,
                FileStatus = model.FileStatus,
                FirstUnPayedInstallmentNumber = model.FirstUnPayedInstallmentNumber,
                GrantDate = model.GrantDate,
                InstallmentCount = model.InstallmentCount,
                InstallmentDetails = model.InstallmentDetails,
                LoanTypeCode = model.LoanTypeCode,
                LoanTypeName = model.LoanTypeName,
                PayedAmount = model.PayedAmount,
                RemainingMainAmount = model.RemainingMainAmount,
                RequestedAmount = model.RequestedAmount,
                RequestedDuration = model.RequestedDuration,
                Title = model.Title,
                TransactionDate = transactionDate,
                TransactionKind = transactionKind
            };
        }

       
    }
    public class BlockDepositReverseResult : DomainReverseTransaction
    {
        [JsonProperty("TransactionCode")]
        public string TransactionCode { get; set; }

        public static DomainReverseTransaction Set(DepositStateChangesTransaction model)
        {
            if (model == null)
                return null;

            return new BlockDepositReverseResult
            {
                TransactionDate = model.InsertDate,
                TransactionCode = model.TransactionCode,
                TransactionKind = model.TransactionType,
            };
        }
    }

    public class UnBlockDepositReverseResult : DomainReverseTransaction
    {
        [JsonProperty("TransactionCode")]
        public string TransactionCode { get; set; }

        public static UnBlockDepositReverseResult Set(DepositStateChangesTransaction model)
        {
            if (model == null)
                return null;

            return new UnBlockDepositReverseResult
            {
                TransactionDate = model.InsertDate,
                TransactionCode = model.TransactionCode,
                TransactionKind = model.TransactionType,
            };
        }
    }

    public class CyberCardReverseResult : DomainReverseTransaction
    {
        [JsonProperty("ReferenceNumber")]
        public string ReferenceNumber { get; set; }

        public static CyberCardReverseResult Set(CyberCardTransaction model)
        {
            if (model == null)
                return null;

            return new CyberCardReverseResult
            {
                TransactionDate = model.InsertDate,
                ReferenceNumber = model.ReferenceNumber,
                TransactionKind = model.TransactionType,
            };
        }
    }


    public interface IDoReverseResult
    {
        DomainReverseTransaction ReverseResult { get; set; }
        bool IsSuccess { get; set; }
        TransactionKind TransactionKind { get; set; }
    }

    public class DoReverseResult : IDoReverseResult
    {
        public DoReverseResult(TransactionKind transactionKind)
        {
            TransactionKind = transactionKind;
        }
        public DomainReverseTransaction ReverseResult { get; set; }
        public bool IsSuccess { get; set; }
        public TransactionKind TransactionKind { get; set; }
        public bool SkipUnSuccessTrx { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; } = 1981;
    }
}
