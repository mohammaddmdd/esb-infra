using Digital.Test.Unit.Mediators.Pod.Notinou.GetProfileContacts.Models.ResultModels;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetProfileContacts.Models
{
    public class ResultDataTest
    {
        public string ReferenceNumber { get; set; }

        public long? TotalCount { get; set; }

        public List<ResultProfileInfoTest> ProfileInfo { get; set; }

        internal static ResultDataTest Create(ResponseTest response)
        {
            if (response == null)
                return null;

            return new ResultDataTest()
            {
                ReferenceNumber = response.ReferenceId,
                TotalCount = response.TotalCount,
                ProfileInfo = response.Content?.Select(ResultProfileInfoTest.Create).ToList()
            };
        }
    }
}
