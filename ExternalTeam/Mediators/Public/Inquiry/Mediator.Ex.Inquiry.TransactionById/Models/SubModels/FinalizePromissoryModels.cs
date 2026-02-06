using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Inquiry.TransactionById.Models.SubModels
{
    public class FinalizePromissory
    {
        public long? Status { get; set; }
        public string PromissoryId { get; set; }
        public string MultiSignedPdf { get; set; }
        public string TransactionId { get; set; }
        public string TransactionDate { get; set; }
        public string UserReferenceNumber { get; set; }
        public string TransactionCode { get; set; }

        public static FinalizePromissory Set(FinalizePromissoryResponse response)
        {
            if (response is null) return null;

            return new FinalizePromissory
            {
                TransactionDate = response.TransactionDate != null ? new PersianDateTimeHelper(response.TransactionDate).ToString("yyyy/MM/dd HH:mm:ss") : null,
                MultiSignedPdf = response.MultiSignedPdf,
                PromissoryId = response.PromissoryId,
                Status = response.Status,
                TransactionCode = response.TransactionCode,
                TransactionId = response.TransactionId,
                UserReferenceNumber = response.UserReferenceNumber
            };
        }
    }
}
