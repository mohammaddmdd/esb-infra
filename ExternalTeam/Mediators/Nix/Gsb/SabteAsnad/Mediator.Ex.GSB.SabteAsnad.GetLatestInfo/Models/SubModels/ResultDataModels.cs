using Newtonsoft.Json;

namespace Mediator.Ex.GSB.SabteAsnad.GetLatestInfo.Models.SubModels
{
    public interface IResultData { }

    public class SuccessResultData : IResultData
    {
        public string CreateDateTime { get; set; }

        public string ActivityEndDate { get; set; }

        public string AddressDescription { get; set; }

        public string EmailAddress { get; set; }

        public string FaxNumber { get; set; }

        public string FixPhoneNumber { get; set; }

        public string IssuanceDate { get; set; }

        public string Name { get; set; }

        public string NationalCode { get; set; }

        public string PostCode { get; set; }

        public string RegisterDate { get; set; }

        public string RegisterNumber { get; set; }

        public string SmsNumber { get; set; }

        public CompanyTypeResult CompanyType { get; set; }

        public NajaUnitResult NajaUnit { get; set; }

        public GeoLocationResult GeoLocation { get; set; }

        public ObjectStateResult ObjectState { get; set; }

        public UnitResult Unit { get; set; }

        public string WebAddress { get; set; }

        public string TraceId { get; set; }

        public static SuccessResultData Set(CompanyResponse company, string traceId)
        {
            if (company is null && string.IsNullOrWhiteSpace(traceId))
                return null;

            return new SuccessResultData
            {
                CompanyType = CompanyTypeResult.Set(company?.CompanyType),
                GeoLocation = GeoLocationResult.Set(company?.GeoLocation),
                ObjectState = ObjectStateResult.Set(company?.ObjectState),
                NajaUnit = NajaUnitResult.Set(company?.NajaUnit),
                AddressDescription = company?.AddressDescription,
                ActivityEndDate = company?.ActivityEndDate,
                CreateDateTime = company?.CreateDateTime,
                FixPhoneNumber = company?.FixPhoneNumber,
                RegisterNumber = company?.RegisterNumber,
                EmailAddress = company?.EmailAddress,
                IssuanceDate = company?.IssuanceDate,
                NationalCode = company?.NationalCode,
                RegisterDate = company?.RegisterDate,
                Unit = UnitResult.Set(company?.Unit),
                WebAddress = company?.WebAddress,
                FaxNumber = company?.FaxNumber,
                SmsNumber = company?.SmsNumber,
                PostCode = company?.PostCode,
                Name = company?.Name,
                TraceId = traceId,
            };
        }
    }

    public class UnSuccessResultData : IResultData
    {
        public string TraceId { get; set; }

        public static UnSuccessResultData Set(string traceId)
        {
            if (string.IsNullOrWhiteSpace(traceId))
                return null;

            return new UnSuccessResultData
            {
                TraceId = traceId,
            };
        }
    }
}
