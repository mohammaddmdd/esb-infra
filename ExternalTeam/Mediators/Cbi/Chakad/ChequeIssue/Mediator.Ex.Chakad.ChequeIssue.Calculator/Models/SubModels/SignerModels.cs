using Mediator.Ex.Chakad.ChequeIssue.Calculator.Extensions;

namespace Mediator.Ex.Chakad.ChequeIssue.Calculator.Models.SubModels
{
    public class InputSigner
    {
        public string SignerNationalCode { get; set; }

        public string SignGrantorNationalCode { get; set; }

        public int LegalStamp { get; set; }
    }

    public class OutputSigner
    {
        public OutputChequeSigner Signer { get; set; }

        public OutputSignGrantor SignGrantor { get; set; }

        public int LegalStamp { get; set; }

        public static OutputSigner Set(InputSigner inputSigner, OutputChequeSigner outputChequeSigner, OutputSignGrantor outputSignGrantor)
        {
            if (inputSigner == null)
                return null;

            return new OutputSigner()
            {
                Signer = outputChequeSigner,
                SignGrantor = outputSignGrantor,
                LegalStamp = inputSigner.LegalStamp
            };
        }
    }

    public class OutputChequeSigner
    {
        public string Name { get; set; }

        public string IdCode { get; set; }

        public int IdType { get; set; }

        public string ShahabId { get; set; }

        public static OutputChequeSigner SetRealCustomer(SearchCustomerByNumberResultData resultData)
        {
            if (resultData == null)
                return null;

            return new OutputChequeSigner()
            {
                Name = resultData.FirstName + " " + resultData.LastName,
                IdCode = resultData.NationalCode,
                IdType = resultData.CustomerType.ToIdType(),
                ShahabId = resultData.Shahab
            };
        }

        public static OutputChequeSigner SetLegalCustomer(SearchCustomerByNumberResultData resultData)
        {
            if (resultData == null)
                return null;

            return new OutputChequeSigner()
            {
                Name = resultData.Name,
                IdCode = resultData.NationalCode,
                IdType = resultData.CustomerType.ToIdType(),
                ShahabId = resultData.Shahab
            };
        }
    }

    public class OutputSignGrantor
    {
        public string Name { get; set; }

        public string IdCode { get; set; }

        public int IdType { get; set; }

        public string ShahabId { get; set; }

        public static OutputSignGrantor SetRealCustomer(SearchCustomerByNumberResultData resultData)
        {
            if (resultData == null)
                return null;

            return new OutputSignGrantor()
            {
                Name = resultData.FirstName + " " + resultData.LastName,
                IdCode = resultData.NationalCode,
                IdType = resultData.CustomerType.ToIdType(),
                ShahabId = resultData.Shahab
            };
        }

        public static OutputSignGrantor SetLegalCustomer(SearchCustomerByNumberResultData resultData)
        {
            if (resultData == null)
                return null;

            return new OutputSignGrantor()
            {
                Name = resultData.Name,
                IdCode = resultData.NationalCode,
                IdType = resultData.CustomerType.ToIdType(),
                ShahabId = resultData.Shahab
            };
        }
    }
}
