using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Proxy.SabteAsnad.GetLatestInfo.Models.SubModels
{
    public class NixResultData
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

        public CompanyTypeResponse CompanyType { get; set; }

        public NajaUnitResponse NajaUnit { get; set; }

        public GeoLocationResponse GeoLocation { get; set; }

        public ObjectStateResponse ObjectState { get; set; }

        public UnitResponse Unit { get; set; }

        public string WebAddress { get; set; }
    }

    public class SabteAsnadResultData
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

        public string ActivityDate { get; set; }

        public NajaUnitResult TheNajaUnit { get; set; }

        public CompanyTypeResult TheCICompanyType { get; set; }

        public GeoLocationResult TheGeoLocation { get; set; }

        public ObjectStateResult TheObjectState { get; set; }

        public UnitResult TheUnit { get; set; }

        public static SabteAsnadResultData Set(NixResultData nixResponse)
        {
            if (nixResponse == null) 
                return null;

            return new SabteAsnadResultData()
            {
                CreateDateTime = nixResponse.CreateDateTime,
                WebAddress = nixResponse.WebAddress,
                RegisterNumber = nixResponse.RegisterNumber,
                RegisterDate = nixResponse.RegisterDate,
                PostCode = nixResponse.PostCode,
                NationalCode = nixResponse.NationalCode,
                Name = nixResponse.Name,
                IssuanceDate = nixResponse.IssuanceDate,
                FixPhoneNumber = nixResponse.FixPhoneNumber,
                FaxNumber = nixResponse.FaxNumber,
                EmailAddress = nixResponse.EmailAddress,
                AddressDesc = nixResponse.AddressDescription,
                SmsNumber = nixResponse.SmsNumber,
                ActivityDate = nixResponse.ActivityEndDate,
                TheNajaUnit = NajaUnitResult.Create(nixResponse.NajaUnit),
                TheCICompanyType = CompanyTypeResult.Create(nixResponse.CompanyType),
                TheGeoLocation = GeoLocationResult.Create(nixResponse.GeoLocation),
                TheObjectState = ObjectStateResult.Create(nixResponse.ObjectState),
                TheUnit = UnitResult.Create(nixResponse.Unit)
            };
        }
    }
}
