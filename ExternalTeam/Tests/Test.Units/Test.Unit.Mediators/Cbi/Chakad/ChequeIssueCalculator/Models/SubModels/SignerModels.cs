using Test.Unit.Mediators.Cbi.Chakad.ChequeIssueCalculator.Extensions;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeIssueCalculator.Models.SubModels
{
    public class InputSignerTest
    {
        public string SignerNationalCode { get; set; }

        public string SignGrantorNationalCode { get; set; }

        public int LegalStamp { get; set; }
    }

    public class OutputSignerTest
    {
        public OutputChequeSignerTest Signer { get; set; }

        public OutputSignGrantorTest SignGrantor { get; set; }

        public int LegalStamp { get; set; }

        public static OutputSignerTest Set(InputSignerTest inputSigner, OutputChequeSignerTest outputChequeSigner, OutputSignGrantorTest outputSignGrantor)
        {
            if (inputSigner == null)
                return null;

            return new OutputSignerTest()
            {
                Signer = outputChequeSigner,
                SignGrantor = outputSignGrantor,
                LegalStamp = inputSigner.LegalStamp
            };
        }
    }

    public class OutputChequeSignerTest
    {
        public string Name { get; set; }

        public string IdCode { get; set; }

        public int IdType { get; set; }

        public string ShahabId { get; set; }

        public static OutputChequeSignerTest Set(SearchCustomerByNumberResultDataTest resultData)
        {
            if (resultData == null)
                return null;

            return new OutputChequeSignerTest()
            {
                Name = resultData.FirstName + " " + resultData.LastName,
                IdCode = resultData.NationalCode,
                IdType = resultData.CustomerType.ToIdType(),
                ShahabId = resultData.Shahab
            };
        }
    }

    public class OutputSignGrantorTest
    {
        public string Name { get; set; }

        public string IdCode { get; set; }

        public int IdType { get; set; }

        public string ShahabId { get; set; }

        public static OutputSignGrantorTest Set(SearchCustomerByNumberResultDataTest resultData)
        {
            if (resultData == null)
                return null;

            return new OutputSignGrantorTest()
            {
                Name = resultData.FirstName + " " + resultData.LastName,
                IdCode = resultData.NationalCode,
                IdType = resultData.CustomerType.ToIdType(),
                ShahabId = resultData.Shahab
            };
        }
    }
}
