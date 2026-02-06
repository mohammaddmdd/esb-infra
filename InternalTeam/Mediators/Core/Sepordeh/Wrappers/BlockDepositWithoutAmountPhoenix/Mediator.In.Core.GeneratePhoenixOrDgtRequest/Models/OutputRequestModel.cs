using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.GeneratePhoenixOrDgtRequest.Models
{
    public class OutputRequestModel
    {
        public string Iban { get; set; }

        public int? Organization { get; set; }

        public string Currency { get; set; }

        public string Type { get; set; }

        public string TransactionId { get; set; }

        public string LetterTitle { get; set; }

        public string Number { get; set; }

        public string LetterDate { get; set; }

        public string LetterDescription { get; set; }

        public string BlockLetterCause { get; set; }

        public string LetterFileAddress { get; set; }

        public string DueDate { get; set; }

        public string Port { get; set; }


        public static OutputRequestModel CreateRequest(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            return new OutputRequestModel
            {
                TransactionId = inputRequestModel.TransactionId,
                Iban = inputRequestModel.Iban,
                Organization = inputRequestModel.OrganizationCode.ToSafeInt(),
                Currency = inputRequestModel.SwiftCode,
                Type = inputRequestModel.BlockTypeCode,
                LetterTitle = inputRequestModel.LetterTitle,
                Number = inputRequestModel.LetterNumber,
                LetterDate = inputRequestModel.LetterDate,
                LetterDescription = inputRequestModel.LetterContext,
                BlockLetterCause = inputRequestModel.LetterCauseCode,
                LetterFileAddress = inputRequestModel.LetterFileAddress,
                DueDate = inputRequestModel.DueDate,
                Port = string.IsNullOrEmpty(inputRequestModel.Port) ? "Pod" : inputRequestModel.Port,
            };
        }
    }
}
