using Newtonsoft.Json.Linq;
using Simulator.Shared.Models.PostmanModels;
using System;

namespace Simulator.Shared.Models.EncryptionModels
{
    public class SahandSignEnc
    {
        public string Signature { get; set; }
        public string SignedHeaders { get; set; }
        public bool IsSuccess { get; set; }
        public string AuthorizationHeader { get; set; }
        public string CanonicalRs { get; set; }
    }

    public class SahandSignEncResult : SahandSignEnc
    {
        public string Body { get; set; }
        public string PostmanData { get; set; }
        public static SahandSignEncResult Create(SahandSignEncResult resultData)
        {
            if (resultData == null)
                return null;
            return new SahandSignEncResult
            {
                AuthorizationHeader = resultData.AuthorizationHeader,
                Signature = resultData.Signature,
                SignedHeaders = resultData.SignedHeaders
            };
        }
    }
}
