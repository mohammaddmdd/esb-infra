using Mediator.Dgt.PodNotinou.NotificationInquiryProfile.Helpers;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.NotificationInquiryProfile.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            var queryString = new Dictionary<string, string>();

            CommonHelper.CheckNotNull(queryString, inputRequest.Offset, "offset");
            CommonHelper.CheckNotNull(queryString, inputRequest.Owner, "owner");
            CommonHelper.CheckNotNull(queryString, inputRequest.PrimaryId, "primaryId");
            CommonHelper.CheckNotNull(queryString, inputRequest.PrimaryIdType, "primaryIdType");
            CommonHelper.CheckNotNull(queryString, inputRequest.Size, "size");

            return queryString;
        }
    }
}
