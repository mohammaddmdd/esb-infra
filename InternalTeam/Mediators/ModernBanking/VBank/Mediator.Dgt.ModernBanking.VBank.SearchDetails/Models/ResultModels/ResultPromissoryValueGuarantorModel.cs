using Mediator.Dgt.ModernBanking.VBank.SearchDetails.Models.ResponseModels;

namespace Mediator.Dgt.ModernBanking.VBank.SearchDetails.Models.ResultModels
{
    public class ResultPromissoryValueGuarantor
    {
        public long UniqueNumber { get; set; }
        public string NationalCode { get; set; }
        public string Name { get; set; }
        public string Iban { get; set; }
        public string RequestId { get; set; }
        public int Status { get; set; }

        public static List<ResultPromissoryValueGuarantor> Create(List<ResponsePromissoryValueGuarantor> data)
        {
            if (data == null || data.Count == 0)
                return null;

            return data
                .Select(guarantor => new ResultPromissoryValueGuarantor
                {
                    UniqueNumber = guarantor.UniqueNumber,
                    NationalCode = guarantor.NationalCode,
                    Name = guarantor.Name,
                    Iban = guarantor.Iban,
                    RequestId = guarantor.RequestId,
                    Status = guarantor.Status
                }).ToList();
        }
    }
}
