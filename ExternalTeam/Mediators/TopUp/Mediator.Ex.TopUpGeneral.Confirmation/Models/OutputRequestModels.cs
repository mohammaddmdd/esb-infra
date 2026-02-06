namespace Mediator.Ex.TopUpGeneral.Confirmation.Models
{
    public class EbtekarDataOutputRequest
    {
        public string SaleId { get; set; }

        public static EbtekarDataOutputRequest Set(InputRequest inputRequest)
        {
            if (inputRequest is null || inputRequest.Ebtekar is null) return null;

            return new EbtekarDataOutputRequest
            {
                SaleId = inputRequest.Ebtekar.SaleID
            };
        }
    }
}
