namespace Mediator.BillPayment
{
    public class BillPaymentRequest
    {
        public string CardNumber { get; set; }        
        public string Pin2 { get; set; }        
        public string Cvv2 { get; set; }        
        public short ExpireMonth { get; set; }        
        public short ExpireYear { get; set; }        
        public string Email { get; set; }        
        public string ClientIP { get; set; }        
        public string BillIdentificationArg { get; set; }
        public string PaymentIdentificationArg { get; set; }
        public string TransactionId { get; set; }
        public int DestCommandID { get; set; }
        public ModernTerminal Terminal { get; set; }
        public int MerchantCode { get; set; }
        public int TerminalCode { get; set; }
        public string Mobile { get; set; }
    }
    public enum ModernTerminal
    {
        Unknown = 0,
        Internet = 1,
        Kiosk = 2,
        Mobile = 3,
        Telephone = 4,
        Internal = 5,
        PayPal = 6,
        MobileWAP = 7,
        Pos = 8,
        PinPad = 9,
        ATM = 10,
        USSD = 11,
        InternetBank = 12,
        EpayPayPal = 13,
        MobileSMS = 14,
        MobileBank = 15,
        PayPalSMS = 16,
        PayPalUSSD = 17,
        PayPalTV = 18,
        KioskCard = 19,
        MobileBankSMS = 20,
        MobileBankGPRS = 21,
        MobileGPRS = 22,
        PayPalTelephone = 23,
        Finix = 24
    }
}
