namespace IPG.CommonLibrary.InfoObject
{
    public class ChargeCard
    {
        private ChargeCardAmount _type;
        private decimal _cardRealAmount;
        public string CardPin { get; set; }
        public string CardSerial { get; set; }

        public int CardAmount
        {
            get { return (int) _type; }
            set { _type = (ChargeCardAmount) value; }
        }

        public decimal CardRealAmount
        {
            get { return _cardRealAmount; }
            set { _cardRealAmount = value; }
        }

        public ChargeCardAmount Type
        {
            get { return _type; }
        }
    }
}
