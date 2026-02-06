namespace IPG.CommonLibrary.InfoObject
{
    public class GiftCardObj
    {
        public string CardPAN { get; set; }
        public string Track1 { get; set; }
        public string Track2 { get; set; }
        public string Track3 { get; set; }
        public string Pin1 { get; set; }
        public string Cvv2 { get; set; }
        public string ExpDate { get; set; }
        public PrintOnCardDataObj[] PrintOnCardDataList { get; set; }
    }
}
