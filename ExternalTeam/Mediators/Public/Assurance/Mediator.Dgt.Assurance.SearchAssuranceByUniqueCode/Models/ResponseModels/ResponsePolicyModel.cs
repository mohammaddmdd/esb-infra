using System.Collections.Generic;
using System.ComponentModel;
using System.Xml.Serialization;
namespace Mediator.Dgt.Assurance.SearchAssuranceByUniqueCode.Models.ResponseModels
{
    [XmlRoot(ElementName = "Policy", Namespace = "http://schemas.datacontract.org/2004/07/")]
    public class Policy
    {
        [Description("کد استاندارد گروه بندی خودرو")]
        [XmlElement(ElementName = "CarGrpCod", Namespace = "http://schemas.datacontract.org/2004/07/")]
        public string CarGrpCod { get; set; }

        [Description("نام شرکت بیمه گر")]
        [XmlElement(ElementName = "CmpCod", Namespace = "http://schemas.datacontract.org/2004/07/")]
        public string CmpCod { get; set; }

        [Description("کد شرکت بیمه گر")]
        [XmlElement(ElementName = "CmpNam", Namespace = "http://schemas.datacontract.org/2004/07/")]
        public string CmpNam { get; set; }

        [Description("کد کشور سازنده خودرو")]
        [XmlElement(ElementName = "CntryCod", Namespace = "http://schemas.datacontract.org/2004/07/")]
        public string CntryCod { get; set; }

        [Description("تعداد سال عدم خسارت مالی -بیمه نامه مصادره")]
        [XmlElement(ElementName = "DisFnYrNum", Namespace = "http://schemas.datacontract.org/2004/07/")]
        public string DisFnYrNum { get; set; }

        [Description("درصد تخفیفات خسارت مالی -بیمه نامه مصادره")]
        [XmlElement(ElementName = "DisFnYrPrcnt", Namespace = "http://schemas.datacontract.org/2004/07/")]
        public string DisFnYrPrcnt { get; set; }

        [Description("تعداد سال عدم خسارت جانی - بیمه نامه مصادره")]
        [XmlElement(ElementName = "DisLfYrNum", Namespace = "http://schemas.datacontract.org/2004/07/")]
        public string DisLfYrNum { get; set; }

        [Description("درصد تخفیفات خسارت جانی -بیمه نامه مصادره")]
        [XmlElement(ElementName = "DisLfYrPrcnt", Namespace = "http://schemas.datacontract.org/2004/07/")]
        public string DisLfYrPrcnt { get; set; }

        [Description("تعداد سال عدم خسارت راننده -بیمه نامه مصادره")]
        [XmlElement(ElementName = "DisPrsnYrNum", Namespace = "http://schemas.datacontract.org/2004/07/")]
        public string DisPrsnYrNum { get; set; }

        [Description("درصد تخفیفات خسارت راننده -بیمه نامه مصادره")]
        [XmlElement(ElementName = "DisPrsnYrPrcnt", Namespace = "http://schemas.datacontract.org/2004/07/")]
        public string DisPrsnYrPrcnt { get; set; }

        [Description("تعداد سال عدم خسارت رشته بدنه")]
        [XmlElement(ElementName = "DiscBdnYrNum", Namespace = "http://schemas.datacontract.org/2004/07/")]
        public string DiscBdnYrNum { get; set; }

        [Description("آرایه از کلاس الحاقیه")]
        [XmlElement(ElementName = "Edrses", Namespace = "http://schemas.datacontract.org/2004/07/")]
        public List<Edrses> Edrses { get; set; }

        [Description("جریمه دیرکرد تمدید بیمه نامه -صندوق تامین خسارت های بدنی -بند ب")]
        [XmlElement(ElementName = "FndCst", Namespace = "http://schemas.datacontract.org/2004/07/")]
        public string FndCst { get; set; }

        [Description("تاریخ شروع بیمه نامه")]
        [XmlElement(ElementName = "HBgnDte", Namespace = "http://schemas.datacontract.org/2004/07/")]
        public string HBgnDte { get; set; }
        
