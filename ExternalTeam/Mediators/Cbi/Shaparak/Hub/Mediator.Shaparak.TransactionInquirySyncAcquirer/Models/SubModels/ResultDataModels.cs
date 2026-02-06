using Mediator.Shaparak.TransactionInquirySyncAcquirer.Extensions;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Shaparak.TransactionInquirySyncAcquirer.Models.SubModels
{
    public class ResultData
    {
        public string TransactionId { get; set; }
        public string ShaparakTID { get; set; }
        public string TransactionDate { get; set; }
        public string RegistrationDate { get; set; }
        public int? SeqNumber { get; set; }
        public string RefrenceNumber { get; set; }
        public string AdditionalResponseData { get; set; }
        public long? Amount { get; set; }
        public string SecurityFactor { get; set; }
        public int? TransactionType { get; set; }

        public static ResultData Set(Response model)
        {
            if (model == null)
                return null;

            return new ResultData
            {
                TransactionId = model.TrackingNumber,
                ShaparakTID = model.TransactionId,
                TransactionDate = model.TransactionDate.ToSafeDateTime(),
                RegistrationDate = model.RegistrationDate.ToSafeDateTime(),
                SeqNumber = model.Stan.ToSafeInt(),
                RefrenceNumber = model.Rrn,
                AdditionalResponseData = model.AdditionalResponseData,
                Amount = model.Amount.ToSafeLong(),
                SecurityFactor = model.SecurityFactor,
                TransactionType = model.TransactionType == "0" ? (int?)TransactionKind.CardInformation : model.TransactionType == "1" ? (int?)TransactionKind.PayOrder : null
            };
        }
    }
}
