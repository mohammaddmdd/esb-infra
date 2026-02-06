using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.CIF.GetAccountInfo
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var xmlElement = XElement.Load(new MemoryStream(dispatcherMessage.BodyBytes));
                if (IsBadRequest(xmlElement))
                {
                    var message = await requestManager.GetResultMessageByRsCode(1038);
                    dispatcherMessage.EndPointResponse = FillFailedTemplateResult(message.FaMessage);
                    dispatcherMessage.ContentType = "text/xml";
                }
                else
                {
                    var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
                    var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
                    var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
                    var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

                    dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                <list version=""2"">
                                    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                        <usecase name=""get-account-info"">
                                            <parameter key=""depositNumberOrIBAN"" value=""{xmlElement.GetXmlPropValue("arg1")}"" type=""constant""/>
                                        </usecase>
                                    </usecases>
                                </list>";

                    dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                }
            }
            catch (MediatorException mex)
            {
                throw mex;
            }

            catch (Exception ex)
            {

                logger.MediatorInFlowCatch("UnhanledInflowException", ex);
                var message = await requestManager.GetResultMessageByRsCode(0);
                message.EnMessage = "UNSUCCESSFUL";
                dispatcherMessage.EndPointResponse = FillFailedTemplateResult(message.EnMessage);
                dispatcherMessage.ContentType = "application/xml";
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dynamic serializedResult = null;
                await Policy<dynamic>
                  .Handle<InvalidOperationException>()
                  .FallbackAsync(async (cancellationToken) => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                  .ExecuteAsync(async () => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<AccountVO>());

                string result;

                switch (serializedResult)
                {
                    case AccountVO response:
                        dispatcherMessage.EndPointResponse = response.RsCode.ToLower() == "de_01" ? FillSuccessTemplateResult(response) : FillFailedTemplateResult(response.ErrorMessage);
                        break;
                    case GeneralVO generalVo:
                        dispatcherMessage.EndPointResponse = FillFailedTemplateResult(generalVo.errorMessage);
                        break;
                    default:
                        var message = await requestManager.GetResultMessageByRsCode(0);
                        dispatcherMessage.EndPointResponse = FillFailedTemplateResult(message.FaMessage);
                        break;
                }
                dispatcherMessage.ContentType = "text/xml";
            }
            catch (MediatorException mex)
            {
                throw mex;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("UnhanledOutFlowException", ex);
                var message = await requestManager.GetResultMessageByRsCode(0);
                message.EnMessage = "UNSUCCESSFUL";
                dispatcherMessage.EndPointResponse = FillFailedTemplateResult(message.EnMessage);
                dispatcherMessage.FlowState = false;
            }
        }

        private static bool IsBadRequest(XElement model)
        {
            return string.IsNullOrWhiteSpace(model.GetXmlPropValue("arg0")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("arg1"));
        }

        private string FillSuccessTemplateResult(AccountVO result)
        {
            var innerCustomer = new StringBuilder();

            foreach (var item in result.CustomerList.SearchEsbLegalCustomerVO)
                innerCustomer.Append(SepahCustomerXmlCreator(item, result.Iban));

            foreach (var item in result.CustomerList.SearchEsbRealCustomerVO)
                innerCustomer.Append(SepahCustomerXmlCreator(item, result.Iban));

            var oldAccountTypeNumber = result.OtherValues.GetValue("oldAccountTypeNumber");
            int.TryParse(oldAccountTypeNumber, out var index);
            var accountType = index.GetAccountTypeValue();

            var accountCustomerTypeName = result.AccountCustomerTypeVO?.Name?.ToUpper()?.Split("_")?.ToArray();
            var accountOwnershipTypeName = result.AccountOwnershipType?.Name?.ToUpper();
            if (accountCustomerTypeName != null && accountCustomerTypeName.Any())
            {
                if (accountCustomerTypeName.Contains("SINGLE"))
                {
                    switch (accountOwnershipTypeName)
                    {
                        case "LEGAL_IRANIAN":
                        case "LEGAL_FOREIGN":
                            result.AccountOwnershipType.Name = "LEGAL";
                            break;
                        case "REAL_IRANIAN":
                        case "REAL_FOREIGN":
                            result.AccountOwnershipType.Name = "REAL";
                            break;
                    }
                }
                if (accountCustomerTypeName.Contains("SHARE"))
                {
                    result.AccountOwnershipType.Name = "REAL_JOINT";
                }
            }

            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                       <S:Header>
                          <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAIiABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgxMjA1LjYyOAAdd2VibG9naWMuYXBwLkhvc3RzQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk5MDMyNi41MzEAJndlYmxvZ2ljLmFwcC5BY2NvdW50TWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5OTAzMTguOTk4ABt3ZWJsb2dpYy5hcHAuQ0lGQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDgxMy41ODkAIndlYmxvZ2ljLmFwcC5Mb2dTZXJ2aWNlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk4MTAwMy44MQAjd2VibG9naWMuYXBwLk1lcmNoYW50V2ViU2VydmljZV9lYXIAAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AA5WMTM5ODEwMTguMzAwMAAA</WorkContext>
                       </S:Header>
                       <S:Body>
                          <ns0:getAccountInfoResponse xmlns:ns0=""http://ws.sepah.com/"">
                            <return>
                                <accNum>{result.AccNum.ToZeroDefault().Replace(".", "").ToSafeLong()}</accNum>
                                <iban>{result.Iban}</iban>
                                <accountOwnershipType>{result.AccountOwnershipType.Name}</accountOwnershipType>
                                <accountStatus>{(string.IsNullOrEmpty(result.AccountStatus.Name) ? "NORMAL" : result.AccountStatus.Name)}</accountStatus>
                                <accountType>{(string.IsNullOrEmpty(accountType) ? "OTHER" : accountType)}</accountType>
                                <actualAmount>{result.ActualAmount.ToSafeLong()}</actualAmount>
                                <availableAmount>{result.AvailableAmount.ToSafeLong()}</availableAmount>
                                <bedAmount>{result.BedAmount.ToSafeLong()}</bedAmount>
                                <besAmount>{result.BesAmount.ToSafeLong()}</besAmount>
                                <blockAmount>{result.BlockAmount.ToSafeLong()}</blockAmount>
                                <blockDate>{result.BlockDate.ToSafeSepahDate()}</blockDate>
                                <createBranchCode>{result.CreateBranchCode.ToSafeInt()}</createBranchCode>
                                <createDate>{result.CreateDate.ToSafeSepahDate()}</createDate>
                                  {innerCustomer}
                                <haveSupportType>{result.AccountHaveSupportType.Name}</haveSupportType>
                                <iban>{result.Iban}</iban>
                                <lastChangeDate>{result.LastChangeDate.ToSafeSepahDate()}</lastChangeDate>
                                <rightOfWithdrawalType>{(string.IsNullOrEmpty(result.RightOfWithdrawalType.Name) ? "HAVE_NOT_SUPPORT" : result.RightOfWithdrawalType.Name)}</rightOfWithdrawalType>
                                <signCount>{result.SignCount.ToSafeInt()}</signCount>
                                <signDescription>{result.SignDescription.ToSafeString()}</signDescription>
                                <stampCount>{result.StampCount.ToSafeInt()}</stampCount>
                                <trusteeBranchCode>{result.TrusteeBranchCode.ToSafeInt()}</trusteeBranchCode>
                                <id>0</id>
                             </return>
                          </ns0:getAccountInfoResponse>
                       </S:Body>
                    </S:Envelope>";
        }

        private string SepahCustomerXmlCreator(Customer customer, string ibanNumber)
        {
            var customerBuilder = new StringBuilder();

            customerBuilder.Append($@"<customerList>                                
                                <CId>{customer.Cid.ToSafeLong()}</CId>
                                <customerId>{customer.CustomerId.ToSafeLong()}</customerId>
                                <addressList>                                   
                                   <address>{customer.Address}</address>
                                   <addressType>{DefaultValue(customer.AddressType, "OTHER")}</addressType>                                   
                                   <customerId>{customer.CustomerId.ToSafeLong()}</customerId>
                                   <eparchyCode>{customer.EparchyCode.ToSafeInt()}</eparchyCode>
                                   <postalCode>{customer.PostCode}</postalCode>
                                   <provinceCode>{customer.ProvinceCode.ToSafeInt()}</provinceCode>
                                   <countryCode>0</countryCode>
                                   <cityName>{customer.CityName}</cityName>
                                </addressList>
                                <approverDate>{customer.ApproveDate.ToSafeSepahDate()}</approverDate>        
                                <approverType>{DefaultValue(customer.ApproveType, "OTHER")}</approverType>
                                <customerType>{DefaultValue(customer.CustomerType, "NULL")}</customerType>                                
                                <createDate>{customer.CreateDate.ToSafeSepahDate()}</createDate>
                                <createTime>{customer.CreateTime}</createTime>
                                <ibanNumber>{ibanNumber}</ibanNumber>                                 
                                <Telephone>{customer.CellphoneNo}</Telephone>
                                <mailboxList>                                   
                                   <customerId>{customer.CustomerId.ToSafeLong()}</customerId>   
                                   <mailboxNumber></mailboxNumber>
                                   <mailboxNumberType>OTHER</mailboxNumberType>
                                </mailboxList>
                                <shahab>{customer.Shahab.ToSafeLong()}</shahab>                                
                                <telephoneList>                                    
                                   <customerId>{customer.CustomerId.ToSafeLong()}</customerId>
                                   <telephoneNumber>{customer.CellphoneNo.ToSafeLong()}</telephoneNumber>    
                                   <telephoneType>OTHER</telephoneType>
                                </telephoneList>
                                <telephoneList>                                   
                                   <customerId>{customer.CustomerId.ToSafeLong()}</customerId>
                                   <telephoneNumber>{customer.CellphoneNumber.ToSafeLong()}</telephoneNumber>   
                                   <telephoneType>OTHER</telephoneType>
                                </telephoneList>
                                <validateCustomer>{DefaultValue(customer.ValidateCustomer, "NOTSENDED")}</validateCustomer>
                                <id>0</id>
                                <emailList>
                                    <customerId>{customer.Cid.ToSafeLong()}</customerId>
                                    <email></email>
                                    <emailType>OTHER</emailType>
                                </emailList>
                                <customerImage></customerImage>");
            switch (customer)
            {
                case SearchEsbLegalCustomerVO legalCustomer:
                    //legalCustomer Share Data
                    customerBuilder.Append($@"<registerDate>{legalCustomer.RegisterDate.ToSafeSepahDate()}</registerDate>
                                <registerNumber>{legalCustomer.RegisterNumber}</registerNumber>
                                <address>{legalCustomer.Address}</address>
                                <zipCode>{legalCustomer.PostCode}</zipCode>");

                    if (legalCustomer.CustomerType.ToLowerInvariant() == "legalcustomer")
                        customerBuilder.Append($@"<nameDescPe>{legalCustomer.NameDescPe}</nameDescPe>
                                <nationalId>{legalCustomer.NationalId.ToSafeLong()}</nationalId>
                                <postCode>{legalCustomer.PostCode}</postCode>                                                                                                                                
                                <nationalIdPaperDate>0</nationalIdPaperDate>
                                <nationalIdPaperNumber></nationalIdPaperNumber>
                                <registerNumberPaperDate>0</registerNumberPaperDate>
                                <registerNumberPaperNumber></registerNumberPaperNumber>
                                <parentRegisterUnit></parentRegisterUnit>
                                <registerUnit></registerUnit>
                                <registerUnitPaperNumber></registerUnitPaperNumber>
                                <registerUnitPaperDate>0</registerUnitPaperDate>
                                <fullNamePaperDate>0</fullNamePaperDate>
                                <fullNamePaperNumber></fullNamePaperNumber>
                                <legalPersonType></legalPersonType>
                                <legalPersonTypePaperDate>0</legalPersonTypePaperDate>
                                <legalPersonTypePaperNum></legalPersonTypePaperNum>
                                <residencyPaperDate>0</residencyPaperDate>
                                <residencyPaperNumber></residencyPaperNumber>
                                <settleSignatureTitle></settleSignatureTitle>
                                <lastSettleDate>0</lastSettleDate>
                                <settleAddress></settleAddress>
                                <froumNumber></froumNumber>
                                <froumDesc></froumDesc>
                                <froumDate></froumDate>
                                <breakupDate>0</breakupDate>
                                <breakupPaperDate>0</breakupPaperDate>
                                <breakupPaperNumber></breakupPaperNumber>
                                <settleDate>0</settleDate>
                                <settlePaperDate>0</settlePaperDate>
                                <settlePaperNumber></settlePaperNumber>
                                <umlautDate>0</umlautDate>
                                <umlautPaperDate>0</umlautPaperDate>
                                <umlautPaperNumber></umlautPaperNumber>
                                <nationalIdUmlautCode></nationalIdUmlautCode>
                                <residency></residency>");
                    else
                        customerBuilder.Append($@"<name>{legalCustomer.Name}</name>
                                <registerCountry>{DefaultValue(GetSepahCountry(legalCustomer.RegisterCountry), "UNKNOWN")}</registerCountry>
                                <country>{DefaultValue(GetSepahCountry(legalCustomer.RegisterCountry), "UNKNOWN")}</country>  
                                <postCode>{legalCustomer.PostCode}</postCode>                                
                                <registerNumber>{legalCustomer.RegisterNumber}</registerNumber>
                                <universalId>{legalCustomer.UniversalId}</universalId>
                                <email>{legalCustomer.Email}</email>
                                <city>{customer.CityName}</city>
                                <latinName></latinName>
                                <oldName></oldName>
                                <oldLatinName></oldLatinName>
                                <shortName></shortName>
                                <ownerId>0</ownerId>
                                <companyType>OTHER</companyType>
                                <ownershipType>OTHER</ownershipType>
                                <companyActivity>OTHER</companyActivity>                                
                                <Telephone></Telephone>
                                <fax></fax>                                
                                <addressZoneCode></addressZoneCode>
                                <traceNumber></traceNumber>");
                    break;
                case SearchEsbRealCustomerVO realCustomer:
                    //realCustomer Share Data
                    customerBuilder.Append($@"<genderType>{DefaultValue(realCustomer.GenderType, "OTHER")}</genderType>
                                <firstName>{realCustomer.FirstName}</firstName>
                                <lastName>{realCustomer.LastName}</lastName>
                                <fatherName>{realCustomer.FatherName}</fatherName>
                                <birthDate>{realCustomer.BirthDate.ToSafeSepahDate()}</birthDate>
                                <birthCityName>{realCustomer.BirthCityName}</birthCityName>
                                <zipCode>{realCustomer.PostCode}</zipCode>
                                <postCode>{realCustomer.PostCode}</postCode>");

                    if (realCustomer.CustomerType.ToLowerInvariant() == "realcustomer")
                        customerBuilder.Append($@"
                                <birthCityCode>{realCustomer.BirthCityCode.ToSafeLong()}</birthCityCode>
                                <identificationNumber>{realCustomer.IdentificationNumber.ToSafeLong()}</identificationNumber>                               
                                <serialNumber>{realCustomer.SerialNumber.ToSafeLong()}</serialNumber>
                                <nationalCode>{realCustomer.NationalCode.ToSafeLong()}</nationalCode>
                                <seriNumber>{realCustomer.SeriNumber}</seriNumber>                                                            
                                <nationality>{DefaultValue(GetSepahCountry(realCustomer.Nationality), "UNKNOWN")}</nationality>                                
                                <deathStatus>{DefaultValue(realCustomer.DeathStatus, "0")}</deathStatus>
                                <birthCountryCode>0</birthCountryCode>
                                <nationCodeExpireDate>0</nationCodeExpireDate>
                                <passportNumber></passportNumber>
                                <degreeType>{DefaultValue(realCustomer.DegreeType, "OTHER")}</degreeType>
                                <degreeFieldCode>0</degreeFieldCode>
                                <degreeFieldName></degreeFieldName>
                                <jobCode>0</jobCode>
                                <jobName></jobName>
                                <marriageType>{DefaultValue(realCustomer.MarriageType, "OTHER")}</marriageType>
                                <marriageDate>0</marriageDate>
                                <bookNumber>0</bookNumber>
                                <bookRow></bookRow>
                                <officeCode></officeCode>");
                    else
                        //ForeignRealCustomer
                        customerBuilder.Append($@"<identificationDocumentNumber>{realCustomer.IdentificationDocumentNumber}</identificationDocumentNumber>
                                <identificationDocumentType>{DefaultValue(realCustomer.IdentificationDocumentType, "GOZARNAMEH")}</identificationDocumentType>
                                <nationality>{DefaultValue(GetSepahCountry(realCustomer.Nationality), "UNKNOWN")}</nationality>
                                <birthCountry>{DefaultValue(GetSepahCountry(realCustomer.BirthCountry), "UNKNOWN")}</birthCountry>
                                <universalId></universalId>
                                <latinFirstName>{realCustomer.LatinFirstName}</latinFirstName>
                                <latinLastName>{realCustomer.LatinLastName}</latinLastName>
                                <ancestorName></ancestorName>                                
                                <traceNumber></traceNumber>");
                    break;
            }
            customerBuilder.Append("</customerList>");
            return customerBuilder.ToString();
        }

        private string FillFailedTemplateResult(string message)
        {
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                       <S:Header>
                          <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAIiABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgxMjA1LjYyOAAdd2VibG9naWMuYXBwLkhvc3RzQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk5MDMyNi41MzEAJndlYmxvZ2ljLmFwcC5BY2NvdW50TWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5OTAzMTguOTk4ABt3ZWJsb2dpYy5hcHAuQ0lGQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDgxMy41ODkAIndlYmxvZ2ljLmFwcC5Mb2dTZXJ2aWNlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk4MTAwMy44MQAjd2VibG9naWMuYXBwLk1lcmNoYW50V2ViU2VydmljZV9lYXIAAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AA5WMTM5ODEwMTguMzAwMAAA</WorkContext>
                       </S:Header>
                       <S:Body>
                          <ns0:getAccountInfoResponse xmlns:ns0=""http://ws.sepah.com/"">
                             <return>
                                <errorMessageList>
                                   <dbSchemaType>HOST</dbSchemaType>
                                   <description>{message}</description>
                                   <errorCode>UNSUCCESSFUL</errorCode>
                                </errorMessageList>
                             </return>
                          </ns0:getAccountInfoResponse>
                       </S:Body>
                    </S:Envelope>";
        }

        private string DefaultValue(string value, string defaultValue)
        {
            return string.IsNullOrWhiteSpace(value) ? defaultValue : value;
        }

        private static string GetSepahCountry(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return "UNKNOWN";

            return Mappings.TryGetValue(input.ToUpper(), out string mapItem) ? mapItem : "UNKNOWN";
        }

        private static readonly Dictionary<string, string> Mappings = new Dictionary<string, string>()
            {
                {"IRN", "IRAN"},
                {"AFG", "AFGHANISTAN"},
                {"ALB", "ALBANIA"},
                {"ASM", "AMERICAN_SAMOA"},
                {"AND", "ANDORRA"},
                {"AGO", "ANGOLA"},
                {"AIA", "ANGUILLA"},
                {"ATG", "ANTIGUA_AND_BARBUDA"},
                {"ARG", "ARGENTINE"},
                {"ARM", "ARMENIA"},
                {"ABW", "ARUBA"},
                {"AUS", "AUSTRALIA"},
                {"AUT", "AUSTRIA"},
                {"AZE", "AZERBAIJAN"},
                {"BHS", "BAHAMAS"},
                {"BHR", "BAHRAIN"},
                {"BGD", "BANGLADESH"},
                {"BRB", "BARBADOS"},
                {"BLR", "BELARUS"},
                {"BEL", "BELGIUM"},
                {"BLZ", "BELIZE"},
                {"BEN", "BENIN"},
                {"BMU", "BERMUDA"},
                {"BTN", "BHUTAN"},
                {"BOL", "BOLIVIA"},
                {"BIH", "BOSNIA_AND_HERZEGOVINA"},
                {"BWA", "BOTSWANA"},
                {"BRA", "BRAZIL"},
                {"VGB", "VIRGIN_ISLANDS"},
                {"BRN", "BRUNEI"},
                {"BGR", "BULGARIA"},
                {"BFA", "BURKINA_FASO"},
                {"BDI", "BURUNDI"},
                {"KHM", "CAMBODIA"},
                {"CMR", "CAMEROON"},
                {"CAN", "CANADA"},
                {"CPV", "CAPE_VERDE"},
                {"CYM", "CAYMAN_ISLANDS"},
                {"CAF", "CENTRAL_AFRICAN"},
                {"TCD", "CHAD"},
                {"CHI", ""},
                {"CHL", "CHILE"},
                {"CHN", "CHINA"},
                {"HKG", "HONG_KONG"},
                {"MAC", ""},
                {"COL", "COLOMBIA"},
                {"COM", "COMOROS"},
                {"COG", "CONGO"},
                {"COK", "COOK_ISLANDS"},
                {"CRI", "COSTA_RICA"},
                {"CIV", ""},
                {"HRV", "CROATIA"},
                {"CUB", "CUBA"},
                {"CYP", "CYPRUS"},
                {"CZE", "CZECH"},
                {"PRK", ""},
                {"COD", ""},
                {"DNK", "DENMARK"},
                {"DJI", "DJIBOUTI"},
                {"DMA", "DOMINICA"},
                {"DOM", "DOMINICAN"},
                {"ECU", "ECUADOR"},
                {"EGY", "EGYPT"},
                {"SLV", "SALVADOR"},
                {"GNQ", "EQUATORIAL_GUINEA"},
                {"ERI", "ERITREA"},
                {"EST", "ESTONIA"},
                {"ETH", "ETHIOPIA"},
                {"FRO", "FAEROE_ESLAND"},
                {"FLK", "FALKLAND__ISLANDS_MALVINAS"},
                {"FJI", "FIJI"},
                {"FIN", "FINLAND"},
                {"FRA", "FRANCE"},
                {"GUF", "FRENCH_GUIANA"},
                {"PYF", "POLYNESIA"},
                {"GAB", "GABONESE"},
                {"GMB", "GAMBIA"},
                {"GEO", "GEORGIA"},
                {"DEU", "GERMANY"},
                {"GHA", "GHANA"},
                {"GIB", "GIBRALTAR"},
                {"GRC", ""},
                {"GRL", "GREENLAND"},
                {"GRD", "GRENADA"},
                {"GLP", "GUADELOUPE"},
                {"GUM", "GUAM"},
                {"GTM", "GUATEMALA"},
                {"GGY", "GUERNSEY"},
                {"GIN", "GUINEA"},
                {"GNB", "GUINEA_BISSAU"},
                {"GUY", "GUYANA"},
                {"HTI", "HAITI"},
                {"VAT", ""},
                {"HND", "HONDURAS"},
                {"HUN", "HUNGARY"},
                {"ISL", "ICELAND"},
                {"IND", "INDIA"},
                {"IDN", "INDONESIA"},
                {"IRQ", "IRAQ"},
                {"IRL", "IRELAND"},
                {"IMN", ""},
                {"ISR", ""},
                {"ITA", "ITALIAN"},
                {"JAM", "JAMAICA"},
                {"JPN", "JAPAN"},
                {"JEY", "JERSEY"},
                {"JOR", "JORDAN"},
                {"KAZ", "KAZAKHSTAN"},
                {"KEN", "KENYA"},
                {"KIR", "KIRIBATI"},
                {"KWT", "KUWAIT"},
                {"KGZ", "KYRGYZ"},
                {"LAO", ""},
                {"LVA", "LATVIA"},
                {"LBN", "LEBANESE"},
                {"LSO", "LESOTHO"},
                {"LBR", "LIBERIA"},
                {"LBY", "LIBYA"},
                {"LIE", "LIECHTENSTEIN"},
                {"LTU", "LITHUANIA"},
                {"LUX", "LUXEMBOURG"},
                {"MDG", "MADAGASCAR"},
                {"MWI", "MALAWI"},
                {"MYS", "MALAYSIA"},
                {"MDV", "MALDAVA"},
                {"MLI", "MALI"},
                {"MLT", "MALTA"},
                {"MHL", "MARSHALL_ISLANDS"},
                {"MTQ", "MARTINIQUE"},
                {"MRT", "MAURITANIA"},
                {"MUS", "MAURITIUS"},
                {"MYT", "Mayotte"},
                {"MEX", "MEXICAN"},
                {"FSM", "MICRONESIA"},
                {"MCO", "MONACO"},
                {"MNG", "MONGOLIA"},
                {"MNE", "MONTENEGRO"},
                {"MSR", "MONTSERRAT"},
                {"MAR", "MOROCCO"},
                {"MOZ", "MOZAMBIQUE"},
                {"MMR", "MYANMAR"},
                {"NAM", "NAMIBIA"},
                {"NRU", "NAURU"},
                {"NPL", "NEPAL"},
                {"NLD", "NETHERLANDS"},
                {"ANT", "NETHERLANDS_ANTILLES"},
                {"NCL", "NEW_CALEDONIA"},
                {"NZL", "NEW_ZEALAND"},
                {"NIC", "NICARAGUA"},
                {"NER", "NIGER"},
                {"NGA", "NIGERIA"},
                {"NIU", "NIUE"},
                {"NFK", "NORFOLK_ISLAND"},
                {"MNP", ""},
                {"NOR", "NORWAY"},
                {"PSE", ""},
                {"OMN", "OMAN"},
                {"PAK", "PAKISTAN"},
                {"PLW", "PALAU"},
                {"PAN", "PANAMA"},
                {"PNG", "PAPUA_NEW_GUINEA"},
                {"PRY", "PARAGUAY"},
                {"PER", "PERU"},
                {"PHL", "PHILIPPINES"},
                {"PCN", "PITCAIRN_ISLANDS"},
                {"POL", "POLAND"},
                {"PRT", "PORTUGUESE"},
                {"PRI", "PUERTO_RICO"},
                {"QAT", "QATAR"},
                {"KOR", "DEMOCRATIC_KOREA"},
                {"MDA", "MOLDOVA"},
                {"REU", ""},
                {"ROU", "ROMANIA"},
                {"RUS", "RUSSIAN_FEDERATION"},
                {"RWA", "RWANDA"},
                {"SHN", "SAINT_HELENA"},
                {"KNA", "SAINT_KITTS_AND_NEVIS"},
                {"LCA", "SAINT_LUCIA"},
                {"SPM", "SAINT_PIERRE_AND_MIQUELON"},
                {"VCT", "SAINT_VINCENT_AND_THE_GRENADINES"},
                {"WSM", "SAMOA"},
                {"SMR", "SAN_MARINO"},
                {"STP", "SAO_TOME_AND_PRINCIPE"},
                {"SAU", "SAUDI_ARABIA"},
                {"SEN", "SENEGAL"},
                {"SRB", "SERBIA"},
                {"SYC", "SEYCHELLES"},
                {"SLE", "SIERRA_LEONE"},
                {"SGP", "SINGAPORE"},
                {"SVK", "SLOVAK"},
                {"SVN", "SLOVENIA"},
                {"SLB", "SOLOMON_ISLANDS_2"},
                {"SOM", "SOMALIA"},
                {"ZAF", "SOUTH_AFRICA"},
                {"ESP", "SPAIN"},
                {"LKA", "SRI_LANKA"},
                {"SDN", "SUDAN"},
                {"SUR", "SURINAME"},
                {"SJM", ""},
                {"SWZ", "SWAZILAND"},
                {"SWE", "SWEDEN"},
                {"CHE", "SWISS"},
                {"SYR", "SYRIAN_ARAB"},
                {"TJK", "TAJIKISTAN"},
                {"THA", "THAILAND"},
                {"MKD", "MACEDONIA"},
                {"TLS", "EAST_TIMOR"},
                {"TGO", "TOGOLESE"},
                {"TKL", "TOKELAU"},
                {"TON", "TONGA"},
                {"TTO", "TRINIDAD_AND_TOBAGO"},
                {"TUN", "TUNISIA"},
                {"TUR", "TURKEY"},
                {"TKM", "TURKMENISTAN"},
                {"TCA", "TURKS_AND_CAICOS_ISLANDS"},
                {"TUV", "TUVALU"},
                {"UGA", "UGANDA"},
                {"UKR", "UKRAINE"},
                {"ARE", "UNITED_ARAB_EMIRATES"},
                {"GBR", "ENGLAND"},
                {"TZA", "TANZANIA"},
                {"USA", "AMERICA"},
                {"VIR", "VIRGIN_ISLANDS_USA"},
                {"URY", "URUGUAY"},
                {"UZB", "UZBEKISTAN"},
                {"VUT", "VANUATU"},
                {"VEN", "VENEZUELA"},
                {"VNM", "VIETNAM"},
                {"WLF", "WALLIS_AND_FUTUNA"},
                {"ESH", "WESTERN_SAHARA"},
                {"YEM", "YEMEN"},
                {"ZMB", "ZAMBIA"},
                {"ZWE", "ZIMBABWE"},
                {"OOO", "UNKNOWN"},
                {"TWN", "TAIWAN"},
                {"KR", "KOREA"},
                {"DZA", "ALGERIA"}

            };
    }
}
