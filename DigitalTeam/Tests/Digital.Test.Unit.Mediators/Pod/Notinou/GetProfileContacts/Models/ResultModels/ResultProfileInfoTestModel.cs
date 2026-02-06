using Digital.Test.Unit.Mediators.Pod.Notinou.GetProfileContacts.Models.ResponseModels;
using System.Collections.Generic;
using System.Linq;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetProfileContacts.Models.ResultModels
{
    public class ResultProfileInfoTest
    {
        public string PrimaryId { get; set; }

        public string PrimaryIdType { get; set; }

        public string SecondaryId { get; set; }

        public string SecondaryIdType { get; set; }

        public List<ResultContactInfoTest> ContactInfo { get; set; }

        internal static ResultProfileInfoTest Create(ResponseContentTest data)
        {
            if (data == null)
                return null;

            return new ResultProfileInfoTest()
            {
                PrimaryId = data.PrimaryId,
                PrimaryIdType = data.PrimaryIdType,
                SecondaryId = data.SecondaryId,
                SecondaryIdType = data.SecondaryIdType,
                ContactInfo = data.ContactInfo?.Select(ResultContactInfoTest.Create).ToList()
            };
        }
    }
}
