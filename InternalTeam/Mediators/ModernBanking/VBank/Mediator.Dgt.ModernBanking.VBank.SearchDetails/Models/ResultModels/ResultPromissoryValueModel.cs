using Mediator.Dgt.ModernBanking.VBank.SearchDetails.Models.ResponseModels;

namespace Mediator.Dgt.ModernBanking.VBank.SearchDetails.Models.ResultModels
{
    public class ResultPromissoryValue
    {
        public long UniqueNumber { get; set; }
        public long RecordVersion { get; set; }
        public int Status { get; set; }
        public string Iban { get; set; }
        public string RequestId { get; set; }
        public string PromissoryId { get; set; }
        public string AssuranceSerial { get; set; }
        public List<ResultPromissoryValueGuarantor> Guarantors { get; set; }

        public static ResultPromissoryValue Create(ResponsePromissoryValue data)
        {
            if (data == null)
                return null;

            return new ResultPromissoryValue
            {
                UniqueNumber = data.UniqueNumber,
                RecordVersion = data.RecordVersion,
                Status = data.Status,
                Iban = data.Iban,
                RequestId = data.RequestId,
                PromissoryId = data.PromissoryId,
                AssuranceSerial = data.AssuranceSerial,
                Guarantors = ResultPromissoryValueGuarantor.Create(data.Guarantors)
            };
        }
    }
}
