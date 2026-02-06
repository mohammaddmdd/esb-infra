using System.ComponentModel;

namespace Mediator.Ex.Sitaad.SabteAhval.GetEstelam4.Models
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

        //public void Validate()
        //{
        //    var errors = new List<ErrorItem>();

        //    if (!string.IsNullOrWhiteSpace(ShenasnameSeri) && ShenasnameSeri.Contains("الف",StringComparison.OrdinalIgnoreCase))
        //        ShenasnameSeri = ShenasnameSeri.Replace("الف", "ا");

        //    if (!Regex.IsMatch(ShenasnameSeri, "^(?:\\D*\\d){2}\\D*$ ?") || !Regex.IsMatch(ShenasnameSeri, "[\u0600-\u06ff]|[\u0750-\u077f]|[\ufb50-\ufc3f]|[\ufe70-\ufefc]"))
        //        errors.Add(new ErrorItem() { Code = (int)RsCodeType.WrongInputParameters, ParamName = nameof(BirthDate), ParamPath = nameof(BirthDate) });

        //    if (!BirthDate.IsPersianDateValid() || (DateHasPostfix == 0 && BirthDate.Length != 8))
        //        errors.Add(new ErrorItem() { Code = (int)RsCodeType.WrongInputParameters, ParamName = nameof(BirthDate), ParamPath = nameof(BirthDate) });

        //    if (DateHasPostfix == 1 && (BirthDate.Length != 4 || BirthDate.Length != 6))
        //        errors.Add(new ErrorItem() { Code = (int)RsCodeType.WrongInputParameters, ParamName = nameof(BirthDate), ParamPath = nameof(BirthDate) });

        //    if (errors.Any())
        //        throw new MediatorException("InvalidInputRequest", (int)RsCodeType.WrongInputParameters, errors);

        //}
    }
}
