using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Pichak.InquiryCheque.Models
{
    public class OutputRequestTest
    {
        public string sayadId { get; set; }
        public string shahabId { get; set; }
        public string idCode { get; set; }
        public int idType { get; set; }
        public static OutputRequestTest Create(InputRequestTest inputRequestTest)
        {
            return new OutputRequestTest()
            {
                sayadId = inputRequestTest.SayadId,
                shahabId = inputRequestTest.ShahabId,
                idCode = inputRequestTest.IdCode,
                idType = inputRequestTest.IdType
            };
        }
    }
}
