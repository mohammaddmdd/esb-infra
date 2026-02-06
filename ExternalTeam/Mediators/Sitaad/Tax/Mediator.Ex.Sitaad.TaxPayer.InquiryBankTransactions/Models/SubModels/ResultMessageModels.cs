namespace Mediator.Ex.Sitaad.Tax.InquiryBankTransactions.Models.SubModels
{
    public class ResultMessage
    {
        public long? MessageId { get; set; }

        public string Message { get; set; }

        public static ResultMessage Set(ResponseMessage responseMessage)
        {
            if (responseMessage is null)
                return null;

            return new ResultMessage 
            { 
                MessageId = responseMessage.MessageId,
                Message = responseMessage.Message 
            };
        }
    }
}
