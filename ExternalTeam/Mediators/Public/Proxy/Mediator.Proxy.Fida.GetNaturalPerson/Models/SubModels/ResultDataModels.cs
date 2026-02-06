namespace Mediator.Proxy.Fida.GetNaturalPerson.Models.SubModels
{
    public class NixResultData
    {
        public string PersianFirstName { get; set; }

        public string PersianLastName { get; set; }

        public string PersianFatherName { get; set; }

        public string AncestorName { get; set; }

        public string BirthDate { get; set; }

        public string CityOfBirth { get; set; }

        public string Photo { get; set; }

        public string Gender { get; set; }

        public string LatinFirstName { get; set; }

        public string LatinLastName { get; set; }

        public string LatinFatherName { get; set; }

        public NationalityResult Nationality { get; set; }

        public BirthPlaceCountryResult BirthPlaceCountry { get; set; }

        public IdentificationDocumentResult IdentificationDocument { get; set; }
    }

    public class NationalityResult
    {
        public long? Id { get; set; }

        public string Title { get; set; }
    }

    public class BirthPlaceCountryResult
    {
        public long? Id { get; set; }

        public string Title { get; set; }
    }

    public class IdentificationDocumentResult
    {
        public string Number { get; set; }

        public string IssueDate { get; set; }

        public string ExpirationDate { get; set; }

        public string Description { get; set; }

        public TypeResult Type { get; set; }
    }

    public class TypeResult
    {
        public long? Id { get; set; }

        public string Title { get; set; }
    }
}