        [Description("تاریخ انقضا بیمه نامه")]
        [XmlElement(ElementName = "HEndDte", Namespace = "http://schemas.datacontract.org/2004/07/")]
        public string HEndDte { get; set; }

        [Description("تاریخ صدور بیمه نامه")]
        [XmlElement(ElementName = "HIsuDte", Namespace = "http://schemas.datacontract.org/2004/07/")]
        public string HIsuDte { get; set; }

        [Description("نام بیمه گذار")]
        [XmlElement(ElementName = "InsNam", Namespace = "http://schemas.datacontract.org/2004/07/")]
        public string InsNam { get; set; }

        [Description("شماره بیمه نامه قبلی")]
        [XmlElement(ElementName = "LastCmpCod", Namespace = "http://schemas.datacontract.org/2004/07/")]
        public string LastCmpCod { get; set; }

        [Description("کد شرکت بیمه قبلی")]
        [XmlElement(ElementName = "LastCmpDocNo", Namespace = "http://schemas.datacontract.org/2004/07/")]
        public string LastCmpDocNo { get; set; }

        [Description("ارایه ای از کلاس پرداختی -درصورت وجود خسارت به عنوان مقصر")]
        [XmlElement(ElementName = "Losses", Namespace = "http://schemas.datacontract.org/2004/07/")]
        public List<Losses> Losses { get; set; }

        [Description("شماره موتور خودرو")]
        [XmlElement(ElementName = "MtrNum", Namespace = "http://schemas.datacontract.org/2004/07/")]
        public string MtrNum { get; set; }

        [Description("شماره ملی بیمه گذار")]
        [XmlElement(ElementName = "NtnlId", Namespace = "http://schemas.datacontract.org/2004/07/")]
        public string NtnlId { get; set; }

        [Description("کد یکتا بیمه مرکزی مندرج روی بیمه نامه")]
        [XmlElement(ElementName = "PlcyUnqCod", Namespace = "http://schemas.datacontract.org/2004/07/")]
        public string PlcyUnqCod { get; set; }

        [Description("شماره کامل پلاک خودرو")]
        [XmlElement(ElementName = "Plk", Namespace = "http://schemas.datacontract.org/2004/07/")]
        public string Plk { get; set; }

        [Description("سال ساخت خودرو")]
        [XmlElement(ElementName = "PrdDte", Namespace = "http://schemas.datacontract.org/2004/07/")]
        public string PrdDte { get; set; }

        [Description("شماره بیمه نامه چاپی شرکت بیمه گر")]
        [XmlElement(ElementName = "PrntCmpDocNo", Namespace = "http://schemas.datacontract.org/2004/07/")]
        public string PrntCmpDocNo { get; set; }

        [Description("شماره شاسی خودرو")]
        [XmlElement(ElementName = "ShsNum", Namespace = "http://schemas.datacontract.org/2004/07/")]
        public string ShsNum { get; set; }

        [Description("نوع بیمه نامه (ثالث - بدنه)")]
        [XmlElement(ElementName = "TypPlcy", Namespace = "http://schemas.datacontract.org/2004/07/")]
        public string TypPlcy { get; set; }

        [Description("کد کاربری استاندارد")]
        [XmlElement(ElementName = "UsgCod", Namespace = "http://schemas.datacontract.org/2004/07/")]
        public string UsgCod { get; set; }

        [Description("کاربری خودرو")]
        [XmlElement(ElementName = "UsgNam", Namespace = "http://schemas.datacontract.org/2004/07/")]
        public string UsgNam { get; set; }

        [Description("شماره VIN")]
        [XmlElement(ElementName = "VIN", Namespace = "http://schemas.datacontract.org/2004/07/")]
        public string VIN { get; set; }

        [Description("نام خودرو")]
        [XmlElement(ElementName = "VehNam", Namespace = "http://schemas.datacontract.org/2004/07/")]
        public string VehNam { get; set; }

        [Description("کد استاندارد خودرو")]
        [XmlElement(ElementName = "VehSysCod", Namespace = "http://schemas.datacontract.org/2004/07/")]
        public string VehSysCod { get; set; }
    }
}
