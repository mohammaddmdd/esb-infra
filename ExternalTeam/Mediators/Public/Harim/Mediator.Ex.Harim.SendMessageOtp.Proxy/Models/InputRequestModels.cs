using System.Collections.Generic;
using System.ComponentModel;

namespace Mediator.Ex.Harim.SendMessageOtp.Proxy.Models
{
    public class InputRequest
    {
        [Description("شماره کارت")]
        public string CardNumber { get; set; }

        [Description("مبلغ")]
        public decimal Amount { get; set; }

        [Description("کد پردازش تراکنش")]
        public string Action { get; set; }

        public int TerminalTypeCode { get; set; }

        [Description("نام دارنده کارت")]
        public string CardAcceptorName { get; set; }

        [Description("آدرس اینترنتی پذیرنده")]
        public string CardAcceptorUrl { get; set; }

        [Description("آدرس ایمیل پذیرنده­ی کارت")]
        public string CardAcceptorEmail { get; set; }

        [Description("شماره تلفن پذیرنده­ی کارت")]
        public string CardAcceptorTel { get; set; }

        [Description("نحوه ارسال رمز")]
        public int GetOtpType { get; set; }

        [Description("شماره همراه")]
        public string MobileNumber { get; set; }

        [Description("شماره کارت مقصد")]
        public string PayeeCard { get; set; }

        [Description("شماره شناسایی پایانه پذیرنده فروشگاه")]
        public string AcceptorTerminalId { get; set; }

        [Description("شناسه موسسه درخواست کننده رمز پویا")]
        public string OtpRequesterId { get; set; }

        public string Acquire { get; set; }

    }

    public class HarimGeneralInputRequest
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public string MobileNumber { get; set; }
        public string OtpTimeout { get; set; }
        public string Otp { get; set; }
    }
}
