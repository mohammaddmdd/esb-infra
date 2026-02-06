using Digital.Test.Unit.Mediators.Pod.Notinou.InsertProfileContacts.Helpers;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.InsertProfileContacts.Models
{
    internal class OutputRequestTest
    {
        public static Dictionary<string, string> Create(InputRequestTest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>()
            {
                { "primaryId", inputRequest.PrimaryId },
                { "primaryIdType", inputRequest.PrimaryIdType },
            };

            CommonHelperTest.AddOnNotNull(queryString, "owner", inputRequest.Owner);
            CommonHelperTest.AddOnNotNull(queryString, "secondaryId", inputRequest.SecondaryId);
            CommonHelperTest.AddOnNotNull(queryString, "secondaryIdType", inputRequest.SecondaryIdType);
            CommonHelperTest.AddOnNotNull(queryString, "eventId", inputRequest.EventId);
            CommonHelperTest.AddOnNotNull(queryString, "eventCategory", inputRequest.EventCategory);

            return queryString;
        }
    }
}
