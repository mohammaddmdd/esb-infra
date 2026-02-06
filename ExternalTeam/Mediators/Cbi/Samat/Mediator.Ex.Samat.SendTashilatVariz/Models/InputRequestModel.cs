using System.ComponentModel;

namespace Mediator.Ex.Samat.SendTashilatVariz.Models
{
    public class InputRequest
    {

        [Description("کد عمل")]
        public string ActCode { get; set; }

        [Description("سود مانده بدهي­ کل")]
        public string AmBedehiKolBnft { get; set; }

        [Description("اصل مانده بدهي­ کل")]
        public string AmBedehiKolOrg { get; set; }

        [Description("جريمه ديرکرد")]
        public string AmDirkard { get; set; }

        [Description("وجه التزام تاخير تاديه دين")]
        public string AmEltezam { get; set; }

        [Description("سود مانده مشکوک‌الوصول")]
        public string AmMashkukBnft { get; set; }

        [Description("اصل مانده مشکوک‌الوصول")]
        public string AmMashkukOrg { get; set; }

        [Description("سود مانده معوق")]
        public string AmMoavaghBnft { get; set; }

        [Description("اصل مانده معوق")]
        public string AmMoavaghOrg { get; set; }

        [Description("سود مانده سررسيد گذشته")]
        public string AmSarResidBnft { get; set; }

        [Description("اصل مانده سررسيد گذشته")]
        public string AmSarResidOrg { get; set; }

        [Description("اصل مانده سوخت شده")]
        public string AmSukhtOrg { get; set; }

        [Description("کد بانک")]
        public string BankCode { get; set; }

        [Description("شماره درخواست")]
        public string RequestNum { get; set; }

        [Description("کد شعبه")]
        public string ShobeCode { get; set; }

        [Description("تاريخ تغيير و تسويه")]
        public string VarizDate { get; set; }

        [Description("هزینه پیگیری و وصول مطالبات")]
        public decimal? AmPeigiri { get; set; }

        [Description("مبلغ بازپرداخت مشتری از اصل")]
        public decimal? PaidOrgAm { get; set; }

        [Description("مبلغ بازپرداخت مشتری از سود")]
        public decimal? PaidBenefitAm { get; set; }

        [Description("اصل مانده تعهد دولت براساس قرارداد تسهيلات")]
        public decimal? GovRemainOrgAm { get; set; }

        [Description("سود مانده تعهد دولت براساس قرارداد تسهيلات")]
        public decimal? GovRemainBnftAm { get; set; }

        [Description("سود مانده بدهی سررسيد شده و پرداخت نشده قبل از 2 ماه (مانده تحت‌نظر)")]
        public decimal? WatchBnftAm { get; set; }

        [Description("اصل مانده بدهی سررسيد شده و پرداخت نشده قبل از 2 ماه(مانده تحت نظر)")]
        public decimal? WatchOrgAm { get; set; }

        [Description("تعداد کل اقساط سررسید شده پرداخت نشده")]
        public string NotPaidCount { get; set; }

        [Description("مبلغ کل اقساط سررسید شده پرداخت نشده")]
        public decimal? NotPaidAm { get; set; }

        [Description("تعداد اقساط باقيمانده (سررسيد نشده)")]
        public string RemainedCount { get; set; }

        [Description("مبلغ اقساط باقيمانده (سررسيد نشده)")]
        public decimal? RemainedAm { get; set; }        
    }
}
