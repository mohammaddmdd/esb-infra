

namespace Mediator.Proxy.SabteAsnad.GetLatestInfoV2.Models.SubModels
{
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

        public List<CompanyTag> TheCCompanyTagList { get; set; }

        public NajaUnit TheNajaUnit { get; set; }

        public CompanyType TheCiCompanyType { get; set; }

        public GeoLocation TheGeoLocation { get; set; }

        public ObjectState TheObjectState { get; set; }

        public Unit TheUnit { get; set; }
    }
}
