using System.Collections.Generic;
using System.Linq;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeIssueOrder.Models
{
    public class OutputRequestTest
    {
        public string NationalCode { get; set; }

        public static List<OutputRequestTest> Set(List<string> ncList) => ncList.Select(Set).ToList();

        private static OutputRequestTest Set(string nationalCode)
        {
            return new OutputRequestTest()
            {
                NationalCode = nationalCode,
            };
        }
    }
}
