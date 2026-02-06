using IPG.CommonLibrary.InfoObject;
using IPG.Gateway.SwitchMessages;
using Mediator.IPG.Gateway.SwitchMessages;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.IPG.Models.SubModels
{
    public class BaseResultData
    {
        public long? RefNumber { get; set; }

        public string TransDate { get; set; }

        public long? SeqNumber { get; set; }

        public string TransactionId { get; set; }

        public string UnqReferenceNumber { get; set; }

        public static BaseResultData Set(RequestMessage outputRequest, ReturnMessage response)
        {
            if (response == null) return null;

            return new BaseResultData
            {
                TransactionId = outputRequest.TransactionId,
                RefNumber = outputRequest.ReferenceNumber.ToSafeLong(),
                SeqNumber = outputRequest.SeqCounter,
                TransDate = outputRequest.TransactionDate,
                UnqReferenceNumber = response.UnqReferenceNumber
            };
        }
    }

    public class ResultDataGetCardInfo : BaseResultData
    {
        public string Name { get; set; }

        public string ShivaCode { get; set; }

        public static BaseResultData Set(RequestMessage outputRequest, CardInformationRM response)
        {
            if (response == null) return null;

            return new ResultDataGetCardInfo
            {
                TransactionId = outputRequest.TransactionId,
                Name = response.Name,
                RefNumber = outputRequest.ReferenceNumber.ToSafeLong(),
                SeqNumber = outputRequest.SeqCounter,
                TransDate = outputRequest.TransactionDate,
                UnqReferenceNumber = response.UnqReferenceNumber,
                ShivaCode = response.ShivaCode,
            };
        }
    }

    public class ResultDataCardTransfer : BaseResultData
    {
        public string ShivaCode { get; set; }

        public static BaseResultData Set(RequestMessage outputRequest, PayOrderRM response)
        {
            if (response == null) return null;

            return new ResultDataCardTransfer
            {
                TransactionId = outputRequest.TransactionId,
                RefNumber = outputRequest.ReferenceNumber.ToSafeLong(),
                SeqNumber = outputRequest.SeqCounter,
                TransDate = outputRequest.TransactionDate,
                UnqReferenceNumber = response.UnqReferenceNumber,
                ShivaCode = response.ShivaCode
            };
        }
    }

    public class ResultDataReverse : BaseResultData { }

    public class ResultDataInstallmentPayment
    {
        public string TransactionId { get; set; }

        public string UnqReferenceNumber { get; set; }

        public long ReferenceNumber { get; set; }

        public string TransactionDate { get; set; }

        public string InstallationNumber { get; set; }

        public string DestCardHolderName { get; set; }

        public string DestCardHolderFamily { get; set; }

        public string RemainingAmount { get; set; }

        public string ShivaCode { get; set; }

        public static ResultDataInstallmentPayment Set(InstallmentPaymentConfirmationMessage outputRequest, InstallmentCheckAccountRM response)
        {
            if (response is null) return null;

            return new ResultDataInstallmentPayment
            {
                TransactionId = outputRequest.TransactionId,
                ReferenceNumber = outputRequest.ReferenceNumber.ToSafeLong(),
                UnqReferenceNumber = response.UnqReferenceNumber,
                TransactionDate = outputRequest.TransactionDate,
                InstallationNumber = outputRequest.InstallationNumber,
                DestCardHolderName = response.DestCardHolderName,
                DestCardHolderFamily = response.DestCardHolderFamily,
                RemainingAmount = response.RemainingAmount,
                ShivaCode = response.ShivaCode
            };
        }

        public static ResultDataInstallmentPayment Set(InstallmentPaymentMessage outputRequest, InstallmentRM response)
        {
            if (response is null)
                return null;
            return new ResultDataInstallmentPayment
            {
                TransactionId = outputRequest.TransactionId,
                ReferenceNumber = outputRequest.ReferenceNumber.ToSafeLong(),
                TransactionDate = outputRequest.TransactionDate,
                UnqReferenceNumber = response.UnqReferenceNumber,
                ShivaCode = response.ShivaCode,
                DestCardHolderFamily = response.DestCardHolderFamily,
                DestCardHolderName = response.DestCardHolderName,
                InstallationNumber = response.InstallationNumber,
                RemainingAmount = response.RemainingAmount
            };
        }
    }

    public class ResultDataChargeCard
    {
        public string TransactionId { get; set; }

        public string UnqReferenceNumber { get; set; }

        public long? ReferenceNumber { get; set; }

        public long? SeqNumber { get; set; }

        public string TransactionDate { get; set; }

        public string ShivaCode { get; set; }

        public string CardPin { get; set; }

        public string CardSerial { get; set; }

        public decimal? CardRealAmount { get; set; }

        public int? CardAmount { get; set; }

        public static ResultDataChargeCard Set(ChargeCardMessage outputRequest, ChargeCardRM response)
        {
            if (response is null || outputRequest is null) 
                return null;

            return new ResultDataChargeCard
            {
                TransactionId = outputRequest.TransactionId,
                ReferenceNumber = outputRequest.ReferenceNumber.ToSafeLong(),
                UnqReferenceNumber = response.UnqReferenceNumber,
                TransactionDate = outputRequest.TransactionDate,
                SeqNumber=outputRequest.SeqCounter,
                ShivaCode = response.ShivaCode,
                CardPin = response.Card?.CardPin,
                CardSerial = response.Card?.CardSerial,
                CardRealAmount = response.Card?.CardRealAmount,
                CardAmount = response.Card?.CardAmount
            };
        }
    }

    public class ResultDataPinCardAuthenticate
    {
        public string UnqReferenceNumber { get; set; }

        public string ReferenceNumber { get; set; }

        public string TransactionDate { get; set; }

        public static ResultDataPinCardAuthenticate Create(CardAuthenticateRM response)
        {
            if (response is null)
                return null;

            return new ResultDataPinCardAuthenticate
            {
                ReferenceNumber = response.ReferenceNumber.ToSafeString(),
                UnqReferenceNumber = response.UnqReferenceNumber,
                TransactionDate = response.TransactionDate
            };
        }
    }

    public class ResultDataGetBalance : BaseResultData
    {
        public string ShivaCode { get; set; }

        public List<Account> AccountList { get; set; }

        public static ResultDataGetBalance Set(GetBalanceMessage outputRequest, GetBalanceRM response)
        {
            if (response is null)
                return null;

            return new ResultDataGetBalance
            {
                TransactionId = outputRequest.TransactionId,
                TransDate = outputRequest.TransactionDate,
                SeqNumber = outputRequest.SeqCounter,
                RefNumber = outputRequest.ReferenceNumber.ToSafeLong(),
                AccountList = response.Accounts,
                UnqReferenceNumber = response.UnqReferenceNumber,
                ShivaCode = response.ShivaCode
            };
        }
    }

    public class ResultDataGetAccountInformation : BaseResultData
    {
        public string ShivaCode { get; set; }

        public string Name { get; set; }

        public static ResultDataGetAccountInformation Set(AccountInformationMessage outputRequest, AccountInformationRM response)
        {
            if (response is null)
                return null;

            return new ResultDataGetAccountInformation
            {
                UnqReferenceNumber = response.UnqReferenceNumber,
                RefNumber = outputRequest.ReferenceNumber.ToSafeLong(),
                TransactionId = outputRequest.TransactionId,
                TransDate = outputRequest.TransactionDate,
                SeqNumber = outputRequest.SeqCounter,
                ShivaCode = response.ShivaCode,
                Name = response.Name
            };
        }
    }

    public class ResultDataTransferFromCardToAccount : BaseResultData
    {
        public string ShivaCode { get; set; }

        public static ResultDataTransferFromCardToAccount Set(TransferToAccountMessage outputRequest, TransferToAccountRM response)
        {
            if (response is null || outputRequest is null)
                return null;

            return new ResultDataTransferFromCardToAccount
            {
                TransactionId = outputRequest.TransactionId,
                RefNumber = outputRequest.ReferenceNumber.ToSafeLong(),
                UnqReferenceNumber = response.UnqReferenceNumber,
                TransDate = outputRequest.TransactionDate,
                ShivaCode = response.ShivaCode,
                SeqNumber = outputRequest.SeqCounter
            };
        }
    }

    public class ResultDataGetStatement : BaseResultData
    {
        public string ShivaCode { get; set; }
        public List<ResultStatement> Statements { get; set; }
        public static ResultDataGetStatement Set(GetStatementMessage outputRequest, GetStatementRM response)
        {
            if (response is null)
                return null;
            return new ResultDataGetStatement
            {
                UnqReferenceNumber = response.UnqReferenceNumber,
                TransactionId = outputRequest.TransactionId,
                TransDate = outputRequest.TransactionDate,
                SeqNumber = outputRequest.SeqCounter,
                RefNumber = outputRequest.ReferenceNumber.ToSafeLong(),
                ShivaCode = response.ShivaCode,
                Statements = response.Statements != null && response.Statements.Count > 0 ? response.Statements.Select(ResultStatement.Set).ToList() : null
            };
        }
    }

    public class ResultDataBillPayment : BaseResultData
    {
        public string ShivaCode { get; set; }

        public static ResultDataBillPayment Set(BillPaymentMessage outputRequest, BillPaymentRM response)
        {
            if (response is null)
                return null;

            return new ResultDataBillPayment
            {
                TransactionId = outputRequest.TransactionId,
                RefNumber = outputRequest.ReferenceNumber.ToSafeLong(),
                UnqReferenceNumber = response.UnqReferenceNumber,
                TransDate = outputRequest.TransactionDate,
                ShivaCode = response.ShivaCode,
                SeqNumber = outputRequest.SeqCounter
            };
        }
    }

    public class ResultDataCardAuthenticate : BaseResultData
    {        
        public static ResultDataCardAuthenticate Create(RequestMessage outputRequest, CardAuthenticateRM response)
        {
            if (response is null)
                return null;

            return new ResultDataCardAuthenticate
            {
                RefNumber = response.ReferenceNumber,
                SeqNumber = outputRequest.SeqCounter,
                TransDate = response.TransactionDate
            };
        }
    }
}
