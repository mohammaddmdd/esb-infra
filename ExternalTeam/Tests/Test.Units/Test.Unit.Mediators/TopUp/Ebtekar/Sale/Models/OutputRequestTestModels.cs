using System.Collections.Generic;

namespace Test.Unit.Mediators.TopUp.Ebtekar.Sale.Models
{
    public class OutputRequestTest
    {
        public string SaleID { get; set; }

        public static Dictionary<string, string> Create(InputRequestTest inputRequest)
        {
            if (inputRequest == null) return null;

            return new Dictionary<string, string>
            {
                {nameof(SaleID),inputRequest.SaleId }
            };
        }
    }
}
