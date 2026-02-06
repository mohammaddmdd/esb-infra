using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.ComponentModel;

namespace Mediator.Ex.SamaCheque.EstelamChequeDetails.Models.SubModels
{
    public class ChequeResponse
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

    public class ChequeResult
    {
        public string IDCHQ { get; set; }

        public string CDBNK { get; set; }

        public string CDSHB { get; set; }

        public string DESC { get; set; }

        public string ACCNTNO { get; set; }

        public string NOCHQ { get; set; }

        public string AMCHQ { get; set; }

        public string DTCHQ { get; set; }

        public string BCKDTCHQ { get; set; }

        public string CDARZ { get; set; }

        public string CONVRATE { get; set; }

        public static ChequeResult Create(ChequeResponse response)
        {
            if (response is null)
                return null;

            return new ChequeResult
            {
                ACCNTNO = response.IBAN,
                AMCHQ = response.Amount.ToSafeString(),
                BCKDTCHQ = response.BouncedDate,
                CDARZ = response.CurrencyCode,
                CDBNK = response.BankCode.ToSafeString(),
                CDSHB = response.BranchOrigin,
                CONVRATE = response.CurrencyRate.ToSafeString(),
                DESC = response.OriginBranchName,
                DTCHQ = response.DeadlineDate,
                IDCHQ = response.IdCheque.ToSafeString(),
                NOCHQ = response.Serial
            };
        }
    }
}
