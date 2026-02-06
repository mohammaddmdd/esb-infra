using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Samt.BaseLicenseInquiry.Models.SubModels
{
    #region Response
    public class Raste
    {          
        [JsonProperty("isic")]
        public string Isic { get; set; }

        [JsonProperty("isic_name")]
        public string IsicName { get; set; }

        [JsonProperty("isic_title")]
        public string IsicTitle { get; set; }

        [JsonProperty("type")]
        public long? Type { get; set; }

        [JsonProperty("job_type")]
        public string JobType { get; set; }

        [JsonProperty("job_type_int")]
        public long? JobTypeInt { get; set; }
    }
    #endregion

    #region Result
    public class RasteResult
    {
        public string Isic { get; set; }

        public string IsicName { get; set; }

        public string IsicTitle { get; set; }

        public long? Type { get; set; }

        public string JobType { get; set; }

        public long? JobTypeInt { get; set; }

        public static RasteResult Create(Raste raste)
        {
            if (raste is null)
                return null;

            return new RasteResult
            {
                Isic = raste.Isic,
                Type = raste.Type,
                JobType = raste.JobType,
                IsicName = raste.IsicName,
                IsicTitle = raste.IsicTitle,
                JobTypeInt = raste.JobTypeInt,
            };
        }
    }

    #endregion
}
