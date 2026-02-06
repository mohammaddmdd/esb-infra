using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.In.GetSamCodeWithBranch.Order.Models
{
    public class OutputRequest
    {
        public string NationalCode { get; set; }

        public static List<OutputRequest> Set(List<string> ncList) => ncList.Select(Set).ToList();

        private static OutputRequest Set(string nationalCode)
        {
            return new OutputRequest()
            {
                NationalCode = nationalCode,
            };
        }
    }
}
