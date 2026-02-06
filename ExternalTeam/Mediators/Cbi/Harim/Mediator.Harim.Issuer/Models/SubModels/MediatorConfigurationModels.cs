using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.Harim.Issuer.Models.SubModels
{
    public class MediatorConfiguration
    {
        public string HarimIssuaryPrivateKey { get; set; }
        public string HarimIssuaryPrivateKeyPem { get; set; }
        public string CmsUrl { get; set; }
        public string CMSHttpUsername { get; set; }
        public string CMSHttpPassword { get; set; }
        public bool UseHarimEncryptionByPem { get; set; }
        public string TaavonTosanBin { get; set; }
        public string HarimTosanPublic { get; set; }
        public string HarimTosanPublicPem { get; set; }
        public string TosanHarimUserName { get; set; }
        public string TosanSharedSecret { get; set; }
        public string TosanHostName { get; set; }
        public string HarimTosanPrivate { get; set; }
        public string TosanHarimUrl { get; set; }
        public string TosanHarimZone { get; set; }

        public static MediatorConfiguration Create(Dictionary<string, string> apiOptions)
        {
            if (apiOptions == null)
                return null;

            return new MediatorConfiguration()
            {
                HarimIssuaryPrivateKey = apiOptions["HarimIssuaryPrivateKey"],
                HarimIssuaryPrivateKeyPem = apiOptions["HarimIssuaryPrivateKeyPem"],
                CmsUrl = apiOptions["CmsUrl"],
                CMSHttpUsername = apiOptions["CMSHttpUsername"],
                CMSHttpPassword = apiOptions["CMSHttpPassword"],
                UseHarimEncryptionByPem = apiOptions["UseHarimEncryptionByPem"].ToSafeBool(),
                TaavonTosanBin = apiOptions["TaavonTosanBin"],
                HarimTosanPublic = apiOptions["HarimTosanPublic"],
                HarimTosanPublicPem = apiOptions["HarimTosanPublicPem"],
                TosanHarimUserName = apiOptions["TosanHarimUserName"],
                TosanSharedSecret = apiOptions["TosanSharedSecret"],
                TosanHostName = apiOptions["TosanHostName"],
                HarimTosanPrivate = apiOptions["HarimTosanPrivate"],
                TosanHarimUrl = apiOptions["TosanHarimUrl"],
                TosanHarimZone = apiOptions["TosanHarimZone"]
            };
        }
    }
}
