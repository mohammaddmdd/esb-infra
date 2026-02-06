using Test.Unit.Mediators.Cbi.Chakad.ChequeIssueCalculator.Models.SubModels;
using Test.Unit.Mediators.Cbi.Chakad.ChequeIssueCalculator.Models;
using System.Collections.Generic;
using System.Linq;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeIssueCalculator.Models
{
    public class ChequeIssueOutputRequestTest
    {
        public OutputChequeTest Cheque { get; set; }

        public OutputSignTest Sign { get; set; }

        public static ChequeIssueOutputRequestTest Set(InputRequestTest inputRequest, List<OutputAccountOwnerTest> accountOwners, List<OutputSignerTest> signers, string signerShahabId, string signerOrganizationShahabId)
        {
            return new ChequeIssueOutputRequestTest()
            {
                Cheque = OutputChequeTest.Set(inputRequest, accountOwners, signers),
                Sign = OutputSignTest.Set(inputRequest, signerShahabId, signerOrganizationShahabId)
            };
        }
    }

    public class CachedOutputRequestTest
    {
        public ChequeIssueOutputRequestTest ChequeIssueInputRequest { get; set; }
        public Dictionary<string, string> RequestHeaders { get; set; }

        public static CachedOutputRequestTest Set(ChequeIssueOutputRequestTest chequeIssueRequest, Dictionary<string, string[]> requestHeaders, List<string> chakadHeaders)
        {
            var outputRequest = new CachedOutputRequestTest()
            {
                ChequeIssueInputRequest = chequeIssueRequest,
                RequestHeaders = new Dictionary<string, string>()
            };

            foreach (var item in chakadHeaders)
            {
                var header = requestHeaders.Where(x => x.Key == item).FirstOrDefault();
                if (header.Key != null)
                    outputRequest.RequestHeaders.Add(header.Key, header.Value.FirstOrDefault());
            }

            return outputRequest;
        }
    }

    public class DigitalSignatureOutputRequestTest
    {
        public string RequestId { get; set; }
        public string Owner { get; set; }
        public string Holder { get; set; }
        public string CertificateProfileTypeId { get; set; }
        public string CertificateAlias { get; set; }
        public string DataToBeSigned { get; set; }
        public string DataToBeDisplayed { get; set; }
        public string CallbackUrl { get; set; }
        public bool InstantCallback { get; set; }

        public static DigitalSignatureOutputRequestTest Set(InputRequestTest inputRequest, string callbackUrl, string displayData, string tbs)
        {
            if (inputRequest == null)
                return null;

            return new DigitalSignatureOutputRequestTest()
            {
                CertificateProfileTypeId = inputRequest.CertificateProfileTypeId,
                Holder = inputRequest.Holder,
                Owner = inputRequest.Owner,
                RequestId = inputRequest.RequestId,
                CallbackUrl = callbackUrl,
                DataToBeDisplayed = displayData,
                DataToBeSigned = tbs,
                InstantCallback = true
            };
        }
    }
}
