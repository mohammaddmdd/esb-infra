using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.ComponentModel;

namespace Mediator.In.Insurance.EstelamSales.Request.Models
{

    public class SearchAssuranceByUniqueCodeResult
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }
        
    }

    public class ResultData
    {
        public List<ResultPolicies> Policies { get; set; }
    }
    public class ResultPolicies
    {
        public string CarGroupCode { get; set; }

        public string CompanyName { get; set; }

        public string CompanyCode { get; set; }

        public string CountryCode { get; set; }

        public string DiscountFinancialYearNumber { get; set; }

        public string DiscountFinancialYearPercent { get; set; }

        public string DiscountLifeYearNumber { get; set; }

        public string DiscountLifeYearPercent { get; set; }

        public string DiscountPersonYearNumber { get; set; }

        public string DiscountPersonYearPercent { get; set; }

        public string DiscountBodyYearNumber { get; set; }

        public List<ResultEdrses> Supplements { get; set; }

        public string ForefeitDelayCost { get; set; }

        public string BeginDate { get; set; }

        public string EndDate { get; set; }

        public string IssueDate { get; set; }

        public string InsurerName { get; set; }

        public string LastCompanyDocumentNumber { get; set; }

        public string LastCompanyCode { get; set; }

        public List<ResultLosses> Losses { get; set; }

        public string MotorNumber { get; set; }

        public string NationalId { get; set; }

        public string UniqueCenteralInsuarnceCode { get; set; }

        public string Plaque { get; set; }

        public string ProduceDate { get; set; }

        public string PrintCompanyDocumentNumber { get; set; }

        public string ChasisNumber { get; set; }

        public string PolicyType { get; set; }

        public string UsageCode { get; set; }

        public string UsageName { get; set; }

        public string VIN { get; set; }

        public string VehicleName { get; set; }

        public string VehicleStandardCode { get; set; }

       
    }
    public class ResultLosses
    {
        public string AnnoncementDate { get; set; }

        public string PaymentDate { get; set; }

        public string LossesCompanyDocNo { get; set; }

        public string LossesType { get; set; }

        public string PayAmount { get; set; }
        
    }

    public class ResultEdrses
    {
        public string CarGroupCode { get; set; }

        public string CountryCode { get; set; }

        public string DiscountBodyYearNumber { get; set; }

        public string DiscountFinancialYearNumber { get; set; }

        public string DiscountFinancialYearPercent { get; set; }

        public string DiscountLifeYearNumber { get; set; }

        public string DiscountLifeYearPercent { get; set; }

        public string DiscountPersonYearNumber { get; set; }

        public string DiscountPersonYearPercent { get; set; }

        public string SupplementaryNumber { get; set; }

        public string SupplementaryType { get; set; }

        public string MotorNumber { get; set; }

        public string Plaque { get; set; }

        public string ChasisNumber { get; set; }

        public string UsageCode { get; set; }

        public string VIN { get; set; }

        public string VehicleStandardCode { get; set; }

        
    }

    public class Envelope
    {
        public Body Body { get; set; }
        public string S { get; set; }
    }

   
    public class Body
    {
        public CIIWSPolicyUniqeCodeResponse CIIWSPolicyUniqeCodeResponse { get; set; }
    }
    public class CIIWSPolicyUniqeCodeResponse
    {
        
        public CIIWSPolicyUniqeCodeResult CIIWSPolicyUniqeCodeResult { get; set; }

        public string Xmlns { get; set; }
    }

    public class CIIWSPolicyUniqeCodeResult
    {

        public Error Error { get; set; }

        public PolicyParent Policy { get; set; }

        public string A { get; set; }

        public string I { get; set; }
    }
    public class Error
    {
        public string B { get; set; }
        public KeyValueOfstringstring KeyValueOfstringstring { get; set; }
    }
    public class KeyValueOfstringstring
    {
      public string Key { get; set; }
      public string Value { get; set; }
    }
    public class PolicyParent
    {
        public List<Policy> Policy { get; set; }
    }
    public class Policy
    {
        [Description("کد استاندارد گروه بندی خودرو")]
        public string CarGrpCod { get; set; }

        [Description("نام شرکت بیمه گر")]
        public string CmpCod { get; set; }

        [Description("کد شرکت بیمه گر")]
        public string CmpNam { get; set; }

        [Description("کد کشور سازنده خودرو")]
        public string CntryCod { get; set; }

        [Description("تعداد سال عدم خسارت مالی -بیمه نامه مصادره")]
        public string DisFnYrNum { get; set; }

        [Description("درصد تخفیفات خسارت مالی -بیمه نامه مصادره")]
        public string DisFnYrPrcnt { get; set; }

        [Description("تعداد سال عدم خسارت جانی - بیمه نامه مصادره")]
        public string DisLfYrNum { get; set; }

        [Description("درصد تخفیفات خسارت جانی -بیمه نامه مصادره")]
        public string DisLfYrPrcnt { get; set; }

        [Description("تعداد سال عدم خسارت راننده -بیمه نامه مصادره")]
        public string DisPrsnYrNum { get; set; }

        [Description("درصد تخفیفات خسارت راننده -بیمه نامه مصادره")]
        public string DisPrsnYrPrcnt { get; set; }

        [Description("تعداد سال عدم خسارت رشته بدنه")]
        public string DiscBdnYrNum { get; set; }

        [Description("آرایه از کلاس الحاقیه")]
        public List<Edrses> Edrses { get; set; }

        [Description("جریمه دیرکرد تمدید بیمه نامه -صندوق تامین خسارت های بدنی -بند ب")]
        public string FndCst { get; set; }

        [Description("تاریخ شروع بیمه نامه")]
        public string HBgnDte { get; set; }

        [Description("تاریخ انقضا بیمه نامه")]
        public string HEndDte { get; set; }

        [Description("تاریخ صدور بیمه نامه")]
        public string HIsuDte { get; set; }

        [Description("نام بیمه گذار")]
        public string InsNam { get; set; }

        [Description("شماره بیمه نامه قبلی")]
        public string LastCmpCod { get; set; }

        [Description("کد شرکت بیمه قبلی")]
        public string LastCmpDocNo { get; set; }

        [Description("ارایه ای از کلاس پرداختی -درصورت وجود خسارت به عنوان مقصر")]
        public List<Losses> Losses { get; set; }

        [Description("شماره موتور خودرو")]
        public string MtrNum { get; set; }

        [Description("شماره ملی بیمه گذار")]
        public string NtnlId { get; set; }

        [Description("کد یکتا بیمه مرکزی مندرج روی بیمه نامه")]
        public string PlcyUnqCod { get; set; }

        [Description("شماره کامل پلاک خودرو")]
        public string Plk { get; set; }

        [Description("سال ساخت خودرو")]
        public string PrdDte { get; set; }

        [Description("شماره بیمه نامه چاپی شرکت بیمه گر")]
        public string PrntCmpDocNo { get; set; }

        [Description("شماره شاسی خودرو")]
        public string ShsNum { get; set; }

        [Description("نوع بیمه نامه (ثالث - بدنه)")]
        public string TypPlcy { get; set; }

        [Description("کد کاربری استاندارد")]
        public string UsgCod { get; set; }

        [Description("کاربری خودرو")]
        public string UsgNam { get; set; }

        [Description("شماره VIN")]
        public string VIN { get; set; }

        [Description("نام خودرو")]
        public string VehNam { get; set; }

        [Description("کد استاندارد خودرو")]
        public string VehSysCod { get; set; }
    }
    public class Edrses
    {
        public Edrs Edrs { get; set; }
    }
    public class Edrs
    {
        public string CarGrpCod { get; set; }
        public string CntryCod { get; set; }
        public string DisBdnYrNum { get; set; }
        public string DisFnYrNum { get; set; }
        public string DisFnYrPrcnt { get; set; }
        public string DisLfYrNum { get; set; }
        public string DisLfYrPrcnt { get; set; }
        public string DisPrsnYrNum { get; set; }
        public string DisPrsnYrPrcnt { get; set; }
        public string EdrsCmpDocNo { get; set; }
        public string EdrsTyp { get; set; }
        public string Mtrnum { get; set; }
        public string Plk { get; set; }
        public string ShsNam { get; set; }
        public string UsgCod { get; set; }
        public string VIN { get; set; }
        public string VehSysCod { get; set; }
    }

    public class Losses
    {
        public Los Los { get; set; }
    }
    public class Los
    {
        [Description("تاریخ اعلام حادثه")]
        public string HAncDte { get; set; }

        [Description("تاریخ پرداخت خسارت")]
        public string HPayDte { get; set; }

        [Description("شماره حواله خسارت")]
        public string LosCmpDocNo { get; set; }

        [Description("نوع خسارت پرداختی")]
        public string LosTyp { get; set; }

        [Description("مبلغ خسارت پرداختی")]
        public string PayAmnt { get; set; }
    }
}
