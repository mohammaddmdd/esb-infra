using Mediator.Ex.In.Ahkam.AccountUnBlock.Order.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.In.Ahkam.AccountUnBlock.Order.Models
{
    public class OutputRequest
    {
        public string DepositNumber { get; set; }

        public string AccountNumber { get; set; }

        public string LetterReceiptDate { get; set; }

        public string LetterTitle { get; set; }

        public string LetterContext { get; set; }

        public string LetterNumber { get; set; }

        public string LetterDate { get; set; }

        public string DeadlineDate { get; set; }

        public string LetterCause { get; set; }

        public string ContextImage { get; set; }

        public string SwiftCode { get; set; }

        public decimal CanceledBlockAmounts { get; set; }

        public bool Haspassword { get; set; }

        public string Password { get; set; }

        public string TransactionId { get; set; }

        public Port UnblockPort { get; set; } = 0;

        public int? PersonType { get; set; }

        public int? Organization { get; set; }

        public string PersonCode { get; set; }

        public string BlockLetterNumber { get; set; }

        public bool IsReal { get; set; }

        public static OutputRequest Create(InputRequest inputRequest, PureUnblockRequest pureUnblockRequest)
        {
            if (inputRequest == null || pureUnblockRequest == null)
                return null;

            return new OutputRequest
            {
                Organization = inputRequest.Organization.ToSafeInt(),
                LetterNumber = inputRequest.LetterNumber,
                AccountNumber = inputRequest.AccountNumber,
                PersonType = inputRequest.PersonType.ToSafeInt(),
                PersonCode = inputRequest.PersonCode,
                DepositNumber = inputRequest.AccountNumber,
                LetterReceiptDate = pureUnblockRequest.LetterReceiptDate,
                LetterTitle = pureUnblockRequest.LetterTitle,
                LetterDate = pureUnblockRequest.LetterDate,
                DeadlineDate = pureUnblockRequest.DeadlineDate,
                LetterCause = pureUnblockRequest.LetterCause,
                SwiftCode = pureUnblockRequest.SwiftCode,
                BlockLetterNumber = inputRequest.BlockLetterNumber,
                TransactionId = pureUnblockRequest.TransactionId,
                CanceledBlockAmounts = pureUnblockRequest.CanceledBlockAmounts,
                Haspassword = pureUnblockRequest.Haspassword,
                UnblockPort = pureUnblockRequest.UnblockPort,
                LetterContext = pureUnblockRequest.LetterContext,
                ContextImage = pureUnblockRequest.ContextImage,
                Password = pureUnblockRequest.Password,
                IsReal = inputRequest.IsReal,
            };
        }
    }
}
