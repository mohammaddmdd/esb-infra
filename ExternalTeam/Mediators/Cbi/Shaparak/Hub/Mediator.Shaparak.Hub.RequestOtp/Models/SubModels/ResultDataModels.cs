using Mediator.Shaparak.Hub.RequestOtp.Extensions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Shaparak.Hub.RequestOtp.Models.SubModels
{
    public class ResultData
    {
        public string TrackingNumber { get; set; }
        public string RequestId { get; set; }
        public string RegistrationDate { get; set; }
        public List<DeliveryChannelResult> DeliveryChannels { get; set; }

        public static ResultData Create(Response response)
        {
            if (response == null ||
                (string.IsNullOrWhiteSpace(response.TrackingNumber) && string.IsNullOrWhiteSpace(response.RequestId) && response.RegistrationDate == null && (response.DeliveryChannels == null || !response.DeliveryChannels.Any()))) return null;

            return new ResultData
            {
                TrackingNumber = response.TrackingNumber,
                RequestId = response.RequestId,
                RegistrationDate = response.RegistrationDate != null ? new PersianDateTimeHelper(response.RegistrationDate.Value.ToDateTime()).ToString("yyyy/MM/dd HH:mm:ss.fff") : null,
                DeliveryChannels = response.DeliveryChannels != null && response.DeliveryChannels.Any() ? response.DeliveryChannels.Select(DeliveryChannelResult.Create).ToList() : null
            };
        }
    }
}
