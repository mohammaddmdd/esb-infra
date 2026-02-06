
namespace Mediator.Shaparak.PayaTransferInquiry.End.Models
{
    public class OutputRequest
    {
        public string SourceDepositNumberOrIban { get; set; }

        public string TransactionNumber { get; set; }

        public string FromTransactionDate { get; set; }

        public string ToTransactionDate { get; set; }

        public string FromAmount { get; set; }

        public string ToAmount { get; set; }

        public string FromDate { get; set; }

        public string ToDate { get; set; }

        public string FromTime { get; set; }
        
        public string ToTime { get; set; }

        public string FirstResult { get; set; }

        public string MaxResult { get; set; }

        public static OutputRequest CreateWithDepositNumber(InputRequest inputRequest,
                    string sourceIban,
                    string fromDoDate,
                    string toDoDate,
                    string fromRegistrationDate,
                    string toRegistrationDate,
                    string fromRegisterTime,
                    string toRegisterTime,
                    string firstResult
            )
        {
            if (inputRequest is null)
                return null;
            return new OutputRequest
            {
                FirstResult = firstResult,
                FromAmount = inputRequest.FromAmount,
                ToAmount = inputRequest.ToAmount,
                SourceDepositNumberOrIban = sourceIban,
                MaxResult = inputRequest.MaxResult,
                FromTransactionDate = fromDoDate,
                ToTransactionDate = toDoDate,
                FromDate= fromRegistrationDate,
                ToDate=toRegistrationDate,
                FromTime=fromRegisterTime,
                ToTime=toRegisterTime
            };
        }

        public static OutputRequest CreateWithTransactionNumber(InputRequest inputRequest,
            string endToEndId,
            string fromDoDate,
            string toDoDate,
            string fromRegistrationDate, 
            string toRegistrationDate,
            string fromRegisterTime,
            string toRegisterTime,
            string firstResult)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest
            {
                FirstResult = firstResult,
                FromAmount = inputRequest.FromAmount,
                ToAmount = inputRequest.ToAmount,
                TransactionNumber = endToEndId,
                MaxResult = inputRequest.MaxResult,
                FromTransactionDate = fromDoDate,
                ToTransactionDate = toDoDate,
                FromDate = fromRegistrationDate,
                ToDate = toRegistrationDate,
                FromTime = fromRegisterTime,
                ToTime = toRegisterTime
            };
        }
    }
}
