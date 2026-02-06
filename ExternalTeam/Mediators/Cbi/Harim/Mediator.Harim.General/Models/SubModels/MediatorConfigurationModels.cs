using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Harim.General.Shares;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Harim.General.Models.SubModels
{
    public class MediatorConfiguration
    {
        public string HarimSharedSecret { get; set; }

        public string HarimUserName { get; set; }

        public string HostName { get; set; }

        public string HarimAcquiryPublicKey { get; set; }

        public string HarimAcquiryPublicKeyPem { get; set; }

        public string HarimMcc { get; set; }

        public string HarimAcquire { get; set; }

        public string CardAcceptorTel { get; set; }
        public string BankName { get; set; }
        public List<string> PodProducts { get; set; }

        public string CmsUrl { get; set; }
        public string PodCmsUrl { get; set; }

        public string FirstBin { get; set; }

        public string SecondBin { get; set; }

        public List<string> EdqamBins { get; set; }

        public string CMSHttpUsername { get; set; }

        public string CMSHttpPassword { get; set; }

        public string TaavonTosanBin { get; set; }

        public string TosanHarimUrl { get; set; }

        public string HarimTosanPublic { get; set; }

        public string HarimTosanPublicPem { get; set; }

        public string TosanHarimUserName { get; set; }

        public string TosanSharedSecret { get; set; }

        public string TosanHostName { get; set; }

        public string HarimTosanPrivate { get; set; }

        public string TosanHarimZone { get; set; }

        public string HarimZone { get; set; }

        public string HarimUrl { get; set; }

        public string HarimAcquiryPrivateKey { get; set; }

        public bool UseHarimEncryptionByPem { get; set; }

        public string HarimNetCertificateThumbprint { get; set; }

        public string HarimEndPointId { get; set; }

        public static MediatorConfiguration Set(Dictionary<string, string> apiOptions)
        {
            return new MediatorConfiguration()
            {
                HarimSharedSecret = apiOptions[MediatorConfigConst.HarimSharedSecret],
                HarimUserName = apiOptions[MediatorConfigConst.HarimUserName],
                HostName = apiOptions[MediatorConfigConst.HostName],
                HarimAcquiryPublicKey = apiOptions[MediatorConfigConst.HarimAcquiryPublicKey],
                HarimAcquiryPublicKeyPem = apiOptions[MediatorConfigConst.HarimAcquiryPublicKeyPem],
                HarimMcc = apiOptions[MediatorConfigConst.HarimMcc],
                HarimAcquire = apiOptions[MediatorConfigConst.HarimAcquire],
                CardAcceptorTel = apiOptions[MediatorConfigConst.CardAcceptorTel],
                CmsUrl = apiOptions[MediatorConfigConst.CmsUrl],
                FirstBin = apiOptions[MediatorConfigConst.FirstBin],
                SecondBin = apiOptions[MediatorConfigConst.SecondBin],
                EdqamBins = apiOptions.ContainsKey(MediatorConst.EdqamBinsKey) ? apiOptions[MediatorConfigConst.EdqamBins]?.SplitString(",")?.ToList() : null,
                CMSHttpUsername = apiOptions[MediatorConfigConst.CMSHttpUsername],
                CMSHttpPassword = apiOptions[MediatorConfigConst.CMSHttpPassword],
                TaavonTosanBin = apiOptions[MediatorConfigConst.TaavonTosanBin],
                TosanHarimUrl = apiOptions[MediatorConfigConst.TosanHarimUrl],
                HarimTosanPublic = apiOptions[MediatorConfigConst.HarimTosanPublic],
                HarimTosanPublicPem = apiOptions[MediatorConfigConst.HarimTosanPublicPem],
                TosanHarimUserName = apiOptions[MediatorConfigConst.TosanHarimUserName],
                TosanSharedSecret = apiOptions[MediatorConfigConst.TosanSharedSecret],
                TosanHostName = apiOptions[MediatorConfigConst.TosanHostName],
                HarimTosanPrivate = apiOptions[MediatorConfigConst.HarimTosanPrivate],
                HarimZone = apiOptions[MediatorConfigConst.HarimZone],
                HarimUrl = apiOptions[MediatorConfigConst.HarimUrl],
                HarimAcquiryPrivateKey = apiOptions[MediatorConfigConst.HarimAcquiryPrivateKey],
                UseHarimEncryptionByPem = apiOptions[MediatorConfigConst.UseHarimEncryptionByPem].ToSafeBool(),
                TosanHarimZone = apiOptions[MediatorConfigConst.TosanHarimZone],
                HarimNetCertificateThumbprint = apiOptions[MediatorConfigConst.HarimNetCertificateThumbprint],
                BankName = apiOptions["BankName"],
                PodProducts = apiOptions["PodProductList"].SplitString(",").ToList(),
                PodCmsUrl = apiOptions["PodCmsUrl"],
                HarimEndPointId = apiOptions.TryGetValue(MediatorConfigConst.HarimEndPointId, out var endpointId) && !string.IsNullOrWhiteSpace(endpointId) ? endpointId : string.Empty,
            };
        }
    }
}
