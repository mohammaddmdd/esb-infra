
namespace Test.Unit.Mediators.Cbi.Pichak.IssuerInquiry.Models
{
    public class OutputRequestTest
    {
        public string SayadId { get; set; }
        public string ShahabId { get; set; }
        public string IdCode { get; set; }
        public int IdType { get; set; }
        public static OutputRequestTest Create(InputRequestTest inputRequestTest)
        {
            return new OutputRequestTest()
            {
                SayadId = inputRequestTest.SayadId,
                ShahabId = inputRequestTest.ShahabId,
                IdCode = inputRequestTest.IdCode,
                IdType = inputRequestTest.IdType
            };
        }
    }
}
