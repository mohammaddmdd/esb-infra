namespace Mediator.Ex.Nix.Fida.GetPoliticalRepresentation.Models.SubModels
{
    public interface IResultData 
    {
    }

    public class SuccessResultData : IResultData
    {
        public string PersianName { get; set; }

        public long? CountryId { get; set; }

        public long? TypeId { get; set; }

        public string Address { get; set; }

        public string PostalCode { get; set; }

        public bool? ActivityStatus { get; set; }

        public CountryResult Country { get; set; }

        public TypeResult Type { get; set; }

        public string TraceId { get; set; }

        public static SuccessResultData Create(Data data = null, string traceId = null)
        {
            if (data is null && string.IsNullOrWhiteSpace(traceId))
                return null;

            return new SuccessResultData
            {
                TraceId = traceId,
                TypeId = data?.TypeId,
                Address = data?.Address,
                CountryId = data?.CountryId,
                PostalCode = data?.PostalCode,
                PersianName = data?.PersianName,
                ActivityStatus = data?.ActivityStatus,
                Type = data?.Type != null ? TypeResult.Create(data?.Type) : null,
                Country = data?.Country != null ? CountryResult.Create(data?.Country) : null,
            };
        }
    }

    public class UnsuccessResultData : IResultData
    {
        public string TraceId { get; set; }

        public static UnsuccessResultData Create(string traceId)
        {
            if (string.IsNullOrWhiteSpace(traceId))
                return null;

            return new UnsuccessResultData
            {
                TraceId = traceId,
            };
        }
    }
}
