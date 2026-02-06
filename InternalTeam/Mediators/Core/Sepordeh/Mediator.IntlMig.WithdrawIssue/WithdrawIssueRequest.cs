using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Infra.DependencyInjector.Core;
using System.ComponentModel;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.IntlMig.WithdrawIssue
{
    public class WithdrawIssueRequest
    {

        [Description("شماره سپرده مبدا (حساب مشتری)")]
        public string SourceDepositNumber { get; set; }
        public string TransactionId { get; set; }

        [Description("مبلغ")]
        public long Amount { get; set; }

        [Description("توضیح سپرده مبدا (حساب مشتری)")]
        public string SourceDepositComment { get; set; }
        public string BranchCode { get; set; }

        public string Comment => $"سند برداشت از {SourceDepositNumber.GetDocumentType().faName}" + (!string.IsNullOrWhiteSpace(BranchCode) ? " - " + $"شعبه {BranchCode }" : "");

        public string ItemComment
        {
            get
            {
                var destDepositNum = DestinationDepositNumber().Result;

                StringBuilder comment = new StringBuilder();
                comment.Append($"برداشت مبلغ {Amount} ریال از {SourceDepositNumber.GetDocumentType().faName} {SourceDepositNumber} و واریز به {destDepositNum.GetDocumentType().faName} {DestinationDepositNumber().Result}");
                comment.Append($" # برداشت مبلغ {Amount}  ریال از {SourceDepositNumber.GetDocumentType().faName}  {SourceDepositNumber}");
                if (!string.IsNullOrWhiteSpace(SourceDepositComment))
                {
                    comment.Append($" - {SourceDepositComment}");
                }
                return comment.ToString();
            }
        }

        public async Task<string> DestinationDepositNumber()
        {
            return SystemSettings.RequestManagerOptions.MediatorOptions["FacilityDepositAccount"];
        }
    }
}
