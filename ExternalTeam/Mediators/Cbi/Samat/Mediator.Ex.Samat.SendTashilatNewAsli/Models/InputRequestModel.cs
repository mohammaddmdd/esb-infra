using System.ComponentModel;

namespace Mediator.Ex.Samat.SendTashilatNewAsli.Models
{
    public class InputRequest
    {
        [Description("شماره پیگیری")]        
        public string RequestNum { get; set; } 

        [Description("تاریخ تنظیم قرارداد")]        
        public string GhrDate { get; set; } 

        [Description("تاریخ سررسید نهایی")]        
        public string LastMatDate { get; set; } 

        [Description("تاریخ اولین سررسید")]        
        public string FirstMatDate { get; set; } 

        [Description("کد ارز")]        
        public string ArzCode { get; set; } 

        [Description("نرخ ارز")]        
        public string ArzRate { get; set; } 

        [Description("مبلغ اصل")]        
        public string OriginalAm { get; set; } 

        [Description("مبلغ سود")]        
        public string BenefitAm { get; set; } 

        [Description("نرخ سود")]        
        public string BenefitRate { get; set; } 

        [Description("مبلغ تعهد دولت از سود")]        
        public string GovermentAm { get; set; } 

        [Description("مبلغ تعهد بانک")]        
        public string BankThdAm { get; set; } 

        [Description("نوع عقد تسهیلات")]        
        public string GhrType { get; set; } 

        [Description("نوع تسهیلات ارزی")]        
        public string ArzTasType { get; set; } 

        [Description("امهال")]        
        public string EstemhalType { get; set; } 

        [Description("تاریخ امهال")]        
        public string EstemhalDate { get; set; } 

        [Description("مبلغ کارمزد")]
        public decimal? FeeAmount { get; set; } 

        [Description("مبلغ سود تعهد دولت براساس قرارداد تسهيلات")]
        public decimal? GovBenefitAm { get; set; } 

        [Description("مبلغ اصل تعهد دولت براساس قرارداد تسهيلات")]
        public decimal? GovOriginalAm { get; set; } 

    }
}
