using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models.Contradictions.Models.PodPayaTransfer.Results;

namespace Mediator.Ex.Sitaad.Samt.BaseLicenseInquiry.Models.SubModels
{
    public class InnerData
    {
        [JsonProperty("id")]
        public long? Id { get; set; } 
        
        [JsonProperty("status")]
        public long? Status { get; set; }
        
        [JsonProperty("status_display")]
        public string DisplayStatus { get; set; }
        
        [JsonProperty("title")]
        public string Title { get; set; }
        
        [JsonProperty("issued_at")]
        public string IssuedAt { get; set; }
        
        [JsonProperty("expired_at")]
        public string ExpiredAt { get; set; }
        
        [JsonProperty("duration")]
        public string Duration { get; set; }
        
        [JsonProperty("duration_int")]
        public long? DurationInt { get; set; }
        
        [JsonProperty("person_type")]
        public string PersonType { get; set; }
        
        [JsonProperty("person_type_int")]
        public long? PersonTypeInt { get; set; }
        
        [JsonProperty("license_type")]
        public string LicenseType { get; set; }
        
        [JsonProperty("license_type_int")]
        public long? LicenseTypeInt { get; set; }
        
        [JsonProperty("request_type")]
        public long? RequestType { get; set; }
        
        [JsonProperty("type")]
        public long? Type { get; set; }

        [JsonProperty("has_tobacco_license")]
        public bool? HasTobaccoLicense { get; set; }

        [JsonProperty("avatar_url")]
        public string AvatarUrl { get; set; }
        
        [JsonProperty("organ")]
        public Organ Organ { get; set; }
        
        [JsonProperty("user")]
        public User User { get; set; }

        [JsonProperty("senf")]
        public Senf Senf { get; set; }

        [JsonProperty("raste")]
        public Raste Raste { get; set; }

        [JsonProperty("pending_payments")]
        public List<PendingPayment> PendingPayments { get; set; }
    }

    public class ResultInnerData
    {
        public long? Id { get; set; }

        public long? Status { get; set; }

        public string DisplayStatus { get; set; }

        public string Title { get; set; }

        public string IssuedAt { get; set; }

        public string ExpiredAt { get; set; }

        public string Duration { get; set; }

        public long? DurationInt { get; set; }

        public string PersonType { get; set; }

        public long? PersonTypeInt { get; set; }

        public string LicenseType { get; set; }

        public long? LicenseTypeInt { get; set; }

        public long? RequestType { get; set; }

        public long? Type { get; set; }

        public bool? HasTobaccoLicense { get; set; }

        public string AvatarUrl { get; set; }

        public OrganResult Organ { get; set; }

        public UserResult User { get; set; }

        public SenfResult Senf { get; set; }

        public RasteResult Raste { get; set; }

        public List<PendingPaymentResult> PendingPayments { get; set; }

        public static ResultInnerData Create(InnerData data)
        {
            if (data is null)
                return null;

            return new ResultInnerData
            {
                Id = data.Id,
                Type = data.Type,
                Title = data.Title,
                Status = data.Status,
                Duration= data.Duration,
                IssuedAt = data.IssuedAt,
                AvatarUrl = data.AvatarUrl,
                ExpiredAt = data.ExpiredAt,
                PersonType = data.PersonType,
                LicenseType = data.LicenseType,
                DurationInt = data.DurationInt,
                RequestType = data.RequestType,
                PersonTypeInt = data.PersonTypeInt,
                DisplayStatus = data.DisplayStatus,
                User = UserResult.Create(data.User),
                Senf = SenfResult.Create(data.Senf),
                LicenseTypeInt = data.LicenseTypeInt,
                Organ = OrganResult.Create(data.Organ),
                Raste = RasteResult.Create(data.Raste),
                HasTobaccoLicense = data.HasTobaccoLicense,
                PendingPayments = data.PendingPayments.AnyNotNull() ? data.PendingPayments.Select(PendingPaymentResult.Create).ToList() : null,
            };
        }
    }
}
