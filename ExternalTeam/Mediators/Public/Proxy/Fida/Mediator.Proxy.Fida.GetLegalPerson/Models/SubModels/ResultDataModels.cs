namespace Mediator.Proxy.Fida.GetLegalPerson.Models.SubModels
{
    public class NixResultData
    {
        public string PersianName { get; set; }

        public string LatinName { get; set; }

        public string ShortName { get; set; }

        public string RegisterNumber { get; set; }

        public string RegisterDate { get; set; }

        public string OrganizationType { get; set; }

        public string OwnerType { get; set; }

        public string ActivityType { get; set; }

        public RegistrationCountryResult RegistrationCountry { get; set; }

        public ContactInformationResult ContactInformation { get; set; }
    }

    public class RegistrationCountryResult
    {
        public long? Id { get; set; }

        public string Title { get; set; }

        public string PersianName { get; set; }        

        public bool? IsArabic { get; set; }        
    }

    public class ContactInformationResult
    {
        public string PhoneNumber { get; set; }

        public string Address { get; set; }
    }
}

