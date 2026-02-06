using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.ComponentModel;

namespace Mediator.In.Core.WithdrawIssue.Start.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [Description("شماره سپرده مبدا (حساب مشتری)")]
        public string SourceDepositNumber { get; set; }

        public string TransactionId { get; set; }

        [Description("مبلغ")]
        public long Amount { get; set; }

        [Description("توضیح سپرده مبدا (حساب مشتری)")]
        public string SourceDepositComment { get; set; }

        public string BranchCode { get; set; }

        public string Comment => $"سند برداشت از {SourceDepositNumber.GetDocumentType().faName}" + (!string.IsNullOrWhiteSpace(BranchCode) ? " - " + $"شعبه {BranchCode}" : "");

        public List<Detail> SystemMetaData { get; set; }
    }
}
