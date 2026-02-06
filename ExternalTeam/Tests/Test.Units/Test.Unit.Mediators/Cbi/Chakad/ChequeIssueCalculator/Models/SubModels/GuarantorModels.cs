namespace Test.Unit.Mediators.Cbi.Chakad.ChequeIssueCalculator.Models.SubModels
{
    public class InputGuarantorTest
    {
        public string Name { get; set; }

        public string IdCode { get; set; }

        public int IdType { get; set; }

        public string ShahabId { get; set; }
    }

    public class OutputGuarantorTest
    {
        public string Name { get; set; }

        public string IdCode { get; set; }

        public int IdType { get; set; }

        public string ShahabId { get; set; }

        public static OutputGuarantorTest Set(InputGuarantorTest inputGuarantor)
        {
            if (inputGuarantor == null)
                return null;

            return new OutputGuarantorTest()
            {
                IdCode = inputGuarantor.IdCode,
                IdType = inputGuarantor.IdType,
                Name = inputGuarantor.Name,
                ShahabId = inputGuarantor.ShahabId
            };
        }
    }
}
