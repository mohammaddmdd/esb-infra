using Mediator.NewGenHarim.Issuer.v2.Models.SubModels;
using System.ComponentModel;

namespace Mediator.NewGenHarim.Issuer.v2.Models
{
    public class InputRequest
    {
        [Description("کد پیگیری ارسال")]        
        public string Trace { get; set; }

        [Description("شناسه ارتباطی")]        
        public string CorrelationId { get; set; }

        [Description("اطلاعات کارت به صورت رمزنگاری شده")]        
        public InputOtpRequestData OtpRequestData { get; set; }

        [Description("مبلغ تراکنش")]        
        public string Amount { get; set; }

        [Description("شماره پذیرنده کارت")]        
        public string Acquire { get; set; }

        [Description("کد نوع پایانه")]        
        public string TerminalTypeCode { get; set; }

        [Description("کد پردازش تراکنش")]        
        public string PrCode { get; set; }

        [Description("کد نوع کسب و کار پذیرنده کارت")]        
        public string Mcc { get; set; }
        
        public string CardAcceptorId { get; set; }

        public string CardAcceptorName { get; set; }

        public string CardAcceptorUrl { get; set; }
        
        public string CardAcceptorEmail { get; set; }

        public string CardAcceptorTel { get; set; }

        public string AcceptorTerminalId { get; set; }

        public string OtpRequesterId { get; set; }        
    }
}
