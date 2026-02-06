using Mediator.Shaparak.GetCardInformation.End.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Globalization;

namespace Mediator.Shaparak.GetCardInformation.End.Models.SubModels
{
    public class TransferCardTransactionResponse
    {
        public bool IsSuccess { get; set; }

        public long Amount { get; set; }

        public int DataKind { get; set; }

        public string MaskSourcePAN { get; set; }

        public string EncryptSourcePAN { get; set; }

        public string HashSourcePAN { get; set; }

        public string MaskDestinationPAN { get; set; }

        public string EncryptDestinationPAN { get; set; }

        public string HashDestinationPAN { get; set; }

        public string SecurityControl { get; set; }

        public string ClientIp { get; set; }

        public string MerchantId { get; set; }

        public string TermId { get; set; }

        public string TerminalType { get; set; }

        public string ShaparakTID { get; set; }//hub transactionId

        public string ApprovalCode { get; set; }

        public string CardHolderName { get; set; }

        public string AdditionalResponseData { get; set; }

        public string SecurityFactor { get; set; }

        public string Error { get; set; }

        public bool AutoVerify { get; set; }

        public bool IsShaparak { get; set; }

        public string CardId { get; set; }

        public int SeqNumber { get; set; }//hub stan

        public string ReferenceNumber { get; set; }//hub rrn

        public Nullable<DateTime> RegistrationDate { get; set; }

        public Nullable<DateTime> TransactionDate { get; set; }

        public string SpecialNumber { get; set; }// hub referenceNumber
        public new string TransactionId { get; set; }// hub referenceNumber

        public static List<TransferCardTransactionResponse> Set(TransferCardTransactionResponse redisData, Response response, DateTime cardInfoTrxDate)
        {
            if (redisData is null) return null;

            List<TransferCardTransactionResponse> transferCards = new()
            {
                new TransferCardTransactionResponse()
                {
                    IsSuccess = true,
                    Error=redisData.Error,
                    TermId=redisData.TermId,
                    CardId=redisData.CardId,
                    Amount = redisData.Amount,
                    SeqNumber = response.stan,
                    DataKind = redisData.DataKind,
                    ReferenceNumber = response.rrn,
                    AutoVerify=redisData.AutoVerify,
                    IsShaparak=redisData.IsShaparak,
                    MerchantId=redisData.MerchantId,
                    TerminalType=redisData.TerminalType,
                    HashSourcePAN=redisData.HashSourcePAN,
                    MaskSourcePAN=redisData.MaskSourcePAN,
                    ApprovalCode = redisData.ApprovalCode,
                    ShaparakTID=redisData.TransactionId,
                    SpecialNumber = redisData.ApprovalCode,
                    SecurityFactor=redisData.SecurityFactor,
                    CardHolderName = response.cardHolderName,
                    SecurityControl=redisData.SecurityControl,
                    EncryptSourcePAN=redisData.EncryptSourcePAN,
                    TransactionDate = cardInfoTrxDate,
                    RegistrationDate = redisData.RegistrationDate,
                    EncryptDestinationPAN=redisData.EncryptDestinationPAN,
                    MaskDestinationPAN=redisData.MaskDestinationPAN,
                    AdditionalResponseData=redisData.AdditionalResponseData,
                    HashDestinationPAN=redisData.HashDestinationPAN

                }
            };


            return transferCards;
        }        
    }
    
    public class SwitchResultData
    {
        public long? RefNumber { get; set; }

        public string TransDate { get; set; }

        public long? SeqNumber { get; set; }

        public string TransactionId { get; set; }

        public string UnqReferenceNumber { get; set; }

        public string Name { get; set; }

        public string ShivaCode { get; set; }
    }
}
