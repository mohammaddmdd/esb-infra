namespace Test.Unit.Mediators.TopUp.Purchase.Models
{
    public class EbtekarOutputRequestTest
    {
        /// <summary>
        /// شماره همراه مشتری
        /// </summary>        
        public string PhoneNumber { get; set; }

        /// <summary>
        /// مبلغ مورد نظر برای شارژ
        /// </summary>        
        public long Amount { get; set; }

        /// <summary>
        /// شماره خرید که برای رهگیری فرآیند شارژ مستقیم مورد استفاده قرار میگیرد
        /// </summary>        
        public string ExtSaleID { get; set; }

        /// <summary>
        /// شرح خرید که از سوی اپراتور
        /// </summary>                
        public string SaleDescription { get; set; }

        /// <summary>
        /// اپراتور 
        /// </summary>        
        public string Operator { get; set; }

        /// <summary>
        /// کد مدرک شناسایی
        /// </summary>                
        public string CardNo { get; set; }

        /// <summary>
        /// نوع مدرک شناسایی
        /// </summary>        
        public string CardType { get; set; }

        /// <summary>
        /// نوع درگاه فروش
        /// </summary>       
        public string ChannelID { get; set; }
    }

    public class EbtekarChargeDataOutputRequestTest : EbtekarOutputRequestTest
    {
        /// <summary>
        /// نوع شارژ درخواستی
        /// </summary>        
        public string ChargeType { get; set; }

        public static EbtekarChargeDataOutputRequestTest Set(InputRequestTest inputRequest)
        {
            if (inputRequest is null || inputRequest.Ebtekar is null) return null;

            return new EbtekarChargeDataOutputRequestTest
            {
                PhoneNumber = inputRequest.MobileNumber,
                Amount = inputRequest.Amount,
                ExtSaleID = inputRequest.Ebtekar.ExtSaleID,
                SaleDescription = inputRequest.Ebtekar.SaleDescription,
                Operator = inputRequest.Ebtekar.Operator,
                ChargeType = inputRequest.ProductId,
                CardNo = inputRequest.Ebtekar.CardNo,
                CardType = inputRequest.Ebtekar.CardType,
                ChannelID = inputRequest.Ebtekar.ChannelID,
            };
        }
    }

    public class EbtekarInternetPackDataOutputRequestTest : EbtekarOutputRequestTest
    {
        /// <summary>
        /// نوع شارژ درخواستی
        /// </summary>        
        public string PackType { get; set; }

        public static EbtekarInternetPackDataOutputRequestTest Set(InputRequestTest inputRequest)
        {
            if (inputRequest is null || inputRequest.Ebtekar is null) return null;

            return new EbtekarInternetPackDataOutputRequestTest
            {
                PhoneNumber = inputRequest.MobileNumber,
                Amount = inputRequest.Amount,
                ExtSaleID = inputRequest.Ebtekar.ExtSaleID,
                SaleDescription = inputRequest.Ebtekar.SaleDescription,
                Operator = inputRequest.Ebtekar.Operator,
                PackType = inputRequest.ProductId,
                CardNo = inputRequest.Ebtekar.CardNo,
                CardType = inputRequest.Ebtekar.CardType,
                ChannelID = inputRequest.Ebtekar.ChannelID,
            };
        }
    }
}
