using System.Collections.Generic;
using System.Linq;

namespace Test.Unit.Mediators.Public.SendSMS.ByNID.SendSmsByNid.Order.Models
{
    public class OutputRequestTest
    {
        public string NationalCode { get; set; }
        public static List<OutputRequestTest> Set(InputRequestTest inputRequest)
        {
            return inputRequest.NationalId.Select(n => new OutputRequestTest()
            {
                NationalCode = n
            }).ToList();
        }
    }
}
