using Newtonsoft.Json;
using System.ComponentModel;

namespace Mediator.Ex.Sitaad.SabteAsnad.GetLatestInfo.Models.SubModels
{
    public class TheCCompanyOutputRequest
    {
        [JsonProperty("NationalCode")]
        public string NationalCode { get; set; }

        public static TheCCompanyOutputRequest Set(string nationalCode)
        {
            if (string.IsNullOrWhiteSpace(nationalCode))
                return null;

            return new TheCCompanyOutputRequest()
            {
                NationalCode = nationalCode
            };
        }
    }

    public class TheCCompanyResponse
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
        public string AddressDesc { get; set; }

        [JsonProperty("SMSNumber")]
        public string SmsNumber { get; set; }

        [JsonProperty("ActivityEndDate")]
        public string ActivityDate { get; set; }

        [JsonProperty("TheNAJAUnit")]
        public NAJAUnitResponse TheNajaUnit { get; set; }

        [JsonProperty("TheCICompanyType")]
        public CICompanyTypeResponse TheCICompanyType { get; set; }

        [JsonProperty("TheGeoLocation")]
        public GeoLocationResponse TheGeoLocation { get; set; }

        [JsonProperty("TheObjectState")]
        public ObjectStateResponse TheObjectState { get; set; }

        [JsonProperty("TheUnit")]
        public UnitResponse TheUnit { get; set; }
    }

    public class TheCCompanyResult
    {
        [Description("زمان ثبت")]
        public string CreateDateTime { get; set; }

        [Description("آدرس اینترنتی")]
        public string WebAddress { get; set; }

        [Description("شماره ثبت")]
        public string RegisterNumber { get; set; }

        [Description("تاریخ ثبت")]
        public string RegisterDate { get; set; }

        [Description("کد پستی")]
        public string PostCode { get; set; }

        [Description("شناسه ملی")]
        public string NationalCode { get; set; }

        [Description("نام")]
        public string Name { get; set; }

        [Description("تاریخ صدور شناسه")]
        public string IssuanceDate { get; set; }

        [Description("شماره تلفن")]
        public string FixPhoneNumber { get; set; }

        [Description("شماره دورنگار")]
        public string FaxNumber { get; set; }

        [Description("آدرس پست الکترونیک")]
        public string EmailAddress { get; set; }

        [Description("آدرس")]
        public string AddressDesc { get; set; }

        [Description("شماره همراه")]
        public string SmsNumber { get; set; }

        [Description("تاریخ  پایان فعالیت")]
        public string ActivityDate { get; set; }

        public NAJAUnitResult TheNajaUnit { get; set; }

        public CICompanyTypeResult TheCICompanyType { get; set; }

        public GeoLocationResult TheGeoLocation { get; set; }

        public ObjectStateResult TheObjectState { get; set; }

        public UnitResult TheUnit { get; set; }

        public static TheCCompanyResult Set(TheCCompanyResponse response)
        {
            if (response is null)
                return null;

            return new TheCCompanyResult()
            {
                CreateDateTime = response.CreateDateTime,
                WebAddress = response.WebAddress,
                RegisterNumber = response.RegisterNumber,
                RegisterDate = response.RegisterDate,
                PostCode = response.PostCode,
                NationalCode = response.NationalCode,
                Name = response.Name,
                IssuanceDate = response.IssuanceDate,
                FixPhoneNumber = response.FixPhoneNumber,
                FaxNumber = response.FaxNumber,
                EmailAddress = response.EmailAddress,
                AddressDesc = response.AddressDesc,
                SmsNumber = response.SmsNumber,
                ActivityDate = response.ActivityDate,
                TheNajaUnit = NAJAUnitResult.Set(response.TheNajaUnit),
                TheCICompanyType = CICompanyTypeResult.Set(response.TheCICompanyType),
                TheGeoLocation = GeoLocationResult.Set(response.TheGeoLocation),
                TheObjectState = ObjectStateResult.Set(response.TheObjectState),
                TheUnit = UnitResult.Set(response.TheUnit)
            };
        }
    }
}