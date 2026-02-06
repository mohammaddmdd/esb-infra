namespace Test.Unit.Mediators.TopUp.Confirmation.Models
{
    public class EbtekarDataOutputRequestTest
    {
        public string SaleId { get; set; }

        public static EbtekarDataOutputRequestTest Set(InputRequestTest inputRequest)
        {
            if (inputRequest is null || inputRequest.Ebtekar is null) return null;

            return new EbtekarDataOutputRequestTest
            {
                SaleId = inputRequest.Ebtekar.SaleID
            };
        }
    }
}
