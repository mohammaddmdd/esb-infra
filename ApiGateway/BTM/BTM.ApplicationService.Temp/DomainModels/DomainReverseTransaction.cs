using BTM.Domain.ArdPayments.Entities;
using BTM.Domain.AssuranceTransactions;
using BTM.Domain.BillChargeTransactions;
using BTM.Domain.ChargingTransactions;
using BTM.Domain.ChequeWithrawTransactions;
using BTM.Domain.CommissionTransactions;
using BTM.Domain.CurrencyExchangeRequestAndGetResponseTransactions;
using BTM.Domain.CyberCardTransactions;
using BTM.Domain.DepositStateChangesTransactions;
using BTM.Domain.DepositUsageTransactions;
using BTM.Domain.InstallmentPaymentTransactions;
using BTM.Domain.IPGTransactions;
using BTM.Domain.IssueTransactions;
using BTM.Domain.PayaSatnaAsyncTransactions;
using BTM.Domain.PayaTransactions;
using BTM.Domain.PodIssueDocumentTransaction;
using BTM.Domain.SatnaB2BTransactions;
using BTM.Domain.SatnaB2CTransactions;
using BTM.Domain.SatnaTransactions;
using BTM.Domain.ScoreUsageTransactions;
using BTM.Domain.TransferCards;
using Newtonsoft.Json;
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
                Message = model.Message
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

    public class SatnaB2CReverseResult : DomainReverseTransaction
    {
        [JsonProperty("TransactionCode")]
        public string TransactionCode { get; set; }

        public static DomainReverseTransaction Set(SatnaB2CTransaction model)
        {
            if (model == null)
                return null;
            return new SatnaB2CReverseResult
            {
                TransactionDate = model.InsertDate,
                TransactionKind = model.TransactionType,
                TransactionCode = model.TransactionCode
            };
        }
    }

    public class SatnaB2BReverseResult : DomainReverseTransaction
    {
        [JsonProperty("TransactionCode")]
        public string TransactionCode { get; set; }

        public static DomainReverseTransaction Set(SatnaB2BTransaction model)
        {
            if (model == null)
                return null;
            return new SatnaB2BReverseResult
            {
                TransactionDate = model.InsertDate,
                TransactionKind = model.TransactionType,
                TransactionCode = model.TransactionCode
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

    public class PayaSatnaAsyncReverseResult : DomainReverseTransaction
    {
        [JsonProperty("EndToEndId")]
        public string EndToEndId { get; set; }
        [JsonProperty("TransactionId")]
        public string TransactionId { get; set; }

        public static DomainReverseTransaction Set(PayaSatnaAsyncTransaction model)
        {
            if (model == null)
                return null;
            return new PayaSatnaAsyncReverseResult
            {
                TransactionId = model.TransactionId,
                TransactionDate = model.InsertDate,
                TransactionKind = model.TransactionType,
                EndToEndId = model.EndToEndId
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

        public static IDomainReverseTransaction Set(TransferCardTransaction model, int status, string trackingNum)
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

        public static DomainReverseTransaction Set(SearchLoanFile model, DateTime transactionDate, TransactionKind transactionKind)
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

    public class FullBlockDepositReverseResult : DomainReverseTransaction
    {
        [JsonProperty("TransactionCode")]
        public string TransactionCode { get; set; }

        public static DomainReverseTransaction Set(DepositStateChangesTransaction model)
        {
            if (model == null)
                return null;

            return new FullBlockDepositReverseResult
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

    public class CommissionReverseResult : DomainReverseTransaction
    {
        [JsonProperty("DocumentNumbers")]
        public string[] DocumentNumbers { get; set; }

        public static DomainReverseTransaction Set(CommissionTransaction model)
        {
            if (model == null)
                return null;
            return new CommissionReverseResult
            {
                DocumentNumbers = model.DocumentNumber?.Split(","),
                TransactionKind = model.TransactionType,
                TransactionDate = model.InsertDate
            };
        }
    }

    public class InstalmentOfflineReverseResult : DomainReverseTransaction
    {
        [JsonProperty("TransactionCode")]
        public string TransactionCode { get; set; }

        public static DomainReverseTransaction Set(InstallmentPaymentTransaction model)
        {
            if (model == null)
                return null;
            return new InstalmentOfflineReverseResult
            {
                TransactionKind = model.TransactionType,
                TransactionDate = model.InsertDate,
                TransactionCode = model.TransactionCode
            };
        }
    }

    public class PodBlockAccountReverseResult : DomainReverseTransaction
    {
        [JsonProperty("TransactionCode")]
        public string TransactionCode { get; set; }

        public static DomainReverseTransaction Set(DepositStateChangesTransaction model)
        {
            if (model == null)
                return null;

            return new PodBlockAccountReverseResult
            {
                TransactionDate = model.InsertDate,
                TransactionCode = model.TransactionCode,
                TransactionKind = model.TransactionType,
            };
        }
    }

    public class PodUnblockCustomerAccountResult : DomainReverseTransaction
    {
        [JsonProperty("TransactionCode")]
        public string TransactionCode { get; set; }

        public static DomainReverseTransaction Set(DepositStateChangesTransaction model)
        {
            if (model == null)
                return null;

            return new PodUnblockCustomerAccountResult
            {
                TransactionDate = model.InsertDate,
                TransactionCode = model.TransactionCode,
                TransactionKind = model.TransactionType,
            };
        }
    }

    public class BillPaymentReverseResult : DomainReverseTransaction
    {
        [JsonProperty("Amount")]
        public decimal? Amount { get; set; }
    }

    public class ChargeCardPaymentReverseResult : DomainReverseTransaction
    {
        [JsonProperty("CardAmount")]
        public decimal? CardAmount { get; set; }
    }

    public class CashingChequeReverseResult : DomainReverseTransaction
    {
        [JsonProperty("IsSuccess")]
        public bool IsSuccess { get; set; }
        [JsonProperty("Message")]
        public string Message { get; set; }
        [JsonProperty("RsCode")]
        public int RsCode { get; set; }
    }

    public class OpeningLongTermDepositReverseResult : DomainReverseTransaction
    {
        [JsonProperty("IsSuccess")]
        public bool IsSuccess { get; set; }
        [JsonProperty("Message")]
        public string Message { get; set; }
        [JsonProperty("RsCode")]
        public int RsCode { get; set; }
    }

    public class ScoreUsageReverseResult : DomainReverseTransaction
    {
        [JsonProperty("TransactionCode")]
        public string TransactionCode { get; set; }

        public static DomainReverseTransaction Set(ScoreUsageTransaction model)
        {
            if (model == null)
                return null;

            return new ScoreUsageReverseResult
            {
                TransactionDate = model.InsertDate,
                TransactionCode = model.TransactionCode,
                TransactionKind = model.TransactionType
            };
        }
    }

    public class CurrencyExchangeRequestAndGetResponseReverseResult : DomainReverseTransaction
    {
        [JsonProperty("TransactionCode")]
        public string TransactionCode { get; set; }

        public static DomainReverseTransaction Set(CurrencyExchangeTransaction model)
        {
            if (model == null)
                return null;
            return new CurrencyExchangeRequestAndGetResponseReverseResult
            {
                TransactionCode = model.TransactionCode,
                TransactionDate = model.InsertDate,
                TransactionKind = model.TransactionType
            };
        }
    }

    public class PodIssueDocumentReverseResult : DomainReverseTransaction
    {
        [JsonProperty("TransactionCode")]
        public string TransactionCode { get; set; }

        [JsonProperty("TransactionCodeReversed")]
        public string TransactionCodeReversed { get; set; }

        public static DomainReverseTransaction Set(PodIssueDocumentTransaction model)
        {
            if (model == null)
                return null;

            return new PodIssueDocumentReverseResult
            {
                TransactionCode = model.TransactionNumber,
                TransactionDate = model.InsertDate,
                TransactionKind = model.TransactionType,
            };
        }
    }

    public class IpgReverseResult : DomainReverseTransaction
    {
        [JsonProperty("amount")]
        public decimal? amount { get; set; }

        [JsonProperty("trackingNumber")]
        public string trackingNumber { get; set; }

        public static IDomainReverseTransaction Set(IPGTransaction model, int status, string trackingNum)
        {
            if (model == null)
                return null;
            return new IpgReverseResult
            {
                amount = model.Amount,
                trackingNumber = trackingNum,
                TransactionDate = model.InsertDate,
                TransactionKind = model.TransactionType
            };
        }

    }

    public class BlockDepositWithoutAmountPhoenixReverseResult : DomainReverseTransaction
    {
        [JsonProperty("TransactionCode")]
        public string TransactionCode { get; set; }

        public static DomainReverseTransaction Set(DepositStateChangesTransaction model)
        {
            if (model == null)
                return null;

            return new BlockDepositWithoutAmountPhoenixReverseResult
            {
                TransactionDate = model.InsertDate,
                TransactionCode = model.TransactionCode,
                TransactionKind = model.TransactionType,
            };
        }
    }

    public class UnBlockDepositMortgageAmountPhoenixReverseResult : DomainReverseTransaction
    {
        [JsonProperty("TransactionCode")]
        public string TransactionCode { get; set; }

        public static DomainReverseTransaction Set(DepositStateChangesTransaction model)
        {
            if (model == null)
                return null;

            return new UnBlockDepositMortgageAmountPhoenixReverseResult
            {
                TransactionDate = model.InsertDate,
                TransactionCode = model.TransactionCode,
                TransactionKind = model.TransactionType,
            };
        }
    }

    public class BlockDepositAmountPhoenixReverseResult : DomainReverseTransaction
    {
        [JsonProperty("TransactionCode")]
        public string TransactionCode { get; set; }

        public static DomainReverseTransaction Set(DepositStateChangesTransaction model)
        {
            if (model == null)
                return null;

            return new BlockDepositAmountPhoenixReverseResult
            {
                TransactionDate = model.InsertDate,
                TransactionCode = model.TransactionCode,
                TransactionKind = model.TransactionType,
            };
        }
    }

    public class FullUnblockDepositWithoutAmountPhoenixReverseResult : DomainReverseTransaction
    {
        [JsonProperty("TransactionCode")]
        public string TransactionCode { get; set; }

        public static DomainReverseTransaction Set(DepositStateChangesTransaction model)
        {
            if (model == null)
                return null;

            return new FullUnblockDepositWithoutAmountPhoenixReverseResult
            {
                TransactionDate = model.InsertDate,
                TransactionCode = model.TransactionCode,
                TransactionKind = model.TransactionType,
            };
        }
    }

    public class ShopPurchaseWithFinancialReverseResult : DomainReverseTransaction
    {
        public string ClientGuid { get; set; }
        public string ReferenceNo { get; set; }
        public string TraceNo { get; set; }
        public string TransactionId { get; set; }


        public static DomainReverseTransaction Set(ShopPurchaseWithFinancialReverseResult model)
        {
            if (model == null)
                return null;

            return new ShopPurchaseWithFinancialReverseResult
            {
                ClientGuid = model.ClientGuid,
                ReferenceNo = model.ReferenceNo,
                TraceNo = model.TraceNo,
                TransactionId = model.TransactionId,
                TransactionDate = model.TransactionDate,
            };
        }
    }

    public class DepositUsageReverseResult : DomainReverseTransaction
    {
        [JsonProperty("TransactionCode")]
        public string TransactionCode { get; set; }

        public static DomainReverseTransaction Set(DepositUsageTransaction model)
        {
            if (model == null)
                return null;

            return new DepositUsageReverseResult
            {
                TransactionDate = model.InsertDate,
                TransactionCode = model.TransactionCode,
                TransactionKind = model.TransactionType
            };
        }
    }

    public class PodShaparakIssueDocumentReverseResult : DomainReverseTransaction
    {
        [JsonProperty("TransactionCode")]
        public string TransactionCode { get; set; }

        [JsonProperty("TransactionCodeReversed")]
        public string TransactionCodeReversed { get; set; }

        public static DomainReverseTransaction Set(PodIssueDocumentTransaction model)
        {
            if (model == null)
                return null;

            return new PodShaparakIssueDocumentReverseResult
            {
                TransactionCode = model.TransactionNumber,
                TransactionDate = model.InsertDate,
                TransactionKind = model.TransactionType,
            };
        }
    }

    public class CashInChequeInquiryResult : DomainReverseTransaction
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        public static DomainReverseTransaction Set(EsbResponse model)
        {
            if (model == null)
                return null;

            return new CashInChequeInquiryResult
            {
                IsSuccess = model.IsSuccess,
                Message = model.Message,
                RsCode = model.RsCode
            };
        }
    }

    public class CancelFullBlockDepositReverseResult : DomainReverseTransaction
    {
        [JsonProperty("TransactionCode")]
        public string TransactionCode { get; set; }

        public static CancelFullBlockDepositReverseResult Set(DepositStateChangesTransaction model)
        {
            if (model == null)
                return null;

            return new CancelFullBlockDepositReverseResult
            {
                TransactionDate = model.InsertDate,
                TransactionCode = model.TransactionCode,
                TransactionKind = model.TransactionType,
            };
        }
    }

    public class CompleteSettlementReverseResult : DomainReverseTransaction
    {
        [JsonProperty("ReferenceNumber")]
        public string ReferenceNumber { get; set; }
    }

    public class PodTransferMoneyReverseResult : DomainReverseTransaction
    {
        [JsonProperty("ReferenceNumber")]
        public string ReferenceNumber { get; set; }
    }

    public class CashOutChequeReverseResult : DomainReverseTransaction
    {
        [JsonProperty("ReferenceNumber")]
        public string ReferenceNumber { get; set; }
    }

    public class CashInChequeReverseResult : DomainReverseTransaction
    {
        [JsonProperty("ReferenceNumber")]
        public string ReferenceNumber { get; set; }
    }
    
    public class PayFacilityReverseResult : DomainReverseTransaction
    {
        [JsonProperty("ReferenceNumber")]
        public string ReferenceNumber { get; set; }
    }

    public class IssueInterestDocumentReverseResult : DomainReverseTransaction
    {
        [JsonProperty("ReferenceNumber")]
        public string ReferenceNumber { get; set; }
    }

    public class UnBlockCreditReverseResult : DomainReverseTransaction
    {
        [JsonProperty("ReferenceNumber")]
        public string ReferenceNumber { get; set; }
    }

    public class BlockCreditReverseResult : DomainReverseTransaction
    {
        [JsonProperty("ReferenceNumber")]
        public string ReferenceNumber { get; set; }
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
        public InquiryState InquiryState { get; set; } = InquiryState.Unknown;
    }

    public enum InquiryState
    {
        Unknown,
        Success,
        Failed,
    }
}