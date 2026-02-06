using Mediator.Dgt.PodNotinou.GetProfileContacts.Models.ResponseModels;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.GetProfileContacts.Models.ResultModels
{
    internal class ResultProfileInfo
    {
        public string PrimaryId { get; set; }

        public string PrimaryIdType { get; set; }

        public string SecondaryId { get; set; }

        public string SecondaryIdType { get; set; }

        public List<ResultContactInfo> ContactInfo { get; set; }

        internal static ResultProfileInfo Create(ResponseContent data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultProfileInfo()
            {
                PrimaryId = data.PrimaryId ,
                PrimaryIdType = data.PrimaryIdType ,
                SecondaryId = data.SecondaryId ,
                SecondaryIdType = data.SecondaryIdType,
                ContactInfo = data.ContactInfo?.Select(x => ResultContactInfo.Create(x, logger)).ToList()
            };
        }
    }
}
