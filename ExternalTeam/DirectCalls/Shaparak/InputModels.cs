using System;
using System.ComponentModel;

namespace Shaparak
{
    public class OtpInput
    {        
        [Description("شماره رهگیری درخواست")]        
        public string TrackingNumber { get; set; }

        [Description("شماره کارت")]
        public string CardId { get; set; }
        
        [Description("شاخص کارت مقصد")]        
        public string DestinationPAN { get; set; }

        [Description("مبلغ تراکنش")]        
        public long Amount { get; set; }

        [Description("نوع تراکنش")]        
        public int TransactionType { get; set; }

        [Description("آدرس فراخوانی پایانه")]        
        public string AccessAddress { get; set; }

        [Description("شماره پذیرنده")]        
        public string AcceptorCode { get; set; }

        [Description("نام پذیرنده")]        
        public string AcceptorName { get; set; }

        [Description("شماره پایانه")]        
        public string TerminalNumber { get; set; }

        [Description("نوع پایانه")]        
        public int? TerminalType { get; set; }

        [Description("شماره مرجع بازیابی تراکنش")]        
        public string RefrenceNumber { get; set; }

        [Description("شماره پیگیری تراکنش")]        
        public int? SeqNumber { get; set; }

        [Description("کد تاییدیه")]        
        public string ApprovalCode { get; set; }           

        [Description("کد سوئیچ شرکت ارائه دهنده")]
        public string Iin { get; set; }      
    }

    public class CardInfoInput
    {
        public string TransactionId { get; set; }

        public string CardId { get; set; }

        public string DestinationPAN { get; set; }

        public long Amount { get; set; }

        public string SpecialNumber { get; set; }

        public string SourceAddress { get; set; }

        public int? Localization { get; set; }

        public string AcceptorCode { get; set; }

        public string TerminalNumber { get; set; }

        public int? TerminalType { get; set; }
    }
}
