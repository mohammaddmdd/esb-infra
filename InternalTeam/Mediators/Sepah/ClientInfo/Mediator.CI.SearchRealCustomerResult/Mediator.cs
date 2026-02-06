using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.CI.SearchRealCustomerResult
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestObjectString = dispatcherMessage.GetExtraValue<string>(dispatcherMessage.GetMediatorName());
                var customer = requestObjectString.JsonDeserialize<SearchRealCustomerResultVO>();
                dispatcherMessage.EndPointResponse = customer.searchCustomerVOs.customerType.ToLowerInvariant() == "realcustomer" ?
                    CreateRealResponse(customer) : CreateRealForeignResponse(customer);
            }
            catch (Exception e)
            {
                logger.MediatorOutFlowCatch(e.Message, e);
                var message = await requestManager.GetResultMessageByRsCode(0);
                dispatcherMessage.EndPointResponse = GenerateErrorMessage(message.FaMessage);
            }
            dispatcherMessage.ContentType = "text/xml";
        }
        private string DefaultValue(string value, string defaultValue)
        {
            return string.IsNullOrWhiteSpace(value) ? defaultValue : value;
        }
        private string CreateRealResponse(SearchRealCustomerResultVO real)
        {
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                <S:Header>
                <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAHNABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAid2VibG9naWMuYXBwLkNJRk1hbmFnZXJBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwNTAxLjQyMwAsd2VibG9naWMuYXBwLldlYlNlcnZpY2VCcmFuY2hHYXRlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MTAwMi4zMjkAG3dlYmxvZ2ljLmFwcC5DSUZBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwODEzLjU4OQAid2VibG9naWMuYXBwLkxvZ1NlcnZpY2VBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQACzEzOTcxMDAyLjc3AAA=</WorkContext>
                </S:Header>
                <S:Body>
                <ns0:searchRealCustomerResponse xmlns:ns0=""http://ws/"">
                <return>
                <CId>{real.searchCustomerVOs.cid}</CId>            
                <addressList>
                   <address>{real.searchCustomerVOs.address}</address>
                   <addressType>{DefaultValue(real.searchCustomerVOs.addressType, "OTHER")}</addressType>
                   <countryCode>0</countryCode>
                   <customerId>{real.searchCustomerVOs.customerId}</customerId>
                   <eparchyCode>{real.searchCustomerVOs.eparchyCode.ToSafeInt()}</eparchyCode>
                   <postalCode>{real.searchCustomerVOs.postCode}</postalCode>
                   <provinceCode>{real.searchCustomerVOs.provinceCode.ToSafeInt()}</provinceCode>
                   <cityName>{real.searchCustomerVOs.cityName}</cityName>
                </addressList>
                <approverDate>{real.searchCustomerVOs.approveDate}</approverDate>
                <approverType>{DefaultValue(real.searchCustomerVOs.approveType, "OTHER")}</approverType>
                <createBranchCode>{real.searchCustomerVOs.createBranchCode.ToZeroDefault()}</createBranchCode>
                <createDate>{real.searchCustomerVOs.createDate}</createDate>
                <createTime>{real.searchCustomerVOs.createTime}</createTime>
                <customerImage></customerImage>
                <customerType>{DefaultValue(real.searchCustomerVOs.customerType, "NULL")}</customerType>             
                <emailList>
                   <customerId>{real.searchCustomerVOs.customerId}</customerId>
                   <email></email>
                   <emailType>OTHER</emailType>
                   <id>0</id>
                </emailList>                
                <id>0</id>
                <legalCustomer></legalCustomer>
                <mailboxList>
                   <customerId>{real.searchCustomerVOs.customerId}</customerId>
                   <mailboxNumber></mailboxNumber>
                   <mailboxNumberType>OTHER</mailboxNumberType>
                   <id>0</id>
                </mailboxList>
                <realCustomer>
                   <birthCityCode>{real.searchCustomerVOs.birthCityCode.ToSafeLong()}</birthCityCode>
                   <birthCityName>{real.searchCustomerVOs.birthCityName}</birthCityName>
                   <birthCountryCode>0</birthCountryCode>
                   <birthDate>{real.searchCustomerVOs.birthDate.Replace($@"/", "").ToSafeString()}</birthDate>
                   <bookNumber>0</bookNumber>
                   <bookRow></bookRow>
                   <customerId>{real.searchCustomerVOs.customerId}</customerId>
                   <deathDate>0</deathDate>
                   <deathStatus>{DefaultValue(real.searchCustomerVOs.deathStatus, "OTHER")}</deathStatus>
                   <degreeFieldCode>0</degreeFieldCode>
                   <degreeFieldName></degreeFieldName>
                   <degreeType>{DefaultValue(real.searchCustomerVOs.degreeType, "OTHER")}</degreeType>
                   <fatherName>{real.searchCustomerVOs.fatherName}</fatherName>
                   <firstName>{real.searchCustomerVOs.firstName}</firstName>      
                   <lastName>{real.searchCustomerVOs.lastName}</lastName>
                   <fathername>{real.searchCustomerVOs.fatherName}</fathername>
                   <firstname>{real.searchCustomerVOs.firstName}</firstname>      
                   <lastname>{real.searchCustomerVOs.lastName}</lastname>
                   <genderType>{DefaultValue(real.searchCustomerVOs.genderType, "OTHER")}</genderType>
                   <identificationNumber>{real.searchCustomerVOs.identificationNumber.ToSafeLong()}</identificationNumber>
                   <jobCode>0</jobCode>
                   <jobName></jobName>
                   <marriageDate>0</marriageDate>
                   <marriageType>OTHER</marriageType>
                   <nationCodeExpireDate>0</nationCodeExpireDate>
                   <nationalCode>{real.searchCustomerVOs.nationalCode.ToSafeLong()}</nationalCode>
                   <officeCode></officeCode>
                    <passportNumber></passportNumber>
                   <seriNumber>{real.searchCustomerVOs.seriNumber}</seriNumber>
                   <serialNumber>{real.searchCustomerVOs.serialNumber.ToSafeLong()}</serialNumber>               
                   <zipCode>{real.searchCustomerVOs.postCode}</zipCode>
                   <zipCodeDescription></zipCodeDescription>
                </realCustomer>
                <shahab>{real.searchCustomerVOs.shahab.ToZeroDefault()}</shahab>            
                <telephoneList>
                   <customerId>{real.searchCustomerVOs.customerId}</customerId>
                   <telephoneNumber>{real.searchCustomerVOs.cellphoneNumber.ToSafeLong()}</telephoneNumber>
                   <telephoneType>OTHER</telephoneType>
                   <id>0</id>
                </telephoneList>
                <validateCustomer>{DefaultValue(real.searchCustomerVOs.validateCustomer, "VALID")}</validateCustomer>
             </return>
             </ns0:searchRealCustomerResponse>
             </S:Body>
             </S:Envelope>";
        }

        private string CreateRealForeignResponse(SearchRealCustomerResultVO foreignReal)
        {
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                <S:Header>
                <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAHNABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAid2VibG9naWMuYXBwLkNJRk1hbmFnZXJBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwNTAxLjQyMwAsd2VibG9naWMuYXBwLldlYlNlcnZpY2VCcmFuY2hHYXRlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MTAwMi4zMjkAG3dlYmxvZ2ljLmFwcC5DSUZBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwODEzLjU4OQAid2VibG9naWMuYXBwLkxvZ1NlcnZpY2VBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQACzEzOTcxMDAyLjc3AAA=</WorkContext>
                </S:Header>
                <S:Body>
                <ns0:searchRealCustomerResponse xmlns:ns0=""http://ws/"">
                 <return>
                <CId>{foreignReal.searchCustomerVOs.cid}</CId>            
                <addressList>
                   <address>{foreignReal.searchCustomerVOs.address}</address>
                   <addressType>{DefaultValue(foreignReal.searchCustomerVOs.addressType, "OTHER")}</addressType>
                   <countryCode>0</countryCode>
                   <customerId>{foreignReal.searchCustomerVOs.customerId}</customerId>
                   <eparchyCode>{foreignReal.searchCustomerVOs.eparchyCode.ToSafeInt()}</eparchyCode>
                   <postalCode>{foreignReal.searchCustomerVOs.postCode}</postalCode>
                   <provinceCode>{foreignReal.searchCustomerVOs.provinceCode.ToSafeInt()}</provinceCode>
                   <cityName>{foreignReal.searchCustomerVOs.cityName}</cityName>
                </addressList>
                <approverDate>{foreignReal.searchCustomerVOs.approveDate}</approverDate>
                <approverType>{DefaultValue(foreignReal.searchCustomerVOs.approveType, "OTHER")}</approverType>
                <createBranchCode>{foreignReal.searchCustomerVOs.createBranchCode.ToZeroDefault()}</createBranchCode>
                <createDate>{foreignReal.searchCustomerVOs.createDate}</createDate>
                <createTime>{foreignReal.searchCustomerVOs.createTime}</createTime>
                <customerImage></customerImage>
                <customerType>{DefaultValue(foreignReal.searchCustomerVOs.customerType, "NULL")}</customerType>             
                <emailList>
                   <customerId>{foreignReal.searchCustomerVOs.customerId}</customerId>
                   <email></email>
                   <emailType>OTHER</emailType>
                   <id>0</id>
                </emailList>                                                                              
                <foreignRealCustomer>
                   <ancestorName></ancestorName>
                   <birthcityname></birthcityname>
                   <birthCountry>{DefaultValue(GetSepahCountry(foreignReal.searchCustomerVOs.birthCountry), "UNKNOWN")}</birthCountry>
                   <birthDate>{foreignReal.searchCustomerVOs.birthDate}</birthDate>
                   <customerId>{foreignReal.searchCustomerVOs.customerId}</customerId>
                   <fatherName>{foreignReal.searchCustomerVOs.fatherName}</fatherName>
                   <firstName>{foreignReal.searchCustomerVOs.firstName}</firstName>
                   <fathername>{foreignReal.searchCustomerVOs.fatherName}</fathername>
                   <firstname>{foreignReal.searchCustomerVOs.firstName}</firstname>
                   <genderType>{DefaultValue(foreignReal.searchCustomerVOs.genderType, "OTHER")}</genderType>
                   <identificationDocumentExpirationDate></identificationDocumentExpirationDate>
                   <identificationDocumentIssueDate></identificationDocumentIssueDate>               
                   <identificationDocumentNumber></identificationDocumentNumber>
                   <identificationDocumentType>SAYER</identificationDocumentType>
                   <lastName>{foreignReal.searchCustomerVOs.lastName}</lastName>
                   <lastname>{foreignReal.searchCustomerVOs.lastName}</lastname>
                   <latinFatherName></latinFatherName>
                   <latinFirstName></latinFirstName>
                   <latinLastName></latinLastName>
                   <nationality>{DefaultValue(GetSepahCountry(foreignReal.searchCustomerVOs.nationality), "UNKNOWN")}</nationality>
                   <universalId></universalId>               
                   <traceNumber></traceNumber>               
                </foreignRealCustomer>
                <id>0</id>                                        
                <mailboxList>
                   <customerId>{foreignReal.searchCustomerVOs.customerId}</customerId>
                   <mailboxNumber></mailboxNumber>
                   <mailboxNumberType>OTHER</mailboxNumberType>
                   <id>0</id>
                </mailboxList>                                        
                <shahab>{foreignReal.searchCustomerVOs.shahab.ToZeroDefault()}</shahab>            
                <telephoneList>
                   <customerId>{foreignReal.searchCustomerVOs.customerId}</customerId>
                   <telephoneNumber>{foreignReal.searchCustomerVOs.cellphoneNumber.ToSafeLong()}</telephoneNumber>
                   <telephoneType>OTHER</telephoneType>
                   <id>0</id>
                </telephoneList>
                <validateCustomer>{DefaultValue(foreignReal.searchCustomerVOs.validateCustomer, "VALID")}</validateCustomer>
               </return>
             </ns0:searchRealCustomerResponse>
             </S:Body>
             </S:Envelope>";
        }

        private string GenerateErrorMessage(string errorMessage)
        {
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
               <S:Header>
                  <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAHNABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAid2VibG9naWMuYXBwLkNJRk1hbmFnZXJBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwNTAxLjQyMwAsd2VibG9naWMuYXBwLldlYlNlcnZpY2VCcmFuY2hHYXRlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MTAwMi4zMjkAG3dlYmxvZ2ljLmFwcC5DSUZBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwODEzLjU4OQAid2VibG9naWMuYXBwLkxvZ1NlcnZpY2VBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQACzEzOTcxMDAyLjc3AAA=</WorkContext>
               </S:Header>
               <S:Body>
                  <ns0:searchCustomerWithCustomerIdResponse xmlns:ns0=""http://ws/"">
                     <return>
                        <errorMessageList>
                           <description>{errorMessage}</description>
                           <errorCode>UNSUCCESSFUL</errorCode>
                        </errorMessageList>
                     </return>
                  </ns0:searchCustomerWithCustomerIdResponse>
               </S:Body>
            </S:Envelope>";
        }

        private static string GetSepahCountry(string input)
        {
            var res = "UNKNOWN";
            try
            {
                res = mappings[input];
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex, ex.Message + $". input: {input}");
            }

            return res;
        }

        private static Dictionary<string, string> mappings = new Dictionary<string, string>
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
                {"CHI", "UNKNOWN"},
                {"CHL", "CHILE"},
                {"CHN", "CHINA"},
                {"HKG", "HONG_KONG"},
                {"MAC", "UNKNOWN"},
                {"COL", "COLOMBIA"},
                {"COM", "COMOROS"},
                {"COG", "CONGO"},
                {"COK", "COOK_ISLANDS"},
                {"CRI", "COSTA_RICA"},
                {"CIV", "UNKNOWN"},
                {"HRV", "CROATIA"},
                {"CUB", "CUBA"},
                {"CYP", "CYPRUS"},
                {"CZE", "CZECH"},
                {"PRK", "UNKNOWN"},
                {"COD", "UNKNOWN"},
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
                {"GRC", "UNKNOWN"},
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
                {"VAT", "UNKNOWN"},
                {"HND", "HONDURAS"},
                {"HUN", "HUNGARY"},
                {"ISL", "ICELAND"},
                {"IND", "INDIA"},
                {"IDN", "INDONESIA"},
                {"IRQ", "IRAQ"},
                {"IRL", "IRELAND"},
                {"IMN", "UNKNOWN"},
                {"ISR", "UNKNOWN"},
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
                {"LAO", "UNKNOWN"},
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
                {"MNP", "UNKNOWN"},
                {"NOR", "NORWAY"},
                {"PSE", "UNKNOWN"},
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
                {"REU", "UNKNOWN"},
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
                {"SJM", "UNKNOWN"},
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
