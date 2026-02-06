using Mediator.Shaparak.CardTransferSyncAcquirer.Helpers;
using Mediator.Shaparak.CardTransferSyncAcquirer.Shares;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Shaparak.CardTransferSyncAcquirer.Models.SubModels
{
    public class ResultData
    {
        public string TransactionId { get; set; }
        public string ShaparakTID { get; set; }
        public string RegistrationDate { get; set; }
        public string TransactionDate { get; set; }
        public int? SeqNumber { get; set; }
        public string ReferenceNumber { get; set; }
        public string AdditionalResponseData { get; set; }
        public long? Amount { get; set; }
        public string SecurityFactor { get; set; }

        public static ResultData Create(Response response)
        {
            if (response == null)
                return null;
            return new ResultData
            {
                TransactionId = response.TrackingNumber,
                ShaparakTID = response.TransactionId,
                RegistrationDate = (new PersianDateTimeHelper(response.RegistrationDate.GetLocalTimeFromUtcByMilliSec())).ToString(MediatorConst.DateTimeFormate),
                TransactionDate = (new PersianDateTimeHelper(response.TransactionDate.GetLocalTimeFromUtcByMilliSec())).ToString(MediatorConst.DateTimeFormate),
                SeqNumber = response.Stan.ToSafeInt(),
                ReferenceNumber = response.Rrn,
                AdditionalResponseData = response.AdditionalResponseData,
                Amount = response.Amount.ToSafeLong(),
                SecurityFactor = response.SecurityFactor
            };
        }
    }
}
