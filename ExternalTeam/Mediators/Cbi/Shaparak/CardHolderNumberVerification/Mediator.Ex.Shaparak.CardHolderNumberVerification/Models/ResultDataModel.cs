using Mediator.Ex.Shaparak.CardHolderNumberVerification.Helpers;
using System;

namespace Mediator.Ex.Shaparak.CardHolderNumberVerification.Models
{
    public class ResultData
    {
        public string TrackingNumber { get; set; }
        public int Status { get; set; }
        public string RequestId { get; set; }
        public DateTime? RegistrationDate { get; set; }

        internal static ResultData Create(Response response)
        {
            return new ResultData
            {
                RegistrationDate = response.RegistrationDate.GetLocalTimeFromUtcByMilliSec(),
                RequestId = response.RequestId,
                Status = response.Status,
                TrackingNumber = response.TrackingNumber
            };
        }
    }
}
