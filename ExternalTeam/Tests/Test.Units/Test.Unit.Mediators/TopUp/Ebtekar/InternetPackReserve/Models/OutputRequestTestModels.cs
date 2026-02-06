
namespace Test.Unit.Mediators.TopUp.Ebtekar.InternetPackReserve.Models
{
    public class OutputRequestTest
    {
        public string PhoneNumber { get; set; }
        public long Amount { get; set; }
        public string ExtSaleID { get; set; }
        public string SaleDescription { get; set; }
        public string Operator { get; set; }
        public string PackType { get; set; }
        public string CardNo { get; set; }
        public string CardType { get; set; }
        public string ChannelID { get; set; }
        public static OutputRequestTest Create(InputRequestTest inputRequest)
        {
            if (inputRequest == null)
                return null;
            return new OutputRequestTest
            {
                PhoneNumber = inputRequest.PhoneNumber,
                Amount = inputRequest.Amount,
                CardNo = inputRequest.CardNo,
                CardType = inputRequest.CardType,
                ChannelID = inputRequest.ChannelID,
                SaleDescription = inputRequest.SaleDescription,
                Operator = inputRequest.Operator,
                PackType = inputRequest.PackType,
                ExtSaleID = inputRequest.ExtSaleID
            };
        }
    }
}
