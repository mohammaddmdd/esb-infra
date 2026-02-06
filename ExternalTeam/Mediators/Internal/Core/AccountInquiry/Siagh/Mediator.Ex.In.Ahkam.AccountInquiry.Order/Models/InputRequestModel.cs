using System.ComponentModel;

namespace Mediator.Ex.In.Ahkam.AccountInquiry.Order.Models
{
    public class InputRequest
    {
        //[Description("کد مرجع درخواست کننده")]
        //public string Organization { get; set; }

        //[Description("شماره نامه مسدودی")]
        //public string LetterNumber { get; set; }

        [Description("شماره حساب بصورت شبا")]
        public string AccountNumber { get; set; }

        [Description("نوع فرد")]
        public string PersonType { get; set; }

        //[Description("شناسه فرد")]
        //public string PersonCode { get; set; }

        //[Description("درخواست واقعی/درخواست آزمایشی")]
        //public bool? IsReal { get; set; }
    }
}
