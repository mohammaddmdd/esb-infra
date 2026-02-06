using Mediator.Dgt.ModernBanking.VBank.SearchDetails.Models.ResponseModels;

namespace Mediator.Dgt.ModernBanking.VBank.SearchDetails.Models.ResultModels
{
    public class ResultPromissoryRequirement
    {
        public long UniqueNumber { get; set; }
        public string Amount { get; set; }
        public int GuarantorCount { get; set; }
        public string DueDate { get; set; }
        public string ReceiverName { get; set; }
        public string ReceiverIdCode { get; set; }
        public int ReceiverIdType { get; set; }
        public string Description { get; set; }

        public static ResultPromissoryRequirement Create(ResponsePromissoryRequirement data)
        {
            if (data == null)
                return null;

            return new ResultPromissoryRequirement
            {
                UniqueNumber = data.UniqueNumber,
                Amount = data.Amount,
                GuarantorCount = data.GuarantorCount,
                DueDate = data.DueDate,
                ReceiverName = data.ReceiverName,
                ReceiverIdCode = data.ReceiverIdCode,
                ReceiverIdType = data.ReceiverIdType,
                Description = data.Description
            };
        }
    }
}
