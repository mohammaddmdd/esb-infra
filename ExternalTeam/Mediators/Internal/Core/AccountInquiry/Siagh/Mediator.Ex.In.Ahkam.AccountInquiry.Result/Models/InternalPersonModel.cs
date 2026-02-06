using System.ComponentModel;

namespace Mediator.Ex.In.Ahkam.AccountInquiry.Result.Models
{
    public class InternalPerson
    {
        [Description("نوع فرد")]
        public int PersonType { get; set; }

        [Description("شناسه فرد")]
        public string PersonCode { get; set; }

        [Description("نام")]
        public string FirstName { get; set; }

        [Description("نام خانوادگی")]
        public string LastName { get; set; }

        [Description("درصد مالکیت")]
        public int OwnerPercent { get; set; }
    }
}
