using Mediator.Ex.Chakad.ChequeIssue.Calculator.Models.SubModels;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.Chakad.ChequeIssue.Calculator.Models
{
    public class ChequeIssueOutputRequest
    {
        public OutputCheque Cheque { get; set; }

        public OutputSign Sign { get; set; }        

        public static ChequeIssueOutputRequest Set(InputRequest inputRequest, List<OutputAccountOwner> accountOwners, List<OutputSigner> signers, string signerShahabId, string signerOrganizationShahabId, string samCode, string userRequestId)
        {
            return new ChequeIssueOutputRequest()
            {
                Cheque = OutputCheque.Set(inputRequest, accountOwners, signers, samCode, userRequestId),
                Sign = OutputSign.Set(inputRequest, signerShahabId, signerOrganizationShahabId)                
            };
        }
    }

    public class CachedOutputRequest
    {
        public ChequeIssueOutputRequest ChequeIssueInputRequest { get; set; }

        public Dictionary<string, string> RequestHeaders { get; set; }        

        public static CachedOutputRequest Set(ChequeIssueOutputRequest chequeIssueRequest, Dictionary<string, string[]> requestHeaders, List<string> chakadHeaders)
        {
            var outputRequest = new CachedOutputRequest()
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

    public class DigitalSignatureOutputRequest
    {
        public string RequestId { get; set; }

        public string Owner { get; set; }

        public string Holder { get; set; }

        public string CertificateProfileTypeId { get; set; }

        public string ClientId { get; set; }

        public string CertificateAlias { get; set; }

        public string DataToBeSigned { get; set; }

        public string DataToBeDisplayed { get; set; }

        public string CallbackUrl { get; set; }

        public bool InstantCallback { get; set; }

        public static DigitalSignatureOutputRequest Set(InputRequest inputRequest, string callbackUrl, string displayData, string tbs)
        {
            if (inputRequest == null)
                return null;

            return new DigitalSignatureOutputRequest()
            {
                CertificateProfileTypeId = inputRequest.CertificateProfileTypeId,
                ClientId = inputRequest.ClientId,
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

    public class PodSsoSignatureOutputRequest
    {
        public string Algorithm { get; set; }

        public string AccessToken { get; set; }        

        public string Payload { get; set; }                                            

        public static PodSsoSignatureOutputRequest Set(string algorithm, string accessToken, string payload)
        {
            if (string.IsNullOrWhiteSpace(algorithm) || string.IsNullOrWhiteSpace(accessToken) || string.IsNullOrWhiteSpace(payload))
                return null;

            return new PodSsoSignatureOutputRequest()
            {
                Algorithm = algorithm,
                AccessToken = accessToken,
                Payload =  payload                                      
            };
        }
    }
}
