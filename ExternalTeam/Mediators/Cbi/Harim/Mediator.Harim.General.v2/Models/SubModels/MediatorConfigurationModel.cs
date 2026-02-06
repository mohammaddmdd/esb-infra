using System.Linq;
using System.Collections.Generic;
using Mediator.Harim.General.v2.Shares;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Harim.General.v2.Models.SubModels
{
    public class MediatorConfiguration
    {
        public string SharedSecret { get; set; }
        
        public string HarimUserName { get; set; }
        
        public string HostName { get; set; }
        
        public string HarimPublic { get; set; }
        
        public string HarimPublicPem { get; set; }
        
        public string HarimMcc { get; set; }
        
        public string CardAcceptorTel { get; set; }
        
        public string CmsUrl { get; set; }
        
        public string PodCmsUrl { get; set; }
        
        public string BankName { get; set; }
        
        public string FirstBin { get; set; }
        
        public string SecondBin { get; set; }
        
        public List<string> EdqamBins { get; set; }
        
        public string CmsHttpUsername { get; set; }
        
        public string CmsHttpPassword { get; set; }
        
        public string TaavonTosanBin { get; set; }
        
        public string HarimPrivateKey { get; set; }
        
        public string HarimAcquire { get; set; }
        
        public List<string> PodProducts { get; set; }
        
        public string TosanHarimUserName { get; set; }
        
        public string TosanSharedSecret { get; set; }
        
        public string TosanHostName { get; set; }
        
        public string TosanHarimUrl { get; set; }
        
        public string HarimTosanPrivate { get; set; }
        
        //public string HarimTosanPrivatePem { get; set; }
        
        public string TosanHarimZone { get; set; }
        
        public string HarimTosanPublic { get; set; }
        
        public string HarimTosanPublicPem { get; set; }
        
        public string HarimUrlV2 { get; set; }
        
        public string HarimZone { get; set; }
        
        public bool UseHarimEncryptionByPem { get; set; }

        public string HarimNetCertificateThumbprint { get; set; }

        public string HarimEndPointId { get; set; }

        public static MediatorConfiguration Create(Dictionary<string, string> apiOptions)        
        {        
            if (apiOptions == null)
                return null;
            return new MediatorConfiguration
            {
                SharedSecret = apiOptions[MediatorConfigConst.HarimSharedSecret],
                HarimUserName = apiOptions[MediatorConfigConst.HarimUserName],
                HostName = apiOptions[MediatorConfigConst.HostName],
                HarimPublic = apiOptions[MediatorConfigConst.HarimAcquiryPublicKey],
                HarimPublicPem = apiOptions[MediatorConfigConst.HarimAcquiryPublicKeyPem],
                HarimMcc = apiOptions[MediatorConfigConst.HarimMcc],
                CardAcceptorTel = apiOptions[MediatorConfigConst.CardAcceptorTel],
                CmsUrl = apiOptions[MediatorConfigConst.CmsUrl],
                PodCmsUrl = apiOptions[MediatorConfigConst.PodCmsUrl],
                BankName = apiOptions[MediatorConfigConst.BankName],    
                FirstBin = apiOptions[MediatorConfigConst.FirstBin],
                SecondBin = apiOptions[MediatorConfigConst.SecondBin],
                EdqamBins = apiOptions.ContainsKey(GenerateOtpConst.EdqamBinsKey) ? apiOptions[MediatorConfigConst.EdqamBins]?.SplitString(",")?.ToList() : null,
                CmsHttpUsername = apiOptions[MediatorConfigConst.CMSHttpUsername],
                CmsHttpPassword = apiOptions[MediatorConfigConst.CMSHttpPassword],
                TaavonTosanBin = apiOptions[MediatorConfigConst.TaavonTosanBin],
                HarimPrivateKey = apiOptions[MediatorConfigConst.HarimAcquiryPrivateKey],
                HarimAcquire = apiOptions[MediatorConfigConst.HarimAcquire],
                PodProducts = apiOptions[MediatorConfigConst.PodProductList].SplitString(",").ToList(),
                TosanHarimUserName = apiOptions[MediatorConfigConst.TosanHarimUserName],
                TosanSharedSecret = apiOptions[MediatorConfigConst.TosanSharedSecret],
                TosanHostName = apiOptions[MediatorConfigConst.TosanHostName],
                TosanHarimUrl = apiOptions[MediatorConfigConst.TosanHarimUrl],
                HarimTosanPrivate = apiOptions[MediatorConfigConst.HarimTosanPrivate],
                TosanHarimZone = apiOptions[MediatorConfigConst.TosanHarimZone],
                HarimTosanPublic = apiOptions[MediatorConfigConst.HarimTosanPublic],
                HarimTosanPublicPem = apiOptions[MediatorConfigConst.HarimTosanPublicPem],
                HarimUrlV2 = apiOptions[MediatorConfigConst.HarimUrlV2],
                HarimZone = apiOptions[MediatorConfigConst.HarimZone],
                HarimNetCertificateThumbprint= apiOptions[MediatorConfigConst.HarimNetCertificateThumbprint],
                UseHarimEncryptionByPem = apiOptions[MediatorConfigConst.UseHarimEncryptionByPem].ToSafeBool(),
                HarimEndPointId = apiOptions.TryGetValue(MediatorConfigConst.HarimEndPointId, out var endpointId) && !string.IsNullOrWhiteSpace(endpointId) ? endpointId : string.Empty,
            };
        }
    }
}

