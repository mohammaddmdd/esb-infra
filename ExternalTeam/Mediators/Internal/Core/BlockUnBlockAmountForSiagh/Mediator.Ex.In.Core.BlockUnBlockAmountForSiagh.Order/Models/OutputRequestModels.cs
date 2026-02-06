using Mediator.Ex.In.Core.BlockUnBlockAmountForSiagh.Order.Shared;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.In.Core.BlockUnBlockAmountForSiagh.Order.Models
{
    public class OutputRequest
    {
        public string DepositNumber { get; set; }

        public string LetterReceiptDate { get; set; }

        public string LetterTitle { get; set; }

        public string LetterContext { get; set; }

        public string LetterNumber { get; set; }

        public string LetterDate { get; set; }

        public string DeadlineDate { get; set; }

        public string LetterCause { get; set; }

        public string SwiftCode { get; set; }

        public bool Haspassword { get; set; }

        public string Password { get; set; }

        public string TransactionId { get; set; }

        public int? PersonType { get; set; }

        public int? Organization { get; set; }

        public string PersonCode { get; set; }

        public long? TrackingCode { get; set; }
    }

    public class OutputRequestUnblock : OutputRequest
    {
        public string RelatedLetterNumber { get; set; }

        public string BlockLetterNumber { get; set; }

        public decimal? CanceledBlockAmounts { get; set; }

        public Port UnblockPort { get; set; } = 0;

        public string ContextImage { get; set; }

        public string InprogressKey { get; set; }

        public static OutputRequestUnblock Create(
            InputRequest inputRequest,
            string transactionId,
            decimal? canceledBlockAmounts,
            string letterReceiptDate,
            string letterTitle,
            string letterContext,
            string letterDate,
            string deadlineDate,
            string letterCause,
            string contextImage,
            string swiftCode,
            bool hasPassword,
            string password,
            long? trackingCode,
            string inprogressKey
            )
        {
            if (inputRequest == null)
                return null;

            return new OutputRequestUnblock
            {
                DepositNumber = $"IR{inputRequest.AccountNumber}",
                LetterNumber = inputRequest.LetterNumber,
                CanceledBlockAmounts = canceledBlockAmounts,
                PersonType = inputRequest.PersonType.ToSafeInt(),
                PersonCode = inputRequest.PersonCode,
                BlockLetterNumber = inputRequest.BlockLetterNumber,
                TransactionId = transactionId,
                Organization = inputRequest.Organization.ToSafeInt(),
                LetterReceiptDate = letterReceiptDate,
                LetterTitle = letterTitle,
                LetterContext = letterContext,
                LetterDate = letterDate,
                DeadlineDate = deadlineDate,
                LetterCause = letterCause,
                ContextImage = contextImage,
                SwiftCode = swiftCode,
                Haspassword = hasPassword,
                Password = password,
                UnblockPort = Port.Siagh,
                TrackingCode = trackingCode,
                RelatedLetterNumber = inputRequest.BlockLetterNumber,
                InprogressKey = inprogressKey
            };
        }
    }

    public class OutputRequestBlock : OutputRequest
    {
        public decimal? BlockAmounts { get; set; }

        public Port BlockPort { get; set; } = 0;

        public static OutputRequestBlock Create(
            InputRequest inputRequest,
            string transactionId,
            string letterReceiptDate,
            string letterTitle,
            string letterContext,
            string letterDate,
            string deadlineDate,
            string letterCause,
            string swiftCode,
            bool hasPassword,
            string password,
            long? trackingCode
            )
        {
            if (inputRequest == null)
                return null;

            return new OutputRequestBlock
            {
                TransactionId = transactionId,
                DepositNumber = $"IR{inputRequest.AccountNumber}",
                BlockAmounts = inputRequest.BlockAmount,
                LetterNumber = inputRequest.LetterNumber,
                PersonType = inputRequest.PersonType.ToSafeInt(),
                PersonCode = inputRequest.PersonCode,
                Organization = inputRequest.Organization.ToSafeInt(),
                LetterReceiptDate = letterReceiptDate,
                LetterTitle = letterTitle,
                LetterContext = letterContext,
                LetterDate = letterDate,
                DeadlineDate = deadlineDate,
                LetterCause = letterCause,
                SwiftCode = swiftCode,
                Haspassword = hasPassword,
                Password = password,
                BlockPort = Port.Siagh,
                TrackingCode = trackingCode
            };
        }
    }
}
