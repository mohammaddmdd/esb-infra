namespace Test.Unit.Mediators.Cbi.Pichak.InquiryTransfer.Models
{
    public class TestOutputRequest
    {
        public string shahabId { get; set; }

        public string sayadId { get; set; }

        public string idCode { get; set; }

        public int idType { get; set; }


        public static TestOutputRequest Set(TestInputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            return new TestOutputRequest
            {
                idCode = inputRequest.IdCode,
                idType = inputRequest.IdType,
                sayadId = inputRequest.SayadId,
                shahabId = inputRequest.ShahabId
            };
        }
    }
}
