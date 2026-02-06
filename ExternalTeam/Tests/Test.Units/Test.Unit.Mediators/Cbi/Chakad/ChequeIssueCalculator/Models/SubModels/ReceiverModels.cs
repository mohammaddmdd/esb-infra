namespace Test.Unit.Mediators.Cbi.Chakad.ChequeIssueCalculator.Models.SubModels
{
    public class InputReceiverTest
    {
        public string Name { get; set; }

        public string IdCode { get; set; }

        public int IdType { get; set; }

        public string ShahabId { get; set; }
    }

    public class OutputReceiverTest
    {
        public string Name { get; set; }

        public string IdCode { get; set; }

        public int IdType { get; set; }

        public string ShahabId { get; set; }

        public static OutputReceiverTest Set(InputReceiverTest inputReceiver)
        {
            if (inputReceiver == null)
                return null;

            return new OutputReceiverTest()
            {
                ShahabId = inputReceiver.ShahabId,
                Name = inputReceiver.Name,
                IdCode = inputReceiver.IdCode,
                IdType = inputReceiver.IdType
            };
        }
    }
}
