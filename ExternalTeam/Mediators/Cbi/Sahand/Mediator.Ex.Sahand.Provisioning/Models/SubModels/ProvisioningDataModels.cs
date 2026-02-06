using Mediator.Ex.Sahand.Provisioning.Extensions;
using Newtonsoft.Json;

namespace Mediator.Ex.Sahand.Provisioning.Models.SubModels
{
    public class ProvisioningDataResponse
    {
        [JsonProperty("cvmResetTimeout")]
        public long? CvmResetTimeout { get; set; }

        [JsonProperty("dualTapResetTimeout")]
        public long? DualTapResetTimeout { get; set; }

        [JsonProperty("artWork")]
        public string ArtWork { get; set; }

        [JsonProperty("ppseFci")]
        public string PpseFci { get; set; }

        [JsonProperty("tokenInfo")]
        public TokenInfoResponse TokenInfo { get; set; }

        [JsonProperty("aid")]
        public string Aid { get; set; }

        [JsonProperty("aip")]
        public string Aip { get; set; }

        [JsonProperty("aipOffline")]
        public string AipOffline { get; set; }

        [JsonProperty("afl")]
        public string Afl { get; set; }

        [JsonProperty("aflOffline")]
        public string AflOffline { get; set; }

        [JsonProperty("fci")]
        public string Fci { get; set; }

        [JsonProperty("appliationControl")]
        public string AppliationControl { get; set; }

        [JsonProperty("ciacCvm1")]
        public string CiacCvm1 { get; set; }

        [JsonProperty("ciacCvm2")]
        public string CiacCvm2 { get; set; }

        [JsonProperty("crmCountryCode")]
        public long? CrmCountryCode { get; set; }

        [JsonProperty("crmCurrencyCode")]
        public long? CrmCurrencyCode { get; set; }

        [JsonProperty("dttpi")]
        public string Dttpi { get; set; }

        [JsonProperty("dki")]
        public string Dki { get; set; }

        [JsonProperty("issuerCvmLimit1")]
        public long? IssuerCvmLimit1 { get; set; }

        [JsonProperty("issuerCvmLimi2")]
        public long? IssuerCvmLimi2 { get; set; }

        [JsonProperty("maxCumulativeAmountWithoutCvm")]
        public long? MaxCumulativeAmountWithoutCvm { get; set; }

        [JsonProperty("maxConsecutiveNumberWithoutCvm")]
        public string MaxConsecutiveNumberWithoutCvm { get; set; }

        [JsonProperty("maxUnitaryTransactionAmount")]
        public long? MaxUnitaryTransactionAmount { get; set; }

        [JsonProperty("readableRecords")]
        public RecordResponse ReadableRecords { get; set; }
    }

    public class ProvisioningDataResult
    {
        public long? CvmResetTimeout { get; set; }

        public long? DualTapResetTimeout { get; set; }

        public string ArtWork { get; set; }

        public string PpseFci { get; set; }

        public TokenInfoResult TokenInfo { get; set; }

        public string Aid { get; set; }

        public string Aip { get; set; }

        public string AipOffline { get; set; }

        public string Afl { get; set; }

        public string AflOffline { get; set; }

        public string Fci { get; set; }

        public string AppliationControl { get; set; }

        public string CiacCvm1 { get; set; }

        public string CiacCvm2 { get; set; }

        public long? CrmCountryCode { get; set; }

        public long? CrmCurrencyCode { get; set; }

        public string Dttpi { get; set; }

        public string Dki { get; set; }

        public long? IssuerCvmLimit1 { get; set; }

        public long? IssuerCvmLimi2 { get; set; }

        public long? MaxCumulativeAmountWithoutCvm { get; set; }

        public string MaxConsecutiveNumberWithoutCvm { get; set; }

        public long? MaxUnitaryTransactionAmount { get; set; }

        public RecordResult ReadableRecords { get; set; }

        public static ProvisioningDataResult Create(ProvisioningDataResponse response)
        {
            if (response is null)
                return null;
            return new ProvisioningDataResult
            {
                Afl = response.Afl.ConvertToBase64(),
                AflOffline = response.AflOffline.ConvertToBase64(),
                Aid = response.Aid.ConvertToBase64(),
                Aip = response.Aip.ConvertToBase64(),
                AipOffline = response.AipOffline.ConvertToBase64(),
                AppliationControl = response.AppliationControl.ConvertToBase64(),
                ArtWork = response.ArtWork,
                CiacCvm1 = response.CiacCvm1.ConvertToBase64(),
                CiacCvm2 = response.CiacCvm2.ConvertToBase64(),
                CrmCountryCode = response.CrmCountryCode,
                CrmCurrencyCode = response.CrmCurrencyCode,
                CvmResetTimeout = response.CvmResetTimeout,
                Dki = response.Dki.ConvertToBase64(),
                Dttpi = response.Dttpi.ConvertToBase64(),
                DualTapResetTimeout = response.DualTapResetTimeout,
                Fci = response.Fci.ConvertToBase64(),
                IssuerCvmLimi2 = response.IssuerCvmLimi2,
                IssuerCvmLimit1 = response.IssuerCvmLimit1,
                MaxConsecutiveNumberWithoutCvm = response.MaxConsecutiveNumberWithoutCvm.ConvertToBase64(),
                MaxCumulativeAmountWithoutCvm = response.MaxCumulativeAmountWithoutCvm,
                MaxUnitaryTransactionAmount = response.MaxUnitaryTransactionAmount,
                PpseFci = response.PpseFci.ConvertToBase64(),
                ReadableRecords = RecordResult.Create(response.ReadableRecords),
                TokenInfo = TokenInfoResult.Create(response.TokenInfo)
            };
        }
    }
}