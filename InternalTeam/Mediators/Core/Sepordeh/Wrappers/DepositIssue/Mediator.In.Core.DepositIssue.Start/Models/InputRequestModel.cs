using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System.ComponentModel;

namespace Mediator.In.Core.DepositIssue.Start.Models
{
    public class InputRequestModel : TransactionalRequestModel
    {
        [Description("شماره حساب مقصد (حساب مشتری)")]
        public string DestinationDepositNumber { get; set; }

        [Description("مبلغ")]
        public long Amount { get; set; }

        [Description("توضیح سپرده مقصد (حساب مشتری)")]
        public string DestinationDepositComment { get; set; }

        public string BranchCode { get; set; }

        public string Comment => "سند واریز به سپرده - داخلی" + (!string.IsNullOrWhiteSpace(BranchCode) ? " - " + $"شعبه {BranchCode}" : "");

        public List<Detail> SourceSystemMetaData { get; set; }
        public List<Detail> DestSystemMetaData { get; set; }
    }

    public class Detail
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }
}

