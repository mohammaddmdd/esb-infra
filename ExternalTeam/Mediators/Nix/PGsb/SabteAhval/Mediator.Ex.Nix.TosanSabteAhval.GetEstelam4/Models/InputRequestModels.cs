using System.ComponentModel;

namespace Mediator.Ex.Nix.TosanSabteAhval.GetEstelam4.Models
{
    public class InputRequest
    {
        [Description("تاریخ تولد")]
        public string BirthDate { get; set; }

        [Description("شماره ملی")]
        public string NationalId { get; set; }

        [Description("نام")]
        public string Name { get; set; }

        [Description("نام خانوادگی")]
        public string Family { get; set; }

        [Description("نام پدر")]
        public string FatherName { get; set; }

        [Description("سری شناسنامه")]
        public string ShenasnameSeri { get; set; }

        [Description("سریال شناسنامه")]
        public string ShenasnameSerial { get; set; }

        [Description("شماره شناسنامه")]
        public string ShenasnameNo { get; set; }

        [Description("جنسیت")]
        public string Gender { get; set; }

        [Description("کد")]
        public string OfficeCode { get; set; }

        [Description("شماره مجلد")]
        public string BookNo { get; set; }

        [Description("ردیف مجلد")]
        public string BookRow { get; set; }

        [Description("جستجو با پیشوند نام")]
        public int? NameHasPerfix { get; set; }

        [Description("جستجو با پسوند نام")]
        public int? NameHasPostfix { get; set; }

        [Description("جستجو با پیشوند نام خانوادگی")]
        public int? FamilyHasPerfix { get; set; }

        [Description("جستجو با پسوند نام خانوادگی")]
        public int? FamilyHasPostfix { get; set; }

        [Description("جستجو براساس بازه ماه وسال")]
        public int? DateHasPostfix { get; set; }
    }
}
