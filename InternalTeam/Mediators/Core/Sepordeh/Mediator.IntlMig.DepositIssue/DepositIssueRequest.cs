using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Infra.DependencyInjector.Core;
using System.ComponentModel;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Options;

namespace Mediator.IntlMig.DepositIssue
{
    public class DepositIssueRequest : TransactionalRequestModel
    {
        [Description("شماره حساب مقصد (حساب مشتری)")]
        public string DestinationDepositNumber { get; set; }

        [Description("مبلغ")]
        public long Amount { get; set; }

        [Description("توضیح سپرده مقصد (حساب مشتری)")]
        public string DestinationDepositComment { get; set; }

        public string BranchCode { get; set; }

        public string Comment => "سند واریز به سپرده - داخلی" + (!string.IsNullOrWhiteSpace(BranchCode) ? " - " + $"شعبه {BranchCode }" : "");

        public string ItemComment
        {
            get
            {
                var srcDepNumber = GetSrcDepositNumber().Result;
                StringBuilder comment = new StringBuilder();
                comment.Append($"برداشت مبلغ {Amount} ریال از {srcDepNumber.GetDocumentType().faName} {GetSrcDepositNumber().Result} و واریز به {DestinationDepositNumber.GetDocumentType().faName} {DestinationDepositNumber}");
                comment.Append($" # واریز مبلغ {Amount} ریال به {DestinationDepositNumber.GetDocumentType().faName}  {DestinationDepositNumber}");
                if (!string.IsNullOrWhiteSpace(DestinationDepositComment))
                {
                    comment.Append($" - {DestinationDepositComment}");
                }
                return comment.ToString();
            }
        }
        public async Task<string> GetSrcDepositNumber()
        {
            return SystemSettings.RequestManagerOptions.MediatorOptions["FacilityWithdrawalAccount"];
        }
    }
}
