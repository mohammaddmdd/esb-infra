using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.IO;
using System.Threading.Tasks;
using System.Xml.Linq;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.Core.SearchCustomerByNumber
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var customerId = dispatcherMessage.GetExtraValue<string>("CustomerNumber");
                customerId = string.IsNullOrEmpty(customerId) ? dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>().CustomerNumber : customerId;

                var mediatorOptions = dispatcherMessage.ApiOptions;
                var username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                var password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                <list>
                  <usecases addressmode=""relative"" basedir=""/resources/service_patterns"" ip=""{ip}"" currentBranch=""{currentBranch}"" password=""{password}"" username=""{username}"">
                      <usecase pattern=""search-customer-by-number-for-service.txt"" subsystem=""customer"" name=""search-customer-by-number-for-service"">
                          <request no=""1"">
                              <parameter key=""customerNumber"" value=""{customerId}"" type=""constant""/>
                          </request>
                      </usecase>
                  </usecases>
                </list>";
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException("ExceptionInFlow", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var xmlElement = XElement.Parse(dispatcherMessage.EndPointResponse);
                var customerType = xmlElement.GetXmlPropValue("customerType");
                dispatcherMessage.SetExtraValue("CustomerType", customerType);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
            dispatcherMessage.ContentType = "application/json";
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
