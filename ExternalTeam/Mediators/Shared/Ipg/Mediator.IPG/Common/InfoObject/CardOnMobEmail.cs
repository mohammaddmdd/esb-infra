
namespace Fanap.IPG.Common.InfoObject
{
    public class CardOnMobEmail
    {
        public string CardNumber { get; set; }
        public string MaskedCardNumber { get; set; }
        public string ExpYear { get; set; }
        public string ExpMonth { get; set; }
        public CardOnMobileType CardType { get; set; }
        public int PayvandOrder { get; set; }
        public bool IsLatest { get; set; }
        public bool IsDefault{ get; set; }
        public bool IsDeleted{ get; set; }
        public ActionOnCard ActionOnCard{ get; set; }
        public string Email { get; set; }

    }
}
