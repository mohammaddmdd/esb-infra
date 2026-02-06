using Mediator.Dgt.PodNotinou.GetProfileEvents.Helpers;
using System.Collections.Generic;
namespace Mediator.Dgt.PodNotinou.GetProfileEvents.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>()
            {
                { "primaryId" , inputRequest.PrimaryId},
                { "primaryIdType" , inputRequest.PrimaryIdType},
            };
            CommonHelper.CheckNotNull(queryString, "offset", inputRequest.Offset);
            CommonHelper.CheckNotNull(queryString, "size", inputRequest.Size);
            CommonHelper.CheckNotNull(queryString, "owner", inputRequest.Owner);
            CommonHelper.CheckNotNull(queryString, "secondaryId", inputRequest.SecondaryId);
            CommonHelper.CheckNotNull(queryString, "secondaryIdType", inputRequest.SecondaryIdType);
            CommonHelper.CheckNotNull(queryString, "withSecondaries", inputRequest.WithSecondaries);
            return queryString;
        }
    }
}
