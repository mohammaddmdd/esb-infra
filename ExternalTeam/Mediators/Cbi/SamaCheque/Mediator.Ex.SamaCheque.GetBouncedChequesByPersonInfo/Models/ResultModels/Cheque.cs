using System.Linq;
using System.ComponentModel;
using System.Collections.Generic;
using Mediator.Ex.SamaCheque.GetBouncedChequesByPersonInfo.Models.ResponseModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.SamaCheque.GetBouncedChequesByPersonInfo.Models.ResultModels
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

        internal static List<Cheque> Create(Cheques cheques)
        {
            if (cheques == null || cheques.BouncedChequeCustomerModel == null || !cheques.BouncedChequeCustomerModel.Any())
                return null;

            var chequeList = new List<Cheque>();
            foreach (var cheque in cheques.BouncedChequeCustomerModel)
            {
                chequeList.Add(new Cheque
                {
                    Amount = cheque.Amount?.ToSafeDecimal() ?? null,
                    BankCode = cheque.BankCode?.ToSafeInt() ?? null,
                    BouncedAmount = cheque.BouncedAmount?.ToSafeDecimal() ?? null,
                    BouncedBranchName = cheque.BouncedBranchName,
                    BouncedDate = cheque.BouncedDate,
                    BouncedReason = cheque.BouncedReason?.Int,
                    BranchBounced = cheque.BranchBounced,
                    BranchOrigin = cheque.BranchOrigin,
                    ChannelKind = cheque.ChannelKind?.ToSafeInt() ?? null,
                    CurrencyCode = cheque.CurrencyCode,
                    CurrencyRate = cheque.CurrencyRate?.ToSafeDecimal() ?? null,
                    CustomerType = cheque.CustomerType?.ToSafeInt() ?? null,
                    DeadlineDate = cheque.DeadlineDate,
                    IBAN = cheque.IBAN,
                    IdCheque = cheque.IdCheque?.ToSafeLong() ?? null,
                    OriginBranchName = cheque.OriginBranchName,
                    Serial = cheque.Serial?.Trim(),
                });
            }
            return chequeList;

        }
    }
}
