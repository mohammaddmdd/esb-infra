using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Fida.GetLegalPerson.Models.SubModels
{
    public class RegistrationCountryResponse
    {
        [JsonProperty("Id")]
        public long? Id { get; set; }

        [JsonProperty("Title")]
        public string Title { get; set; }

        [JsonProperty("PersianName")]
        public string PersianName { get; set; }

        [JsonProperty("IsArabic")]
        public bool? IsArabic { get; set; }
    }

    public class RegistrationCountryResult
    {
        public long? Id { get; set; }

        public string Title { get; set; }

        public string PersianName { get; set; }

        public bool? IsArabic { get; set; }

        public static RegistrationCountryResult Create(RegistrationCountryResponse registration)
        {
            if (registration is null)
                return null;

            return new RegistrationCountryResult
            {
                Id = registration.Id,
                Title = registration.Title,
                PersianName = registration.PersianName,
                IsArabic = registration.IsArabic
            };
        }
    }
}
