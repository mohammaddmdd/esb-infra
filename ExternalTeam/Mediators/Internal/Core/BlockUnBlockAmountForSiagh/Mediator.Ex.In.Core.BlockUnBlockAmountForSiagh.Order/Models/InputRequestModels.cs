using System.ComponentModel;

namespace Mediator.Ex.In.Core.BlockUnBlockAmountForSiagh.Order.Models
{
    public class InputRequest
    {
        [Description("کد مرجع درخواست کننده")]
        public string Organization { get; set; }

        [Description("شماره نامه مسدودی")]
        public string LetterNumber { get; set; }

        [Description("شماره حساب بصورت شبا")]
        public string AccountNumber { get; set; }

        [Description("نوع فرد")]
        public string PersonType { get; set; }

        [Description("شناسه فرد")]
        public string PersonCode { get; set; }

        [Description("درخواست واقعی/درخواست آزمایشی")]
        public bool? IsReal { get; set; }

        [Description("مبلغ مسدودی")]
        public decimal? BlockAmount { get; set; }

        [Description("تاریخ سررسید")]
        public string DueDate { get; set; }

        [Description("شماره نامه مسدودی")]
        public string BlockLetterNumber { get; set; }

        [Description("توضیحات")]
        public string Description { get; set; }        
    }
}
