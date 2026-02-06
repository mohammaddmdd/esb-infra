using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.InquiryPayaWithTransactionId.Order.Models
{
    public class OutputRequestModel
    {
        public string TransactionId { get; set; }
        public string TransactionCode { get; set; }
        public string TransactionNumber { get; set; }
        public bool InquirayPayaWithTransactionId { get; set; }

        public static string Create(InputRequestModel inputRequestModel)
        {
            return new OutputRequestModel()
            {
                TransactionId = inputRequestModel.TransactionId,
                TransactionCode = inputRequestModel.TransactionCode,
                TransactionNumber = inputRequestModel.EndToEndId,
                InquirayPayaWithTransactionId = true
            }.ToSafeJson();
        }
    }
}
