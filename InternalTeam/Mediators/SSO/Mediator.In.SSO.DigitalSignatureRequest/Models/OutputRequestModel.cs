using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.SSO.DigitalSignatureRequest.Models
{
    public class OutputRequest
    {
        public static byte[] Create(InputRequest inputRequest, string organizationCode)
        {
            List<OutputRequestSigner> signers = inputRequest.Signers.AnyNotNull()
                ? inputRequest.Signers.Select(x => new OutputRequestSigner
                {
                    Owner = x.Owner,
                    Holder = x.Holder,
                    CertificateProfileTypeId = x.CertificateProfileTypeId,
                    CertificateAlias = x.CertificateAlias,
                    Provider = x.Provider,
                    MobileNumber = x.MobileNumber,
                    CertificateType = x.CertificateType,
                    Required = x.Required,
                }).ToList()
                : new List<OutputRequestSigner> { new()
                {
                    Owner = inputRequest.Owner,
                    Holder = inputRequest.Holder,
                    CertificateProfileTypeId = inputRequest.CertificateProfileTypeId,
                    CertificateAlias = inputRequest.CertificateAlias,
                    Provider = inputRequest.Provider,
                    MobileNumber = inputRequest.MobileNumber,
                    CertificateType = inputRequest.CertificateType,
                    Required = inputRequest.Required,
                }};

            var guidPartOne = string.IsNullOrEmpty(inputRequest.ClientId) ? organizationCode : inputRequest.ClientId;

            return new Dictionary<string, object>
            {
                   { "guid",$"{guidPartOne}-{DateTime.Now.ToString("yyyyMMddHHmmss")}01-{inputRequest.RequestId}"},
                   { "request_id", inputRequest.RequestId },
                   { "request_type", 1 },
                   { "data_to_be_signed", inputRequest.DataToBeSigned },
                   { "data_to_be_displayed", inputRequest.DataToBeDisplayed },
                   { "callback_url", inputRequest.CallbackUrl },
                   { "instant_callback", inputRequest.InstantCallback },
                   { "client_id", inputRequest.ClientId },
                   { "media_type", inputRequest.MediaType },
                   { "cms_mode", inputRequest.CmsMode },
                   { "hash_algorithm", inputRequest.HashAlgorithm },
                   { "signers", signers },
                   { "minimum_required_signer" , inputRequest.MinimumRequiredSigner },
                   { "notify", inputRequest.Notify },
                   { "params", inputRequest.Params }
            }.ToJson().ConvertToBytes();
        }
    }
}
