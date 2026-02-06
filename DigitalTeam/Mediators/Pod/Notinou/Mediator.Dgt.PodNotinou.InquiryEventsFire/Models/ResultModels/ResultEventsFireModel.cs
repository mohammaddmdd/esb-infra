using Mediator.Dgt.PodNotinou.InquiryEventsFire.Helpers;
using Mediator.Dgt.PodNotinou.InquiryEventsFire.Models.ResponseModels;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.PodNotinou.InquiryEventsFire.Models.ResultModels;

public class ResultEventsFire
{
    public string PrimaryId { get; set; }

    public string PrimaryIdType { get; set; }

    public string SecondaryId { get; set; }

    public string SecondaryIdType { get; set; }

    public string Mobile { get; set; }

    public string Email { get; set; }

    public long? SsoId { get; set; }

    public string LandlinePhone { get; set; }

    public string RequestState { get; set; }

    public string Message { get; set; }

    public string Link { get; set; }

    public string ActionType { get; set; }

    public bool? UsingPodInfo { get; set; }

    public string RequestDate { get; set; }

    public string RegistrationToken { get; set; }

    public string ReferenceNumber { get; set; }


    public static ResultEventsFire Create(ResponseEventsFire data, ILogger logger)
    {
        if (data == null)
            return null;

        return new ResultEventsFire
        {
            PrimaryId = data.PrimaryId,
            PrimaryIdType = data.PrimaryIdType,
            SecondaryId = data.SecondaryId,
            SecondaryIdType = data.SecondaryIdType,
            Mobile = data.Mobile,
            Email = data.Email,
            SsoId = data.SsoId,
            LandlinePhone = data.LandlinePhone,
            RequestState = data.RequestState,
            Message = data.Message,
            Link = data.Link,
            ActionType = data.ActionType,
            UsingPodInfo = data.UsingPodInfo,
            RequestDate = data.TimeStamp.ToSafeStringDateTimeWithoutDefault(logger),
            RegistrationToken = data.RegistrationToken,
            ReferenceNumber = data.ReferenceId
        };

    }

}
