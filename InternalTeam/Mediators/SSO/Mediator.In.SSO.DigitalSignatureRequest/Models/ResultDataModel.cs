using JsonWebToken.Cryptography;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.X509;

namespace Mediator.In.SSO.DigitalSignatureRequest.Models
{
    public class ResultDataModel
    {

        public string TrackingCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Signature { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ResultDataSigner> Signers { get; set; }

        public static ResultDataModel Set(ResponseModel response)
        {
            if (response == null)
                return null;

            return new ResultDataModel
            {
                TrackingCode = response.TrackingCode,
                Signature = response.Signature,
                Signers = response.Signers?.Select(x => new ResultDataSigner
                {
                    Owner = x.Owner,
                    Holder = x.Holder,
                    Provider = x.Provider,
                    CertificateProfileTypeId = x.CertificateProfileTypeId,
                    CertificateAlias = x.CertificateAlias,
                    MobileNumber = x.MobileNumber,
                    CertificateType = x.CertificateType,
                    Required = x.Required,
                    SignState = x.SignState,
                    CreateDate = x.CreateDate,
                    LastStateDate = x.LastStateDate
                }).ToList()
            };
        }

        public class ResultDataSigner
        {
            public string Owner { get; set; }
            public string Holder { get; set; }
            public string Provider { get; set; }
            public string CertificateProfileTypeId { get; set; }
            public string CertificateAlias { get; set; }
            public string MobileNumber { get; set; }
            public string CertificateType { get; set; }
            public bool? Required { get; set; }
            public string SignState { get; set; }
            public string CreateDate { get; set; }
            public string LastStateDate { get; set; }
        }
    }
}