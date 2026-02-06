using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Sitaad.SabteAsnad.GetLatestInfoV2.Models.SubModels
{
    public class CompanyResponse
    {
        [JsonProperty("CreateDateTime")]
        public string CreateDateTime { get; set; }

        [JsonProperty("WebAddress")]
        public string WebAddress { get; set; }

        [JsonProperty("RegisterNumber")]
        public string RegisterNumber { get; set; }

        [JsonProperty("RegisterDate")]
        public string RegisterDate { get; set; }

        [JsonProperty("PostCode")]
        public string PostCode { get; set; }

        [JsonProperty("NationalCode")]
        public string NationalCode { get; set; }

        [JsonProperty("Name")]
        public string Name { get; set; }

        [JsonProperty("IssuanceDate")]
        public string IssuanceDate { get; set; }

        [JsonProperty("FixPhoneNumber")]
        public string FixPhoneNumber { get; set; }

        [JsonProperty("FaxNumber")]
        public string FaxNumber { get; set; }

        [JsonProperty("EmaiLAddress")]
        public string EmailAddress { get; set; }

        [JsonProperty("AddressDesc")]
        public string AddressDescription { get; set; }

        [JsonProperty("SMSNumber")]
        public string SmsNumber { get; set; }

        [JsonProperty("ActivityEndDate")]
        public string ActivityEndDate { get; set; }
        
        [JsonProperty("CancelCreditDateTime")]
        public string CancelCreditDateTime { get; set; }
        
        [JsonProperty("CancelCreditReason")]
        public string CancelCreditReason { get; set; }

        [JsonProperty("TheNAJAUnit")]
        public NajaUnitResponse NajaUnit { get; set; }

        [JsonProperty("TheCCompanyTagList")]
        public List<CompanyTagResponse> CompanyTags { get; set; }

        [JsonProperty("TheCICompanyType")]
        public CompanyTypeResponse CompanyType { get; set; }

        [JsonProperty("TheGeoLocation")]
        public GeoLocationResponse GeoLocation { get; set; }

        [JsonProperty("TheObjectState")]
        public ObjectStateResponse ObjectState { get; set; }

        [JsonProperty("TheUnit")]
        public UnitResponse Unit { get; set; }     
    }

    public class CompanyResult
    {
        public string CreateDateTime { get; set; }

        public string WebAddress { get; set; }

        public string RegisterNumber { get; set; }

        public string RegisterDate { get; set; }

        public string PostCode { get; set; }

        public string NationalCode { get; set; }

        public string Name { get; set; }

        public string IssuanceDate { get; set; }

        public string FixPhoneNumber { get; set; }

        public string FaxNumber { get; set; }

        public string EmailAddress { get; set; }

        public string AddressDesc { get; set; }

        public string SmsNumber { get; set; }

        public string ActivityEndDate { get; set; }

        public string CancelCreditDateTime { get; set; }

        public string CancelCreditReason { get; set; }

        public List<CompanyTagResult> TheCCompanyTagList { get; set; }

        public NajaUnitResult TheNajaUnit { get; set; }

        public CompanyTypeResult TheCiCompanyType { get; set; }

        public GeoLocationResult TheGeoLocation { get; set; }

        public ObjectStateResult TheObjectState { get; set; }

        public UnitResult TheUnit { get; set; }

        public static CompanyResult Set(CompanyResponse company)
        {
            if (company is null)
                return null;

            return new CompanyResult
            {
                TheCCompanyTagList = company.CompanyTags.AnyNotNull() ? company.CompanyTags.Select(CompanyTagResult.Set).ToList() : null,
                TheCiCompanyType = CompanyTypeResult.Set(company.CompanyType),
                TheGeoLocation = GeoLocationResult.Set(company.GeoLocation),
                TheObjectState = ObjectStateResult.Set(company.ObjectState),
                TheNajaUnit = NajaUnitResult.Set(company.NajaUnit),
                CancelCreditDateTime = company.CancelCreditDateTime,
                CancelCreditReason = company.CancelCreditReason, 
                ActivityEndDate = company.ActivityEndDate,
                AddressDesc = company.AddressDescription,
                CreateDateTime = company.CreateDateTime,
                FixPhoneNumber = company.FixPhoneNumber,
                RegisterNumber = company.RegisterNumber,
                TheUnit = UnitResult.Set(company.Unit),
                EmailAddress = company.EmailAddress,
                IssuanceDate = company.IssuanceDate,
                NationalCode = company.NationalCode,
                RegisterDate = company.RegisterDate,
                WebAddress = company.WebAddress,
                FaxNumber = company.FaxNumber,
                SmsNumber = company.SmsNumber,
                PostCode = company.PostCode,
                Name = company.Name                
            };
        }
    }
}
