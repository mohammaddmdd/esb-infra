using System.Collections.Generic;
using Mediator.Ex.Pod.GetEventsBasic.Helper;

namespace Mediator.Ex.Pod.GetEventsBasic.Models.OutputRequestModels
{
    public class OutputRequest
    {
        internal static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>
            {
                { "primaryId", inputRequest.PrimaryId },
                { "primaryIdType", inputRequest.PrimaryIdType }
            };

            CommonHelper.CheckNotNull(queryString, inputRequest.Owner, "owner");
            CommonHelper.CheckNotNull(queryString, inputRequest.SecondaryId, "secondaryId");
            CommonHelper.CheckNotNull(queryString, inputRequest.SecondaryIdType, "secondaryIdType");
            CommonHelper.CheckNotNull(queryString, inputRequest.Offset, "offset");
            CommonHelper.CheckNotNull(queryString, inputRequest.Size, "size");

            return queryString;
        }
    }
}
