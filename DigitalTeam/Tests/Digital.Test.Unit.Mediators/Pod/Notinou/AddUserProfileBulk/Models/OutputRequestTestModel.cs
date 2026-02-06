using Digital.Test.Unit.Mediators.Pod.Notinou.AddUserProfileBulk.Models.OutputRequestModels;
using System.Collections.Generic;
using System.Linq;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.AddUserProfileBulk.Models
{
    public class OutputRequestTest
    {
        public List<OutputUserProfileRequestTest> UserProfileRequest { get; set; }

        public static OutputRequestTest Create(InputRequestTest data)
        {
            if (data == null)
                return null;

            return new OutputRequestTest
            {
                UserProfileRequest = data?.UserProfileRequest?.Select(OutputUserProfileRequestTest.Create).ToList()
            };
        }
    }
}