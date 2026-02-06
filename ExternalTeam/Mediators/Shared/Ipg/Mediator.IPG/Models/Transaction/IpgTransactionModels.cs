using System;
using Fanap.IPG.Common;
using IPG.CommonLibrary;
using Mediator.IPG.Helper;
using System.Globalization;
using System.Collections.Generic;
using IPG.Gateway.SwitchMessages;
using Microsoft.Extensions.Logging;
using Mediator.IPG.Models.InputModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.IPG.Models.InputModels.InstallmentPayment;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.IPG.Models.Transaction
{
    [Serializable]
    public partial class IpgTransaction : TransactionObject
    {
        public string TransactionId { get; set; }

        public string ReferenceNumber { get; set; }

        public DateTime? TransactionDate { get; set; }

        public TransactionKind TransactionType { get; set; }

        public bool IsSuccess { get; set; }

        public long? SeqCounter { get; set; }

        public decimal? Amount { get; set; }

        public int? RsCode { get; set; }

        public string Message { get; set; }

        public long? MTerminalType { get; set; }

        public string TermId { get; set; }

        public string MerchantCode { get; set; }

        public string UnqReferenceNumber { get; set; }

        public string MaskedCardNumber { get; set; }

        public string HashedCardNumber { get; set; }

        public string EncryptCardNumber { get; set; }

        public List<IPGCardInfoDetail> IPGCardInfoDetails { get; set; }

        public List<IPGTransferCardDetail> IPGTransferCardDetails { get; set; }

        public List<IPGBillPaymentDetail> IPGBillPaymentDetails { get; set; }

        public List<IPGInstallmentPaymentDetail> IPGInstallmentPaymentDetails { get; set; }

        public List<IPGGetBalanceDetail> IPGGetBalanceDetails { get; set; }

        public List<IPGGetAccountInformationDetail> IPGGetAccountInformationDetails { get; set; }
        public List<IPGGetStatementDetail> IPGGetStatementDetails { get; set; }

        public List<IPGTransferFromCardToAccountDetail> IPGTransferFromCardToAccountDetails { get; set; }

        public List<IPGChargeCardDetail> IPGChargeCardDetails { get; set; }

        public void Update(Result result)
        {
            if (result == null) return;

            UnqReferenceNumber = result?.ResultData?.UnqReferenceNumber;
            ReferenceNumber = result?.ResultData?.RefNumber.ToSafeString();
            SeqCounter = result?.ResultData?.SeqNumber;
            RsCode = result.RsCode;
            IsSuccess = result.IsSuccess;
            Message = result.Message;
        }

        public void UpdateIpgTrxInstallmentPayment(ResultInstallmentPayment result)
        {
            if (result == null) return;

            UnqReferenceNumber = result?.ResultData?.UnqReferenceNumber;
            ReferenceNumber = result?.ResultData?.ReferenceNumber.ToSafeString();
            RsCode = result.RsCode;
            IsSuccess = result.IsSuccess;
            Message = result.Message;
        }

        public void UpdateIpgTrxChargeCard(ResultChargeCard result)
        {
            if (result == null) return;

            UnqReferenceNumber = result?.ResultData?.UnqReferenceNumber;
            ReferenceNumber = result?.ResultData?.ReferenceNumber.ToSafeString();
            RsCode = result.RsCode;
            IsSuccess = result.IsSuccess;
            Message = result.Message;
        }

    }

    public partial class IpgTransaction
    {
        #region CardInfo

        public static IpgTransaction CreateCardInfo(CardInformationMessage outputRequest, InputRequestGetCardInfo inputRequest, ILogger logger, TransactionKind transactionKind, string TDESKey)
        {
            if (outputRequest == null) return null;

            var cardInfoDetails = new List<IPGCardInfoDetail>
            {
                IPGCardInfoDetail.Set(inputRequest, outputRequest, logger, transactionKind, TDESKey)
            };

            return new IpgTransaction
            {
                TransactionId = outputRequest.TransactionId,
                ReferenceNumber = outputRequest.ReferenceNumber,
                TransactionDate = Convert.ToDateTime(outputRequest.TransactionDate, DateTimeFormatInfo.InvariantInfo),
                SeqCounter = outputRequest.SeqCounter,
                MTerminalType = (long)inputRequest.Terminal,
                TermId = inputRequest.TerminalCode,
                MerchantCode = inputRequest.MerchantCode,
                EncryptCardNumber = Cryptography.EncryptTDES(inputRequest.SourceCardNumber, TDESKey),
                HashedCardNumber = CommonHelpers.HashSha256(inputRequest.SourceCardNumber, logger),
                MaskedCardNumber = CommonHelpers.MaskCardNumber(inputRequest.SourceCardNumber),
                TransactionType = transactionKind,
                IPGCardInfoDetails = cardInfoDetails
            };
        }

        public void UpdateCardInfo(Result result)
        {
            if (result == null) return;

            Update(result);

            foreach (var item in IPGCardInfoDetails)
            {
                item.IsSuccess = result.IsSuccess;
                item.RsCode = result.RsCode;
                item.Message = result.Message;
            }
        }

        #endregion
    }

    public partial class IpgTransaction
    {
        #region CardTransfer

        public static IpgTransaction CreateCardTransfer(PayOrderMessage outputRequest, InputRequestTransferCardToCard inputRequest, ILogger logger, TransactionKind transactionKind, string TDESKey)
        {
            if (outputRequest == null) return null;

            var transferCardDetails = new List<IPGTransferCardDetail>
            {
                IPGTransferCardDetail.Set(inputRequest, outputRequest, logger, transactionKind,TransferKind.TransferToCard, TDESKey)
            };

            return new IpgTransaction
            {
                RsCode = 0,
                TransactionId = outputRequest.TransactionId,
                ReferenceNumber = outputRequest.ReferenceNumber,
                TransactionDate = Convert.ToDateTime(outputRequest.TransactionDate, DateTimeFormatInfo.InvariantInfo),
                SeqCounter = outputRequest.SeqCounter,
                Amount = inputRequest.Amount,
                MTerminalType = (long)inputRequest.Terminal,
                TermId = outputRequest.TerminalCode,
                MerchantCode = outputRequest.MerchantCode,
                EncryptCardNumber = Cryptography.EncryptTDES(inputRequest.SourceCardNumber, TDESKey),
                HashedCardNumber = CommonHelpers.HashSha256(inputRequest.SourceCardNumber, logger),
                MaskedCardNumber = CommonHelpers.MaskCardNumber(inputRequest.SourceCardNumber),
                TransactionType = transactionKind,
                IPGTransferCardDetails = transferCardDetails
            };
        }

        public void UpdateTransferCard(Result result)
        {
            if (result == null) return;

            Update(result);

            foreach (var item in IPGTransferCardDetails)
            {
                item.IsSuccess = result.IsSuccess;
                item.RsCode = result.RsCode;
                item.Message = result.Message;
            }
        }

        #endregion      
    }

    public partial class IpgTransaction
    {
        #region InstallmentPaymentConfirmation

        public static IpgTransaction CreateInstallmentPayment(InstallmentPaymentConfirmationMessage outputRequest, InputRequestInstallmentPaymentConfirmation inputRequest, ILogger logger, TransactionKind transactionKind, string TDESKey)
        {
            if (outputRequest is null || inputRequest is null)
                return null;

            var ipgInstallmentPaymentDetails = new List<IPGInstallmentPaymentDetail>
            {
                IPGInstallmentPaymentDetail.Set(inputRequest, outputRequest, logger, transactionKind, TDESKey)
            };

            return new IpgTransaction
            {
                TransactionId = outputRequest.TransactionId,
                TransactionDate = Convert.ToDateTime(outputRequest.TransactionDate, DateTimeFormatInfo.InvariantInfo),
                ReferenceNumber = outputRequest.ReferenceNumber,
                SeqCounter = outputRequest.SeqCounter,
                MTerminalType = (long)inputRequest.Terminal,
                Amount = inputRequest.Amount,
                //TODO:in 2ta tooye mediator daran check mishan k age tooye voroodi boodan az voroodi bekhoone vagarna default set beshe
                TermId = outputRequest.TerminalCode,
                MerchantCode = outputRequest.MerchantCode,
                EncryptCardNumber = Cryptography.EncryptTDES(inputRequest.CardNumber, TDESKey),
                HashedCardNumber = CommonHelpers.HashSha256(inputRequest.CardNumber, logger),
                MaskedCardNumber = CommonHelpers.MaskCardNumber(inputRequest.CardNumber),
                TransactionType = transactionKind,
                IPGInstallmentPaymentDetails = ipgInstallmentPaymentDetails,
                RsCode = 0
            };
        }

        public void UpdateInstallmentPayment(ResultInstallmentPayment result, InstallmentCheckAccountRM response)
        {
            if (result == null) return;

            UpdateIpgTrxInstallmentPayment(result);

            foreach (var item in IPGInstallmentPaymentDetails)
            {
                item.Message = response.Message;
                item.RsCode = result.RsCode;
                item.IsSuccess = result.IsSuccess;
                item.DestCardHolderName = result.ResultData.DestCardHolderName;
                item.DestCardHolderFamily = result.ResultData.DestCardHolderFamily;
                item.ShivaCode = result.ResultData.ShivaCode;
                item.RemainingAmount = result.ResultData.RemainingAmount;
                item.Result = response.Result;
                item.UnqReferenceNumber = result.ResultData.UnqReferenceNumber;
            }
        }

        #endregion
    }

    public partial class IpgTransaction
    {
        #region InstallmentPayment

        public static IpgTransaction Create(InstallmentPaymentMessage outputRequest, InputRequestInstallmentPayment inputRequest, ILogger logger, TransactionKind transactionKind, string TDESKey)
        {
            if (outputRequest is null)
                return null;

            var installmentPaymentDetails = new List<IPGInstallmentPaymentDetail>
            {
                IPGInstallmentPaymentDetail.Create(inputRequest, outputRequest, logger, transactionKind, TDESKey)
            };

            return new IpgTransaction
            {
                RsCode = 0,
                TransactionId = outputRequest.TransactionId,
                TransactionDate = Convert.ToDateTime(outputRequest.TransactionDate, DateTimeFormatInfo.InvariantInfo),
                ReferenceNumber = outputRequest.ReferenceNumber,
                SeqCounter = outputRequest.SeqCounter,
                MTerminalType = (long)inputRequest.Terminal,
                Amount = inputRequest.Amount,
                TermId = outputRequest.TerminalCode,
                MerchantCode = outputRequest.MerchantCode,
                EncryptCardNumber = Cryptography.EncryptTDES(inputRequest.CardNumber, TDESKey),
                HashedCardNumber = CommonHelpers.HashSha256(inputRequest.CardNumber, logger),
                MaskedCardNumber = CommonHelpers.MaskCardNumber(inputRequest.CardNumber),
                TransactionType = transactionKind,
                IPGInstallmentPaymentDetails = installmentPaymentDetails
            };
        }

        public void UpdateInstallmentPayment(ResultInstallmentPayment result, InstallmentRM response)
        {
            if (result is null || response is null)
                return;

            UpdateIpgTrxInstallmentPayment(result);

            foreach (var item in IPGInstallmentPaymentDetails)
            {
                item.Message = response.Message;
                item.RsCode = result.RsCode;
                item.IsSuccess = result.IsSuccess;
                item.DestCardHolderName = result.ResultData.DestCardHolderName;
                item.DestCardHolderFamily = result.ResultData.DestCardHolderFamily;
                item.ShivaCode = result.ResultData.ShivaCode;
                item.RemainingAmount = result.ResultData.RemainingAmount;
                item.Result = response.Result;
                item.UnqReferenceNumber = result.ResultData.UnqReferenceNumber;
            }
        }

        #endregion
    }

    public partial class IpgTransaction
    {
        #region Reverse

        public static IpgTransaction CreateReverse(InputRequestReverse inputRequest, ReverseMessage outputRequest, ILogger logger, TransactionKind transactionKind, string TDESKey)
        {
            if (outputRequest is null) return null;

            return new IpgTransaction
            {
                ReferenceNumber = outputRequest.ReferenceNumber,
                TransactionDate = Convert.ToDateTime(outputRequest.TransactionDate, DateTimeFormatInfo.InvariantInfo),
                SeqCounter = outputRequest.SeqCounter,
                TermId = outputRequest.TerminalCode,
                MerchantCode = outputRequest.MerchantCode,
                MTerminalType = (long?)outputRequest.ModernTerminalType,
                TransactionId = inputRequest.TransactionId,
                TransactionType = transactionKind,
                RsCode = 0,
                //--------------------
                Amount = inputRequest.Amount,
                EncryptCardNumber = Cryptography.EncryptTDES(inputRequest.CardNumber, TDESKey),
                HashedCardNumber = CommonHelpers.HashSha256(inputRequest.CardNumber, logger),
                MaskedCardNumber = CommonHelpers.MaskCardNumber(inputRequest.CardNumber),
            };
        }

        public void UpdateReverse(Result result)
        {
            if (result == null) return;

            Update(result);
        }

        #endregion
    }

    public partial class IpgTransaction
    {
        #region GetBalance

        public static IpgTransaction CreateGetbalance(InputRequestGetBalance inputRequest, GetBalanceMessage outputRequest, ILogger logger, TransactionKind transactionKind, string TDESKey)
        {
            if (outputRequest is null || inputRequest is null)
                return null;

            var iPGGetBalanceDetails = new List<IPGGetBalanceDetail>
            {
                IPGGetBalanceDetail.Set(inputRequest,outputRequest,logger,transactionKind,TDESKey)
            };

            return new IpgTransaction
            {
                TransactionId = inputRequest.TransactionId,
                TransactionDate = Convert.ToDateTime(outputRequest.TransactionDate, DateTimeFormatInfo.InvariantInfo),
                ReferenceNumber = outputRequest.ReferenceNumber,
                SeqCounter = outputRequest.SeqCounter,
                MTerminalType = (long)inputRequest.Terminal,
                Amount = inputRequest.Amount,
                TermId = outputRequest.TerminalCode,
                MerchantCode = outputRequest.MerchantCode,
                EncryptCardNumber = Cryptography.EncryptTDES(inputRequest.CardNumber, TDESKey),
                HashedCardNumber = CommonHelpers.HashSha256(inputRequest.CardNumber, logger),
                MaskedCardNumber = CommonHelpers.MaskCardNumber(inputRequest.CardNumber),
                TransactionType = transactionKind,
                IPGGetBalanceDetails = iPGGetBalanceDetails,
                RsCode = 0
            };

        }

        public void UpdateGetBalance(ResultGetBalance result, GetBalanceRM response)
        {
            if (result is null) return;

            Update(result);

            foreach (var item in IPGGetBalanceDetails)
            {
                item.Message = response.Message;
                item.RsCode = result.RsCode;
                item.IsSuccess = result.IsSuccess;
                item.ShivaCode = result.ResultData.ShivaCode;
                item.Result = response.Result;
                item.UnqReferenceNumber = result.ResultData.UnqReferenceNumber;
            }
        }
        #endregion
    }

    public partial class IpgTransaction
    {
        #region CardCharge

        public static IpgTransaction CreateChargeCard(ChargeCardMessage outputRequest, InputRequestChargeCard inputRequest, ILogger logger, TransactionKind transactionKind, string TDESKey)
        {
            if (outputRequest is null || inputRequest is null)
                return null;

            var ipgChargeCardDetails = new List<IPGChargeCardDetail>
            {
                IPGChargeCardDetail.Set(inputRequest, outputRequest, logger, transactionKind, TDESKey)
            };

            return new IpgTransaction
            {
                TransactionId = outputRequest.TransactionId,
                TransactionDate = Convert.ToDateTime(outputRequest.TransactionDate, DateTimeFormatInfo.InvariantInfo),
                ReferenceNumber = outputRequest.ReferenceNumber,
                SeqCounter = outputRequest.SeqCounter,
                MTerminalType = (long)inputRequest.Terminal,
                Amount = inputRequest.Amount,
                TermId = outputRequest.TerminalCode,
                MerchantCode = outputRequest.MerchantCode,
                EncryptCardNumber = Cryptography.EncryptTDES(inputRequest.CardNumber, TDESKey),
                HashedCardNumber = CommonHelpers.HashSha256(inputRequest.CardNumber, logger),
                MaskedCardNumber = CommonHelpers.MaskCardNumber(inputRequest.CardNumber),
                TransactionType = transactionKind,
                IPGChargeCardDetails = ipgChargeCardDetails,
                RsCode = 0
            };
        }

        public void UpdateChargeCard(ResultChargeCard result, ChargeCardRM response)
        {
            if (result == null) return;

            UpdateIpgTrxChargeCard(result);

            foreach (var item in IPGChargeCardDetails)
            {
                item.Message = response.Message;
                item.RsCode = result.RsCode;
                item.IsSuccess = result.IsSuccess;
                item.Result = response.Result;
                item.UnqReferenceNumber = result?.ResultData?.UnqReferenceNumber;
                item.CardPin = result?.ResultData?.CardPin;
                item.CardSerial = result?.ResultData?.CardSerial;
                item.CardRealAmount = result?.ResultData?.CardRealAmount;
            }
        }

        #endregion
    }

    public partial class IpgTransaction
    {
        #region BillPayment

        public static IpgTransaction Create(BillPaymentMessage outputRequest, InputRequestBillPayment inputRequest, ILogger logger, TransactionKind transactionKind, string TDESKey)
        {
            if (outputRequest is null)
                return null;

            var billPaymentDetails = new List<IPGBillPaymentDetail>
            {
                IPGBillPaymentDetail.Create(inputRequest, outputRequest, logger, transactionKind, TDESKey)
            };

            return new IpgTransaction
            {
                RsCode = 0,
                TransactionId = outputRequest.TransactionId,
                TransactionDate = Convert.ToDateTime(outputRequest.TransactionDate, DateTimeFormatInfo.InvariantInfo),
                ReferenceNumber = outputRequest.ReferenceNumber,
                SeqCounter = outputRequest.SeqCounter,
                MTerminalType = (long)inputRequest.Terminal,
                Amount = inputRequest.Amount,
                TermId = outputRequest.TerminalCode,
                MerchantCode = outputRequest.MerchantCode,
                EncryptCardNumber = Cryptography.EncryptTDES(inputRequest.CardNumber, TDESKey),
                HashedCardNumber = CommonHelpers.HashSha256(inputRequest.CardNumber, logger),
                MaskedCardNumber = CommonHelpers.MaskCardNumber(inputRequest.CardNumber),
                TransactionType = transactionKind,
                IPGBillPaymentDetails = billPaymentDetails
            };
        }

        public void UpdateBillPayment(ResultBillPayment result, BillPaymentRM response)
        {
            if (result is null || response is null)
                return;

            Update(result);

            foreach (var item in IPGBillPaymentDetails)
            {
                item.ShivaCode = result.ResultData?.ShivaCode;
                item.Result = response.Result;
                item.IsSuccess = result.IsSuccess;
                item.RsCode = result.RsCode;
                item.Message = result.Message;
            }
        }

        #endregion
    }

    public partial class IpgTransaction
    {
        #region GetAccountInformation

        public static IpgTransaction CreateGetAccountInformation(InputRequestGetAccountInformation inputRequest, AccountInformationMessage outputRequest, ILogger logger, TransactionKind transactionKind, string TDESKey)
        {
            if (outputRequest is null || inputRequest is null) return null;

            var iPGGetAccountInformationDetails = new List<IPGGetAccountInformationDetail>
            {
                IPGGetAccountInformationDetail.Set(inputRequest,outputRequest,logger,transactionKind,TDESKey)
            };

            return new IpgTransaction
            {
                TransactionId = inputRequest.TransactionId,
                TransactionDate = Convert.ToDateTime(outputRequest.TransactionDate, DateTimeFormatInfo.InvariantInfo),
                ReferenceNumber = outputRequest.ReferenceNumber,
                SeqCounter = outputRequest.SeqCounter,
                MTerminalType = (long)inputRequest.Terminal,
                Amount = inputRequest.Amount,
                TermId = outputRequest.TerminalCode,
                MerchantCode = outputRequest.MerchantCode,
                EncryptCardNumber = Cryptography.EncryptTDES(inputRequest.CardNumber, TDESKey),
                HashedCardNumber = CommonHelpers.HashSha256(inputRequest.CardNumber, logger),
                MaskedCardNumber = CommonHelpers.MaskCardNumber(inputRequest.CardNumber),
                TransactionType = transactionKind,
                IPGGetAccountInformationDetails = iPGGetAccountInformationDetails,
                RsCode = 0
            };
        }

        public void UpdateGetAccountInformation(ResultGetAccountInformation result, AccountInformationRM response)
        {
            if (result is null) return;

            Update(result);

            foreach (var item in IPGGetAccountInformationDetails)
            {
                item.Message = response.Message;
                item.RsCode = result.RsCode;
                item.IsSuccess = result.IsSuccess;
                item.ShivaCode = result.ResultData.ShivaCode;
                item.Result = response.Result;
                item.UnqReferenceNumber = result.ResultData.UnqReferenceNumber;
            }
        }
        #endregion
    }

    public partial class IpgTransaction
    {
        #region TransferFromCardToAccount

        public static IpgTransaction Create(TransferToAccountMessage outputRequest, InputRequestTransferFromCardToAccount inputRequest, ILogger logger, TransactionKind transactionKind, string TDESKey)
        {
            if (outputRequest is null)
                return null;

            var transferFromCardToAccountDetails = new List<IPGTransferFromCardToAccountDetail>
            {
                IPGTransferFromCardToAccountDetail.Create(inputRequest, outputRequest, logger, transactionKind, TDESKey)
            };

            return new IpgTransaction
            {
                RsCode = 0,
                TransactionId = outputRequest.TransactionId,
                TransactionDate = Convert.ToDateTime(outputRequest.TransactionDate, DateTimeFormatInfo.InvariantInfo),
                ReferenceNumber = outputRequest.ReferenceNumber,
                SeqCounter = outputRequest.SeqCounter,
                MTerminalType = (long)inputRequest.Terminal,
                Amount = inputRequest.Amount,
                TermId = outputRequest.TerminalCode,
                MerchantCode = outputRequest.MerchantCode,
                EncryptCardNumber = Cryptography.EncryptTDES(inputRequest.CardNumber, TDESKey),
                HashedCardNumber = CommonHelpers.HashSha256(inputRequest.CardNumber, logger),
                MaskedCardNumber = CommonHelpers.MaskCardNumber(inputRequest.CardNumber),
                TransactionType = transactionKind,
                IPGTransferFromCardToAccountDetails = transferFromCardToAccountDetails
            };
        }

        public void UpdateTransferFromCardToAccount(ResultTransferFromCardToAccount result, TransferToAccountRM response)
        {
            if (result is null || response is null)
                return;

            foreach (var item in IPGTransferFromCardToAccountDetails)
            {
                item.Message = response.Message;
                item.RsCode = result.RsCode;
                item.IsSuccess = result.IsSuccess;
                item.ShivaCode = result.ResultData?.ShivaCode;
                item.Result = response.Result;
                item.ReferenceNumber = result.ResultData?.RefNumber.ToSafeString();
                item.UnqReferenceNumber = result.ResultData?.UnqReferenceNumber;
            }
        }

        #endregion
    }

    public partial class IpgTransaction
    {
        #region GetStatement
        public static IpgTransaction CreateGetStatement(InputRequestGetStatement inputRequest, GetStatementMessage outputRequest, ILogger logger, TransactionKind transactionKind, string TDESKey)
        {
            if (outputRequest is null || inputRequest is null)
                return null;

            var iPGGetStatementDetails = new List<IPGGetStatementDetail>
            {
                IPGGetStatementDetail.Set(inputRequest,outputRequest,logger,transactionKind,TDESKey)
            };

            return new IpgTransaction
            {
                TransactionId = inputRequest.TransactionId,
                TransactionDate = Convert.ToDateTime(outputRequest.TransactionDate, DateTimeFormatInfo.InvariantInfo),
                ReferenceNumber = outputRequest.ReferenceNumber,
                SeqCounter = outputRequest.SeqCounter,
                MTerminalType = (long)inputRequest.Terminal,
                Amount = 0,
                TermId = outputRequest.TerminalCode,
                MerchantCode = outputRequest.MerchantCode,
                EncryptCardNumber = Cryptography.EncryptTDES(inputRequest.CardNumber, TDESKey),
                HashedCardNumber = CommonHelpers.HashSha256(inputRequest.CardNumber, logger),
                MaskedCardNumber = CommonHelpers.MaskCardNumber(inputRequest.CardNumber),
                TransactionType = transactionKind,
                IPGGetStatementDetails = iPGGetStatementDetails,
                RsCode = 0
            };

        }

        public void UpdateGetStatement(ResultGetStatement result, GetStatementRM response)
        {
            if (result is null || response is null) return;

            foreach (var item in IPGGetStatementDetails)
            {
                item.Message = response.Message;
                item.RsCode = result.RsCode;
                item.IsSuccess = result.IsSuccess;
                item.ShivaCode = result.ResultData?.ShivaCode;
                item.Result = response.Result;
                item.UnqReferenceNumber = result.ResultData?.UnqReferenceNumber;
            }
        }
        #endregion
    }
}