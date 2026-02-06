using System.Collections.Generic;
using System.ComponentModel;

namespace Mediator.Ex.SamaCheque.EstelmeCheque.Models.SubModels
{
    public class Cheque
    {
        [Description("مبلغ چك")]
        public decimal? Amount { get; set; }

        [Description("کد بانک")]
        public int? BankCode { get; set; }

        [Description("مبلغ برگشتی")]
        public decimal? BouncedAmount { get; set; }

        [Description("نام شعبه برگشت زننده")]
        public string BouncedBranchName { get; set; }

        [Description("تاريخ برگشت")]
        public string BouncedDate { get; set; }

        [Description("دلايل برگشت")]
        public List<int?> BouncedReason { get; set; }

        [Description("كد شعبه برگشت زننده")]
        public string BranchBounced { get; set; }

        [Description("كد شعبه افتتاح كننده")]
        public string BranchOrigin { get; set; }


        [Description("نحوه ارائه چك")]
        public int? ChannelKind { get; set; }

        [Description("کد ارز")]
        public string CurrencyCode { get; set; }

        [Description("نرخ ارز")]
        public decimal? CurrencyRate { get; set; }

        [Description("نوع مشتري")]
        public int? CustomerType { get; set; }

        [Description("تاريخ برگشت")]
        public string DeadlineDate { get; set; }

        [Description("شماره شباي حساب")]
        public string IBAN { get; set; }

        [Description("كد رهگيري چك")]
        public long? IdCheque { get; set; }

        [Description("نام شعبه افتتاح كننده")]
        public string OriginBranchName { get; set; }

        [Description("شماره چك")]
        public string Serial { get; set; }
    }
}
