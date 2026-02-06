namespace Mediator.Ex.Topup.Ebtekar.InternetPackReserve.Models
{
    public class OutputRequest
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
        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;
            return new OutputRequest
            {
                Amount = inputRequest.Amount,
                CardNo = inputRequest.CardNo,
                CardType = inputRequest.CardType,
                ChannelID = inputRequest.ChannelID,
                ExtSaleID = inputRequest.ExtSaleID,
                Operator = inputRequest.Operator,
                SaleDescription = inputRequest.SaleDescription,
                PackType = inputRequest.PackType,
                PhoneNumber = inputRequest.PhoneNumber
            };
        }
    }
}
