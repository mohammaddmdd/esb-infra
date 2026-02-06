namespace Mediator.Proxy.Fida.GetPoliticalRepresentation.Models.SubModels
{
    public class NixCountryResult
    {
        public long? Id { get; set; }

        public string PersianName { get; set; }
    }

    public class CountryResult
    {
        public long? Id { get; set; }

        public string Persianname { get; set; }

        public static CountryResult Create(NixCountryResult countryResult)
        {
            if (countryResult is null)
                return null;

            return new CountryResult
            {
                Id = countryResult.Id,
                Persianname = countryResult.PersianName
            };
        }
    }
}
