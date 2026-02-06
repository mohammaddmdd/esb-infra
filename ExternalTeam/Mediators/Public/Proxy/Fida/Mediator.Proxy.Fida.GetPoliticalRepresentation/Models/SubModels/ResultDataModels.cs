namespace Mediator.Proxy.Fida.GetPoliticalRepresentation.Models.SubModels
{
    public class NixResultData
    {
        public string PersianName { get; set; }

        public string LatinName { get; set; }

        //public long? CountryId { get; set; }

        //public long? TypeId { get; set; }

        //public string Address { get; set; }

        //public string PostalCode { get; set; }

        //public bool? ActivityStatus { get; set; }

        public NixCountryResult Country { get; set; }

        public NixTypeResult Type { get; set; }
    }

    public class FidaResultData
    {
        public string PersianName { get; set; }

        public string LatinName { get; set; }

        public long? CountryId { get; set; }

        public long? TypeId { get; set; }

        public string Address { get; set; }

        public string PostalCode { get; set; }

        public bool? ActivityStatus { get; set; }

        public CountryResult Country { get; set; }

        public TypeResult Type { get; set; }

        public static FidaResultData Create(NixResultData resultData)
        {
            if (resultData is null)
                return null;

            return new FidaResultData
            {
                PersianName = resultData.PersianName,
                CountryId = resultData.Country?.Id,
                TypeId = resultData.Type?.Id,
                LatinName = null,
                Address = null,
                PostalCode = null,
                ActivityStatus = null,
                Country = CountryResult.Create(resultData.Country),
                Type = TypeResult.Create(resultData.Type),
            };
        }
    }
}
