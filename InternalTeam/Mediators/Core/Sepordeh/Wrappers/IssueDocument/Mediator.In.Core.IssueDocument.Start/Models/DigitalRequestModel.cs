using Mediator.In.Core.IssueDocument.Start.Validator;
using System.Linq;

namespace Mediator.In.Core.IssueDocument.Start.Models
{
    public class DigitalRequestModel
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; }
        public string ToolCode { get; set; }
        public string DestinationToolId { get; set; }
        public string TransactionId { get; set; }
        public string SourceDepositNumber { get; set; }
        public string SourceIban { get; set; }
        public string PodToken { get; set; }
        public string GuildCode { get; set; }
        public string Wallet { get; set; }
        public string PaymentId { get; set; }
        public string DetailType { get; set; }



        public static DigitalRequestModel CreateRequestModel(InputRequestModel inputRequestModel,string podToken)
        {
            string firstName = "", lastName = "", destAccountNumber = "", srcAccountNumber = "", srcIban = "";
            decimal amount = 0;

            CommonHelper.SetDigitalParams(inputRequestModel, ref firstName, ref lastName, ref destAccountNumber, ref srcAccountNumber, ref srcIban,ref amount);
            srcIban = srcIban.ToLower().Contains("ir") ? srcIban.ToLower().Replace("ir", "") : srcIban;
            
            return new DigitalRequestModel
            {
                TransactionId = inputRequestModel.TransactionId,
                FirstName = firstName,
                LastName = lastName,
                Amount = amount,
                Currency = string.IsNullOrEmpty(inputRequestModel.DocumentItem?.Select(x => x.IsoCode).Where(x=> x != null).FirstOrDefault()) ? "IRR" : inputRequestModel.DocumentItem?.Select(x => x.IsoCode).Where(x => x != null).FirstOrDefault(),
                ToolCode = "SETTLEMENT_TOOL_DEPOSIT",
                DestinationToolId = destAccountNumber,
                SourceDepositNumber = srcAccountNumber,
                SourceIban = srcIban,
                PodToken = podToken,
                GuildCode = inputRequestModel.GuildCode,
                Wallet = inputRequestModel.Wallet,
                PaymentId = inputRequestModel.TransferBillNumber,
                DetailType = CommonHelper.GetCompleteSettlementDetailType(inputRequestModel.CauseTypeCode),
            };
        }
    }
}