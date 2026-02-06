
namespace Test.Unit.Mediators.Cbi.Chakad.CustomerInquiryStatus.Models.SubModels
{
    public class ActivationStatusResponseTest
    {
        public string Status { get; set; }
        public string ShahabId { get; set; }
        public string IdCode { get; set; }
        public int? IdType { get; set; }
    }

    public class ActivationStatusResultTest
    {
        public string Status { get; set; }
        public string ShahabId { get; set; }
        public string IdCode { get; set; }
        public int? IdType { get; set; }

        public static ActivationStatusResultTest Set(ActivationStatusResponseTest response)
        {
            if (response == null) return null;

            return new ActivationStatusResultTest
            {
                Status = response.Status,
                ShahabId = response.ShahabId,
                IdCode = response.IdCode,
                IdType = response.IdType
            };
        }
    }
}
