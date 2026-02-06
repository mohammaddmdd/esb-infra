
using Mediator.Dgt.PodNotinou.InquiryEventsFire.Helpers;

namespace Mediator.Dgt.PodNotinou.InquiryEventsFire.Models;

public class OutputRequest
{
    public static Dictionary<string, string> Create(InputRequest inputRequest)
    {
        var queryString = new Dictionary<string, string>();

        CommonHelper.AddOnNotNullOrEmpty(queryString, inputRequest.Offset, "offset");
        CommonHelper.AddOnNotNullOrEmpty(queryString, inputRequest.Username, "username");
        CommonHelper.AddOnNotNullOrEmpty(queryString, inputRequest.Size, "size");
        CommonHelper.AddOnNotNullOrEmpty(queryString, inputRequest.PrimaryId, "primaryId");
        CommonHelper.AddOnNotNullOrEmpty(queryString, inputRequest.PrimaryIdType, "primaryIdType");
        CommonHelper.AddOnNotNullOrEmpty(queryString, inputRequest.ActionType, "actionType");
        CommonHelper.AddOnNotNullOrEmpty(queryString, inputRequest.SecondaryId, "secondaryId");
        CommonHelper.AddOnNotNullOrEmpty(queryString, inputRequest.SecondaryIdType, "secondaryIdType");

        return queryString;
    }
}
