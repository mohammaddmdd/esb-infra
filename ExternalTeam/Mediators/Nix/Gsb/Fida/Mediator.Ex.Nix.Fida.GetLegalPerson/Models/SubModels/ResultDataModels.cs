
namespace Mediator.Ex.Nix.Fida.GetLegalPerson.Models.SubModels
{
    public interface IResultData { }
    public class SuccessResultData : IResultData
    {
        public string PersianName { get; set; }

        public string LatinName { get; set; }

        public string ShortName { get; set; }

        public string RegisterNumber { get; set; }

        public string RegisterDate { get; set; }

        public string OrganizationType { get; set; }

        public string OwnerType { get; set; }

        public string ActivityType { get; set; }

        public string TraceId { get; set; }

        public RegistrationCountryResult RegistrationCountry { get; set; }

        public ContactInformationResult ContactInformation { get; set; }

        public static SuccessResultData Create(string traceId, Data data = null)
        {
            if (data is null && string.IsNullOrWhiteSpace(traceId))
                return null;

            return new SuccessResultData
            {
                TraceId = traceId,
                OwnerType = data?.OwnerType,
                LatinName = data?.LatinName,
                ShortName = data?.ShortName,
                PersianName = data?.PersianName,
                ActivityType = data?.ActivityType,
                RegisterDate = data?.RegisterDate,
                RegisterNumber = data?.RegisterNumber,
                OrganizationType = data?.OrganizationType,
                ContactInformation = data?.ContactInformation != null ? ContactInformationResult.Create(data?.ContactInformation) : null,
                RegistrationCountry = data?.RegistrationCountry != null ? RegistrationCountryResult.Create(data.RegistrationCountry) : null,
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
                TraceId = traceId
            };
        }
    }
}
