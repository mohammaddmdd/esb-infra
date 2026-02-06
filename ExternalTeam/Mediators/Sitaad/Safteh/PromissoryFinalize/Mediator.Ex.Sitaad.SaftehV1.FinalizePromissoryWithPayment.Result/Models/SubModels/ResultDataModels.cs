using Mediator.Ex.Sitaad.SaftehV1.FinalizePromissoryWithPayment.Result.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Sitaad.SaftehV1.FinalizePromissoryWithPayment.Result.Models.SubModels
{
    public interface IResultData { }

    public class ResultData
    {
        public string TransactionId { get; set; }

        public string TransactionDate { get; set; }

        public string TransactionCode { get; set; }

        public long? Amount { get; set; }

        public string RecieverName { get; set; }

        public string RecieverLastName { get; set; }

        public string DestinationDepNum { get; set; }

        public string UserReferenceNumber { get; set; }

        public string RequestId { get; set; }

        public long? PaymentId { get; set; }

        public string PromissoryId { get; set; }

        public string MultiSignedPdf { get; set; }
    }

    public class ResultDataV1 : ResultData, IResultData
    {
        public static ResultDataV1 Set(PromissoryPublishFinalizeInputRequest saftehInputRequest, TransferSatnaRequestInputRequest transferSatnaRequestInputRequest)
        {
            if (saftehInputRequest is null && transferSatnaRequestInputRequest is null)
                return null;

            return new ResultDataV1()
            {
                TransactionId = transferSatnaRequestInputRequest?.TransactionId,
                TransactionDate = transferSatnaRequestInputRequest?.TransactionDate,
                TransactionCode = transferSatnaRequestInputRequest?.TransactionCode,
                Amount = transferSatnaRequestInputRequest?.Amount,
                RecieverName = transferSatnaRequestInputRequest?.RecieverName,
                RecieverLastName = transferSatnaRequestInputRequest?.RecieverLastName,
                DestinationDepNum = transferSatnaRequestInputRequest?.DestinationDepNum,
                UserReferenceNumber = transferSatnaRequestInputRequest?.UserReferenceNumber,
                RequestId = saftehInputRequest?.ResultData?.RequestId,
                PaymentId = saftehInputRequest?.ResultData?.PaymentId.ToSafeLong(),
                PromissoryId = saftehInputRequest?.ResultData?.PromissoryId,
                MultiSignedPdf = saftehInputRequest?.ResultData?.MultiSignedPdf
            };
        }
    }

    public class ResultDataV2 : ResultData, IResultData
    {
        public string UnSignedPdf { get; set; }

        public static ResultDataV2 Set(PromissoryPublishFinalizeInputRequest saftehInputRequest, TransferSatnaRequestInputRequest transferSatnaRequestInputRequest)
        {
            if (saftehInputRequest is null && transferSatnaRequestInputRequest is null)
                return null;

            return new ResultDataV2()
            {
                TransactionId = transferSatnaRequestInputRequest?.TransactionId,
                TransactionDate = transferSatnaRequestInputRequest?.TransactionDate,
                TransactionCode = transferSatnaRequestInputRequest?.TransactionCode,
                Amount = transferSatnaRequestInputRequest?.Amount,
                RecieverName = transferSatnaRequestInputRequest?.RecieverName,
                RecieverLastName = transferSatnaRequestInputRequest?.RecieverLastName,
                DestinationDepNum = transferSatnaRequestInputRequest?.DestinationDepNum,
                UserReferenceNumber = transferSatnaRequestInputRequest?.UserReferenceNumber,
                RequestId = saftehInputRequest?.ResultData?.RequestId,
                PaymentId = saftehInputRequest?.ResultData?.PaymentId.ToSafeLong(),
                PromissoryId = saftehInputRequest?.ResultData?.PromissoryId,
                UnSignedPdf = saftehInputRequest?.ResultData?.UnSignedPdf,
                MultiSignedPdf = saftehInputRequest?.ResultData?.MultiSignedPdf
            };
        }
    }
}