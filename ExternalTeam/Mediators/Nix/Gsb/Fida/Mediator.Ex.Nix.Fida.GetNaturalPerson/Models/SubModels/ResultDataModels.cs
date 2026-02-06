namespace Mediator.Ex.Nix.Fida.GetNaturalPerson.Models.SubModels
{
    public class ResultData
    {
        public string TraceId { get; set; }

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

        public static ResultData Create(Data data = null, string traceId = null)
        {
            if (data is null && string.IsNullOrWhiteSpace(traceId))
                return null;

            return new ResultData
            {
                TraceId = traceId,
                Photo = data?.Photo,
                Gender = data?.Gender,
                BirthDate = data?.BirthDate,
                CityOfBirth = data?.CityOfBirth,
                AncestorName = data?.AncestorName,
                LatinLastName = data?.LatinLastName,
                LatinFirstName = data?.LatinFirstName,
                PersianLastName = data?.PersianLastName,
                LatinFatherName = data?.LatinFatherName,
                PersianFirstName = data?.PersianFirstName,
                PersianFatherName = data?.PersianFatherName,
                Nationality = NationalityResult.Create(data?.Nationality),
                BirthPlaceCountry = BirthPlaceCountryResult.Create(data?.BirthPlaceCountry),
                IdentificationDocument = IdentificationDocumentResult.Create(data?.IdentificationDocument),                
            };
        }
    }
}
