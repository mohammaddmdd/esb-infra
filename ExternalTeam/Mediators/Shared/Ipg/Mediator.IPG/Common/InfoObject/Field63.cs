namespace Fanap.IPG.Common.InfoObject
{
    public class Field63
    {
        public string ShopSheba { get; set; }
        public decimal AmountToMerchant { get; set; }
        public decimal AmountToSettelment { get; set; }
        public bool IsMainSheba { get; set; }

        public Field63()
        {

        }
        public Field63(string shopSheba, string amountToMerchant, string amountToSettelment, bool isMainSheba)
        {            
            this.ShopSheba = shopSheba;
            this.AmountToMerchant = amountToMerchant.ToSafeDecimal();
            this.AmountToSettelment = amountToSettelment.ToSafeDecimal();
            this.IsMainSheba = isMainSheba;
        }
    }
}
