using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.In.Core.CreateRealCustomerV2.Models
{
    public class OutputRequestModel
    {
        public static string Create(InputRequestModel requestItem, string bankName, DispatcherMessage dispatcherMessage)
        {
            var stringBuilder = new StringBuilder();

            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            var religion = requestItem.ReligionId != null
                ? $@"<parameter key=""religion"" value=""{requestItem.ReligionId}"" type=""constant""/>"
                : $@"<parameter key=""religion"" value=""select id from CategoryElement as C where value='{requestItem.Religion}'"" type=""query""/>";
            var title = requestItem.TitleId != null
                ? $@"<parameter key=""title"" value=""{requestItem.TitleId}"" type=""constant""/>"
                : $@"<parameter key=""title"" value=""select id from CategoryElement as C where value='{requestItem.Title}'"" type=""query""/>";
            var customerGroup = requestItem.CustomerGroupId != null
                ? $@"<parameter key=""customerGroup"" value=""{requestItem.CustomerGroupId}"" type=""constant""/>"
                : $@"<parameter key=""customerGroup"" value=""select id from CategoryElement as C where value='{requestItem.CustomerGroup}'"" type=""query""/>";
            var education = requestItem.EducationId != null
                ? $@"<parameter key=""education"" value=""{requestItem.EducationId}"" type=""constant""/>"
                : $@"<parameter key=""education"" value=""select id from CategoryElement as C where value='{requestItem.Education}'"" type=""query""/>";
            var residentialStatus = requestItem.ResidentialStatusId != null
                ? $@"<parameter key=""residentialStatus"" value=""{requestItem.ResidentialStatusId}"" type=""constant""/>"
                : $@"<parameter key=""residentialStatus"" value=""select id from CategoryElement as C where value='{requestItem.ResidentialStatus}'"" type=""query""/>";
            var surname = requestItem.SurnameId != null
                ? $@"<parameter key=""surname"" value=""{requestItem.SurnameId}"" type=""constant""/>"
                : $@"<parameter key=""surname"" value=""select id from CategoryElement as C where value='{requestItem.Surname}' and C.category.name='SURNAME'"" type=""query""/>";
            var sex = requestItem.SexId != null
                ? $@"<parameter key=""sex"" value=""{requestItem.SexId}"" type=""constant""/>"
                : $@"<parameter key=""sex"" value=""select id from CategoryElement as C where value='{requestItem.Sex}'"" type=""query""/>";
            var registerLocation = requestItem.RegisterLocationId != null
                ? $@"<parameter key=""registerLocation"" value=""{requestItem.RegisterLocationId}"" type=""constant""/>"
                : $@"<parameter key=""registerLocation"" value=""select id from City as C where name='{requestItem.RegisterLocation}'"" type=""query""/>";
            var birthLocation = requestItem.BirthLocationId != null
                ? $@"<parameter key=""birthLocation"" value=""{requestItem.BirthLocationId}"" type=""constant""/>"
                : $@"<parameter key=""birthLocation"" value=""select id from City as C where name='{requestItem.BirthLocation}'"" type=""query""/>";
            var country = requestItem.CountryId != null
                ? $@"<parameter key=""country"" value=""{requestItem.CountryId}"" type=""constant""/>"
                : $@"<parameter key=""country"" value=""select id from Country as C where isoCode='{requestItem.Country}'"" type=""query""/>";
            var birthCountry = requestItem.BirthCountryId != null
                ? $@"<parameter key=""birthCountry"" value=""{requestItem.BirthCountryId}"" type=""constant""/>"
                : $@"<parameter key=""birthCountry"" value=""select id from Country as C where name='{requestItem.BirthCountry}'"" type=""query""/>";
            var marriage = requestItem.MarriageId != null
                ? $@"<parameter key=""marriage"" value=""{requestItem.MarriageId}"" type=""constant""/>"
                : $@"<parameter key=""marriage"" value=""select id from CategoryElement as C where value='{requestItem.Marriage}'"" type=""query""/>";
            var serialType = requestItem.SerialTypeId != null
                ? $@"<parameter key=""serialType"" value=""{requestItem.SerialTypeId}"" type=""constant""/>"
                : $@"<parameter key=""serialType"" value=""select id from ConstantCategoryElement as C where code='{requestItem.SerialType}'"" type=""query""/>";

            stringBuilder.Append($@"<?xml version=""1.0"" encoding=""UTF-8""?>
  <list>
    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/initialization"">
        <usecase pattern=""pattern/customer/create-new-real-customer.txt"" subsystem=""customer"" name=""create-real-customer"">
            <request no=""1""/>
            <request no=""2"">
{religion}{title}{customerGroup}{education}{sex}{registerLocation}{birthLocation}{country}{surname}{marriage}");

            if (requestItem.Country?.Trim().ToLower() != "irn")
                stringBuilder.Append(birthCountry);

            if (requestItem.BirthCertificateNo == "0")
                stringBuilder.Append($@"<parameter key=""newAccessToZeroBirthCertificateNoValue"" value=""true"" type=""constant""/>");

            if (requestItem.MembershipId != null)
            {
                stringBuilder.Append($@"<parameter key=""membership"" value=""{requestItem.MembershipId}"" type=""constant""/>");
            }
            else
            {
                if (!string.IsNullOrEmpty(requestItem.Membership))
                {
                    stringBuilder.Append($@"<parameter key=""membership"" value =""select id from ConstantCategoryElement as ce where ce.code = '{requestItem.Membership}'"" type=""query"" />");
                }
            }


            if (requestItem.IsPolitical != null)
                stringBuilder.Append($@"<parameter key=""isPolitical"" value=""{requestItem.IsPolitical}"" type=""constant""/>");

            if (requestItem.IsIntroductionLetter != null)
                stringBuilder.Append($@"<parameter key=""isIntroductionLetter"" value=""{requestItem.IsIntroductionLetter}"" type=""constant""/>");

            if (!string.IsNullOrEmpty(requestItem.LegalPresenceToDate))
                stringBuilder.Append($@"<parameter key=""legalPresenceToDate"" value=""{requestItem.LegalPresenceToDate}"" type=""constant""/>");

            if (!string.IsNullOrEmpty(requestItem.LegalPresenceFromDate))
                stringBuilder.Append($@"<parameter key=""legalPresenceFromDate"" value=""{requestItem.LegalPresenceFromDate}"" type=""constant""/>");

            if (!string.IsNullOrEmpty(requestItem.StockCode))
                stringBuilder.Append($@"<parameter key=""stockCode"" value=""{requestItem.StockCode}"" type=""constant""/>");

            if (!string.IsNullOrEmpty(requestItem.BirthCertificateIssueDate))
                stringBuilder.Append($@"<parameter key=""birthCertificateIssueDate"" value=""{requestItem.BirthCertificateIssueDate}"" type=""constant""/>");

            if (requestItem.ZoneActivityType.HasValue)
            {
                stringBuilder.Append($@"<parameter key=""zoneActivityType"" value=""{requestItem.ZoneActivityType}"" type=""constant""/>");
            }
            
            if (requestItem.GeographicalAreaOfServiceProvision != null)
                stringBuilder.Append($@"<parameter key=""geographicalAreaOfServiceProvision"" value=""{requestItem.GeographicalAreaOfServiceProvision}"" type=""constant""/>");
            
            if (requestItem.CustomerTypeValue != null)
                stringBuilder.Append($@"<parameter key=""customerTypeValue"" value=""{requestItem.CustomerTypeValue}"" type=""constant""/>");
           
            stringBuilder.Append($@"<parameter key=""birthCertificateNo"" value=""{requestItem.BirthCertificateNo}"" type=""constant""/>
                <parameter key=""birthCertificateSerialNo"" value=""{requestItem.BirthCertificateSerialNo}"" type=""constant""/>
                <parameter key=""firstName"" value=""{requestItem.FirstName}"" type=""constant""/>
                <parameter key=""lastName"" value=""{requestItem.LastName}"" type=""constant""/>
                <parameter key=""fatherName"" value=""{requestItem.FatherName}"" type=""constant""/>
                <parameter key=""birthDate"" value=""{requestItem.BirthDate}"" type=""constant""/>
                <parameter key=""nationalCode"" value=""{requestItem.NationalCode}"" type=""constant""/>
                <parameter key=""nationalCodeSerialNumber"" value=""{requestItem.NationalCodeSerialNumber}"" type=""constant""/>
                <parameter key=""contactNumber"" value=""{requestItem.ContactNumber}"" type=""constant""/>
                <parameter key=""cellPhoneNumber"" value=""{requestItem.CellPhoneNumber}"" type=""constant""/>
                <parameter key=""verifiedCellPhoneNumber"" value=""{requestItem.VerifiedCellPhoneNumber}"" type=""constant""/>
                <parameter key=""registerZoneNumber"" value=""{requestItem.RegisterZoneNumber}"" type=""constant""/>
                {serialType}
                <parameter key=""callFromWebService"" value=""true"" type=""constant""/>
                <parameter key=""dontUseRegister"" value=""true"" type=""constant""/>
                {residentialStatus}
                <parameter key=""motherName"" value=""{requestItem.MotherName}"" type=""constant""/>
                <parameter key=""grandFatherName"" value=""{requestItem.GrandFatherName}"" type=""constant""/>
            </request>
            <request no=""3""/>
            {AddAddressSection(requestItem.Addresses)}
            <request no=""5""/>
            {AddJobSection(requestItem.Jobs, bankName)}
            <request no=""7""/>
            <request no=""8"" use=""false""/>
            <request no=""9"">
            </request>
            {AddRequestNo10(requestItem)} 
            <request no=""11""/>
            {AddRequestNo12(requestItem)}
            {AddRequestNo13(requestItem)}
        </usecase>
    </usecases>
</list>");
            return stringBuilder.ToString();
        }

        private static object AddJobSection(List<Job> jobs, string bankName)
        {

            var sb = new StringBuilder();

            foreach (var job in jobs)
            {
                var jobType = job.JobTypeId != null
                    ? $@"<parameter key=""jobType"" value=""{job.JobTypeId}"" type=""constant""/>"
                    : $@"<parameter key=""jobType"" value=""select id from CategoryElement as C where C.value='{job.JobType}' and C.category.name='JOB_TYPE'"" type=""query""/>";

                sb.Append($@"<request no=""6"">
                                    {jobType}
                                   <parameter key=""description"" value=""{job.JobDescription}"" type=""constant""/>
                                 </request>"
                    );
            }

            return sb.ToString();
        }

        private static string AddAddressSection(List<Address> addresses)
        {
            var sb = new StringBuilder();

            foreach (var address in addresses)
            {
                var type = address.TypeId != null
                    ? $@"<parameter key=""_type"" value=""{address.TypeId}"" type=""constant""/>"
                    : $@"<parameter key=""_type"" value=""select id from CategoryElement as C where value='{address.Type}'"" type=""query""/>";
                var state = address.StateId != null
                    ? $@"<parameter key=""_state"" value=""{address.StateId}"" type=""constant""/>"
                    : $@"<parameter key=""_state"" value=""select id from State as C where name='{address.State}'"" type=""query""/>";
                var city = address.CityId != null
                    ? $@"<parameter key=""_city"" value=""{address.CityId}"" type=""constant""/>"
                    : $@"<parameter key=""_city"" value=""select id from City as C where name='{address.City}'"" type=""query""/>";

                sb.Append($@"
            <request no=""4"">
                <parameter key=""_address"" value=""{address.CustomerAddress}"" type=""constant""/>
                <parameter key=""_email"" value=""{address.Email}"" type=""constant""/>
                <parameter key=""_fax"" value=""{address.Fax}"" type=""constant""/>
                <parameter key=""_postalCode"" value=""{address.PostalCode}"" type=""constant""/>
                <parameter key=""_phoneNo"" value=""{address.PhoneNo}"" type=""constant""/>
                <parameter key=""_telex"" value=""{address.Telex}"" type=""constant""/>
                <parameter key=""_cellphoneNo"" value=""{address.CellphoneNo}"" type=""constant""/>
                <parameter key=""_addressHidden"" value=""{address.AddressHidden}"" type=""constant""/>
                {type}
                {state}
                {city}
                <parameter key=""_mainStreet"" value=""{address.MainStreet}"" type=""constant""/>
                <parameter key=""_alley"" value=""{address.Alley}"" type=""constant""/>
                <parameter key=""_plaque"" value=""{address.Plaque}"" type=""constant""/>
                <parameter key=""_floor"" value=""{address.Floor}"" type=""constant""/>
                <parameter key=""_unit"" value=""{address.Unit}"" type=""constant""/>
                <parameter key=""isReal"" value=""true"" type=""constant""/>
                <parameter key=""isSeparateModeActive"" value=""false"" type=""constant""/>
            </request>");
            }


            return sb.ToString();
        }

        private static string AddRequestNo10(InputRequestModel requestModel)
        {
            string res;
            if (!string.IsNullOrWhiteSpace(requestModel.SignatureOrStampPicture))
                res = $@"<request no=""10"">
                <parameter key=""identificationDocsType"" value=""SIGNATURE_AND_STAMP"" type=""constant""/>
                <parameter key=""description"" value=""enter your description here"" type=""constant""/>
                <parameter key=""picture"" value=""{requestModel.SignatureOrStampPicture}"" type=""constant"">                                   
                </parameter>
            </request>";
            else if (requestModel.IdentificationDocs != null && requestModel.IdentificationDocs.Any())
            {
                StringBuilder stringBuilder = new StringBuilder();
                foreach (var item in requestModel.IdentificationDocs)
                {
                    stringBuilder.Append($@"<request no=""10"">
                                <parameter key=""identificationDocsType"" value=""{item.IdentificationDocsType}"" type=""constant""/>
                                <parameter key=""description"" value=""{item.Description}"" type=""constant""/>
                                <parameter key=""picture"" value=""{item.Picture}"" type=""constant""></parameter>
                            </request>");
                }
                return stringBuilder.ToString();
            }
            else
                res = @"<request no=""10"" use=""false""/>";

            return res;
        }

        private static string AddRequestNo12(InputRequestModel requestModel)
        {
            if (requestModel.IdentificationInfo != null && requestModel.IdentificationInfo.Any())
            {
                StringBuilder stringBuilder = new StringBuilder();
                foreach (var item in requestModel.IdentificationInfo)
                {
                    stringBuilder.Append($@"<request no=""12"">
                                <parameter key=""identificationInfoType"" value=""{item.IdentificationInfoType}"" type=""constant""/>
                                <parameter key=""identificationInfoNumber"" value=""{item.IdentificationInfoNumber}"" type=""constant""/>
                                <parameter key=""issueDate"" value=""{item.IssueDate}"" type=""constant""/>
                                <parameter key=""toDate"" value=""{item.ToDate}"" type=""constant""></parameter>
                            </request>");
                }
                return stringBuilder.ToString();
            }
            return @"<request no=""12"" use=""false""/>";
        }

        private static string AddRequestNo13(InputRequestModel requestModel)
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append($@"<request no=""13"">
<parameter key=""callFromWebService"" value=""true"" type=""constant""/>");
            if (!string.IsNullOrEmpty(requestModel.YearlySalary))
            {
                stringBuilder.Append($@"<parameter key=""yearlySalary"" value=""{requestModel.YearlySalary}"" type=""constant""/>");
            }
            if (!string.IsNullOrEmpty(requestModel.Tavoni))
            {
                stringBuilder.Append($@"<parameter key=""tavoni"" value=""{requestModel.Tavoni}"" type=""constant""/>");
            }
            if (!string.IsNullOrWhiteSpace(requestModel.LatinFirstName))
            {
                stringBuilder.Append($@"<parameter key=""firstName"" value=""{requestModel.LatinFirstName}"" type=""constant""/>");
            }
            if (!string.IsNullOrWhiteSpace(requestModel.LatinLastName))
            {
                stringBuilder.Append($@"<parameter key=""lastName"" value=""{requestModel.LatinLastName}"" type=""constant""/>");
            }
            if (!string.IsNullOrWhiteSpace(requestModel.LatinFatherName))
            {
                stringBuilder.Append($@"<parameter key=""fatherName"" value=""{requestModel.LatinFatherName}"" type=""constant""/>");
            }
            if (!string.IsNullOrWhiteSpace(requestModel.LatinAddress))
            {
                stringBuilder.Append($@"<parameter key=""address"" value=""{requestModel.LatinAddress}"" type=""constant""/>");
            }
            if (!string.IsNullOrEmpty(requestModel.CustomerLevelSelect))
            {
                stringBuilder.Append($@"<parameter key=""customerLevelSelect"" value=""select id from CustomerLevel where levelTitle = '{requestModel.CustomerLevelSelect}'""/>");
            }

            stringBuilder.Append("</request>");
            return stringBuilder.ToSafeString();
        }
    }
}
