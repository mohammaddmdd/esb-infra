using Newtonsoft.Json;

namespace Mediator.Ex.Topup.Ebtekar.PackageListQuery.Models.SubModels
{
    public class InternetPackageViewModelResponse
    {
        [JsonProperty("packagE_TYPE")]
        public string PackageType { get; set; }

        [JsonProperty("packagE_DESC")]
        public string PackageDesc { get; set; }

        [JsonProperty("packagE_COST")]
        public long? PackageCost { get; set; }

        [JsonProperty("systems")]
        public long? Systems { get; set; }

        [JsonProperty("systemName")]
        public string SystemName { get; set; }

        [JsonProperty("daily_Capacity")]
        public long? DailyCapacity { get; set; }

        [JsonProperty("nightly_Capacity")]
        public long? NightlyCapacity { get; set; }

        [JsonProperty("period")]
        public long? Period { get; set; }

        [JsonProperty("other_privilege")]
        public string OtherPrivilege { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("isSpecial")]
        public bool? IsSpecial { get; set; }

        [JsonProperty("bestseller")]
        public bool? BestSeller { get; set; }

        [JsonProperty("isNew")]
        public bool? IsNew { get; set; }
    }
    public class InternetPackageViewModelResult
    {
        public string PackageType { get; set; }

        public string PackageDesc { get; set; }

        public long? PackageCost { get; set; }

        public long? Systems { get; set; }

        public string SystemName { get; set; }

        public long? DailyCapacity { get; set; }

        public long? NightlyCapacity { get; set; }

        public long? Period { get; set; }

        public string OtherPrivilege { get; set; }

        public string Name { get; set; }

        public bool? IsSpecial { get; set; }

        public bool? BestSeller { get; set; }

        public bool? IsNew { get; set; }

        public static InternetPackageViewModelResult Create(InternetPackageViewModelResponse internetPackage)
        {
            if (internetPackage == null)
                return null;
            return new InternetPackageViewModelResult
            {
                BestSeller = internetPackage.BestSeller,
                IsNew = internetPackage.IsNew,
                DailyCapacity = internetPackage.DailyCapacity,
                IsSpecial = internetPackage.IsSpecial,
                Name = internetPackage.Name,
                NightlyCapacity = internetPackage.NightlyCapacity,
                Period = internetPackage.Period,
                OtherPrivilege = internetPackage.OtherPrivilege,
                PackageCost = internetPackage.PackageCost,
                PackageDesc = internetPackage.PackageDesc,
                PackageType = internetPackage.PackageType,
                SystemName = internetPackage.SystemName,
                Systems = internetPackage.Systems,
            };
        }
    }
}
