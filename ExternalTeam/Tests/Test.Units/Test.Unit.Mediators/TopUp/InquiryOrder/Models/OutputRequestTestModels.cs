

namespace Test.Unit.Mediators.TopUp.InquiryOrder.Models
{
    public class EbtekarQueueDataOutputRequestTest
    {
        public string SaleID { get; set; }

        public string Operator { get; set; }
        public static EbtekarQueueDataOutputRequestTest Create(InputRequestTest inputRequest)
        {
            if (inputRequest is null || inputRequest.Ebtekar is null) return null;
            return new EbtekarQueueDataOutputRequestTest
            {
                Operator = inputRequest.Ebtekar.Operator,
                SaleID = inputRequest.Ebtekar.SaleID,
            };
        }

    }
}
