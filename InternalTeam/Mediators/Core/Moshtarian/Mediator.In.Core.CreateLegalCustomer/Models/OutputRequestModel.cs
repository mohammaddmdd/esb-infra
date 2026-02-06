using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Linq;
using System.Text;

namespace Mediator.In.Core.CreateLegalCustomer.Models
{
    public class OutputRequest
    {
        public static class OutputRequestModel
        {
            public static string GenerateXmlRequest(InputRequestModel requestItem, DispatcherMessage dispatcherMessage)
            {
                var sb = new StringBuilder();
                var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
                var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

                sb.Append($@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                    <list>
                                        <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/initialization"">
                                            <usecase pattern=""pattern/customer/create-legal-customer.txt"" subsystem=""customer"" name=""create-legal-customer"">
                                            <request no=""1"">
                                            </request>
                                            <request no=""2"">
                                                <parameter key=""customerGroup"" value=""{requestItem.CustomerGroup}"" type=""constant""/>
                                                <parameter key=""registerationLocation"" value=""{requestItem.RegisterLocation}"" type=""constant""/>
                                                <parameter key=""city"" value=""{requestItem.City}"" type=""constant""/>
                                                <parameter key=""country"" value=""{requestItem.Country}"" type=""constant""/>
                                                <parameter key=""institute"" value=""{requestItem.Institute}"" type=""constant""/>
                                                <parameter key=""registerUnitId"" value=""{requestItem.RegisterUnitId}"" type=""constant""/>
                                                <parameter key=""economicalSection"" value=""{requestItem.EconomicalSection}"" type=""constant""/>
                                                <parameter key=""residentialStatus"" value=""{requestItem.ResidentialStatus}"" type=""constant""/>
                                                <parameter key=""registerCountry"" value=""{requestItem.RegisterCountry}"" type=""constant""/>
                                                <parameter key=""regDate"" value=""{requestItem.RegisterDate}"" type=""constant""/>
                                                <parameter key=""assets"" value=""{requestItem.Assets}"" type=""constant""/>
                                                <parameter key=""registeredCapital"" value=""{requestItem.RegisteredCapital}"" type=""constant""/>
                                                <parameter key=""salesAmount"" value=""{requestItem.SalesAmount}"" type=""constant""/>
                                                <parameter key=""nationalCode"" value=""{requestItem.NationalCode}"" type=""constant""/>
                                                <parameter key=""economicalCode"" value=""{requestItem.EconomicalCode}"" type=""constant""/>
                                                <parameter key=""registerationNo"" value=""{requestItem.RegisterationNo}"" type=""constant""/>
                                                <parameter key=""legalActivityType"" value=""{requestItem.LegalActivityType}"" type=""constant""/>
                                                <parameter key=""legalOwnerShipType"" value=""{requestItem.LegalOwnerShipType}"" type=""constant""/>
                                                <parameter key=""contactNumber"" value=""{requestItem.ContactNumber}"" type=""constant""/>
                                                <parameter key=""name"" value=""{requestItem.Name}"" type=""constant""/>
                                                <parameter key=""practitionerCount"" value=""{requestItem.PractitionerCount}"" type=""constant""/>
                                                <parameter key=""callFromWebService"" value=""{requestItem.CallFromWebService}"" type=""constant""/>
                                                <parameter key=""establishmentType"" value=""{requestItem.EstablishmentType}"" type=""constant""/>
                                                <parameter key=""financialEstablishmentType"" value=""{requestItem.FinancialEstablishmentType}"" type=""constant""/>
                                                <parameter key=""cellPhoneNumber"" value=""{requestItem.CellPhoneNumber}"" type=""constant""/>
                                                <parameter key=""verifiedCellPhoneNumber"" value=""false"" type=""constant""/>
                                                <parameter key=""officialPaperDate"" value=""{requestItem.OfficialPaperDate}"" type=""constant""/>
                                                <parameter key=""adNumber"" value=""{requestItem.AdNumber}"" type=""constant""/>
                                                <parameter key=""advertisementDate"" value=""{requestItem.AdvertisementDate}"" type=""constant""/>
                                                <parameter key=""officialPaperNumber"" value=""{requestItem.OfficialPaperNumber}"" type=""constant""/>
                                                <parameter key=""isPolitical"" value=""{requestItem.IsPolitical}"" type=""constant""/>
                                                <parameter key=""legalPresenceFromDate"" value=""{requestItem.LegalPresenceFromDate}"" type=""constant""/>
                                                <parameter key=""legalPresenceToDate"" value=""{requestItem.LegalPresenceToDate}"" type=""constant""/>
                                                <parameter key=""isIntroductionLetter"" value=""{requestItem.IsIntroductionLetter}"" type=""constant""/>
                                                <parameter key=""customerTypeValue"" value=""{requestItem.CustomerTypeValue}"" type=""constant""/>
                                            </request>
                                            <request no=""3"">
                                            </request>
                                            <request no=""4""/>
                                            {AddRequestNo5(requestItem)}
                                           
                                            <request no=""6"" use=""false""/>
                                            {AddRequestNo7(requestItem)}
                                            <request no=""8"">
                                            </request>
                                            {AddRequestNo9(requestItem)}
                                            <request no=""10"">
                                                <parameter key=""callFromWebService"" value=""{requestItem.CallFromWebService}"" type=""constant""/>
                                                <parameter key=""yearlySalary"" value=""{requestItem.YearlySalary}"" type=""constant""/>
                                                <parameter key=""activityLevelSelect"" value=""{requestItem.ActivityLevelSelect}"" type=""constant""/>
                                                <parameter key=""activityLevelValue"" value=""{requestItem.ActivityLevelValue}"" type=""constant""/>
                                                <parameter key=""name"" value=""{requestItem.LatinName}"" type=""constant""/>
                                                <parameter key=""address"" value=""{requestItem.LatinAddress}"" type=""constant""/>
                                                <parameter key=""cardNumber"" value=""{requestItem.Commerce?.CardNumber}"" type=""constant""/>
                                                <parameter key=""description"" value=""{requestItem.Commerce?.Description}"" type=""constant""/>
                                                <parameter key=""endDate"" value=""{requestItem.Commerce?.EndDate}"" type=""constant""/>
                                                <parameter key=""relatedCustomerNumber"" value=""{requestItem.Commerce?.RelatedCustomerNumber}"" type=""constant""/>
                                                <parameter key=""registerLocation"" value=""{requestItem.Commerce?.RegisterLocation}"" type=""constant""/>
                                            </request>
                                </usecase>
                            </usecases>
                        </list>");
                return sb.ToString();
            }

            private static string AddRequestNo5(InputRequestModel requestItem)
            {
                StringBuilder stringBuilder = new StringBuilder();
                if (requestItem.Addresses != null && requestItem.Addresses.Any())
                {
                    foreach (var item in requestItem.Addresses)
                    {
                        stringBuilder.Append($@" <request no=""5"">
                                                <parameter key=""_address"" value=""{item.Address}"" type=""constant""/>
                                                <parameter key=""_email"" value=""{item.Email}"" type=""constant""/>
                                                <parameter key=""_fax"" value=""{item.Fax}"" type=""constant""/>
                                                <parameter key=""_postalCode"" value=""{item.PostalCode}"" type=""constant""/>
                                                <parameter key=""_phoneNo"" value=""{item.PhoneNo}"" type=""constant""/>
                                                <parameter key=""_telex"" value=""{item.Telex}"" type=""constant""/>
                                                <parameter key=""_cellphoneNo"" value=""{item.CellphoneNo}"" type=""constant""/>
                                                <parameter key=""_addressHidden"" value=""{item.AddressHidden}"" type=""constant""/>
                                                <parameter key=""_type"" value=""{item.Type}"" type=""constant""/>
                                                <parameter key=""_state"" value=""{item.State}"" type=""constant""/>
                                                <parameter key=""_city"" value=""{item.CityId}"" type=""constant""/>
                                                <parameter key=""_mainStreet"" value=""{item.MainStreet}"" type=""constant""/>
                                                <parameter key=""_alley"" value=""{item.Alley}"" type=""constant""/>
                                                <parameter key=""_plaque"" value=""{item.Plaque}"" type=""constant""/>
                                                <parameter key=""_floor"" value=""{item.Floor}"" type=""constant""/>
                                                <parameter key=""_unit"" value=""{item.Unit}"" type=""constant""/>
                                                <parameter key=""isReal"" value=""false"" type=""constant""/>
                                                <parameter key=""isSeparateModeActive"" value=""false"" type=""constant""/>
                                            </request>");
                    }
                }
                return stringBuilder.ToString();
            }

            private static string AddRequestNo9(InputRequestModel requestItem)
            {
                string res;
                if (requestItem.IdentificationDocs != null && requestItem.IdentificationDocs.Any())
                {
                    StringBuilder stringBuilder = new StringBuilder();
                    foreach (var item in requestItem.IdentificationDocs)
                    {
                        stringBuilder.Append($@"<request no=""9"">
                                                <parameter key=""identificationDocsType"" value=""{item.IdentificationDocsType}"" type=""constant""/>
                                                <parameter key=""description"" value=""{item.Description}"" type=""constant""/>
                                                <parameter key=""picture"" value=""{item.Picture}"" type=""constant""/>
                                            </request>");
                    }
                    return stringBuilder.ToString();
                }
                else
                    res = @$" <request no=""9"" use=""false"">
                             </request>";

                return res;
            }

            private static string AddRequestNo7(InputRequestModel requestItem)
            {
                string res;
                if (requestItem.Relations != null && requestItem.Relations.Any())
                {
                    StringBuilder stringBuilder = new StringBuilder();
                    foreach (var item in requestItem.Relations)
                    {
                        stringBuilder.Append($@"<request no=""7"">
                                                <parameter key=""customerNumber"" value=""{item.CustomerNumber}"" type=""constant""/>
                                                <parameter key=""_relationType"" value=""{item.RelationType}""  type=""constant""/>
                                                <parameter key=""startDate"" value=""{item.StartDate}"" type=""constant""/>
                                                <parameter key=""endDate"" value=""{item.EndDate}"" type=""constant""/>
                                                <parameter key=""votingRights"" value=""{item.VotingRights}"" type=""constant""/>
                                                <parameter key=""proxyNumber"" value=""{item.ProxyNumber}"" type=""constant""/>
                                                <parameter key=""_sharePercent"" value=""{item.SharePercent}"" type=""constant""/>
                                                <parameter key=""representativeNumber"" value=""{item.RepresentativeNumber}"" type=""constant""/>
                                                <parameter key=""unLimitedDate"" value=""{item.UnLimitedDate}"" type=""constant""/>
                                            </request>");
                    }
                    return stringBuilder.ToString();
                }
                else
                    res = @$" <request no=""7"" use=""false"">
                             </request>";

                return res;
            }
        }
    }
}
