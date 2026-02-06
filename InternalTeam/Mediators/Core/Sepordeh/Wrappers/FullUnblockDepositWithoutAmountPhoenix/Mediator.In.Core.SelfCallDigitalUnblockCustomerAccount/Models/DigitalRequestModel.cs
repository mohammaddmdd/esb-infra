using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.SelfCallDigitalUnblockCustomerAccount.Models
{
    public class DigitalRequestModel
    {
        public DigitalRequestModel(InputRequestModel inputRequestModel)
        {
            TransactionId = inputRequestModel.TransactionId;
            Iban = inputRequestModel.Iban;
            Organization = inputRequestModel.OrganizationCode.ToSafeInt();
            BlockId = inputRequestModel.TraceNumber;
            LetterTitle = inputRequestModel.LetterTitle;
            LetterNumber = inputRequestModel.LetterNumber;
            BlockLetterNumber = inputRequestModel.RelatedLetterNumber;
            LetterDate = inputRequestModel.LetterDate;
            LetterDescription = inputRequestModel.LetterContext;
            LetterCause = inputRequestModel.LetterCauseCode;
            LetterFileAddress = inputRequestModel.LetterFileAddress;
            Port = inputRequestModel.Port;
        }

        public string TransactionId { get; set; }
        public string Iban { get; set; }
        public int Organization { get; set; }
        public string BlockId { get; set; }
        public string LetterTitle { get; set; }
        public string LetterNumber { get; set; }
        public string BlockLetterNumber { get; set; }
        public string LetterDate { get; set; }
        public string LetterDescription { get; set; }
        public string LetterCause { get; set; }
        public string LetterFileAddress { get; set; }
        public int UnblockOrganization { get; set; }
        public string Port { get; set; }
        public long TrackingCode { get; set; }
    }
}