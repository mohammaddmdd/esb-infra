using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Fida.GetLegalPerson.Models.SubModels
{
    public class ContactInformationResponse
    {
        [JsonProperty("PhoneNumber")]
        public string PhoneNumber { get; set; }

        [JsonProperty("Address")]
        public string Address { get; set; }
    }

    public class ContactInformationResult
    {
        public string PhoneNumber { get; set; }

        public string Address { get; set; }

        public static ContactInformationResult Create(ContactInformationResponse contact)
        {
            if(contact is null)
                return null;

            return new ContactInformationResult
            {
                PhoneNumber = contact.PhoneNumber,
                Address = contact.Address,
            };
        }
    }
}
