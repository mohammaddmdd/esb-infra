using Digital.Test.Unit.Shared.Helpers;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.PersonalizeActionOfProfile.Models
{
    public class OutputRequestTest
    {
        public static Dictionary<string, string> Create(InputRequestTest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>()
            {
                { "primaryId", inputRequest.PrimaryId },
                { "primaryIdType", inputRequest.PrimaryIdType }
            };
            CommonHelper.AddOnNotNull(queryString, "owner", inputRequest.Owner);
            CommonHelper.AddOnNotNull(queryString, "secondaryId", inputRequest.SecondaryId);
            CommonHelper.AddOnNotNull(queryString, "secondaryIdType", inputRequest.SecondaryIdType);

            return queryString;
        }
    }
}
