using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.SearchCustomerByCustomerInfoWrapper
{
    public class FlowTest : MediatorInitializer<Mediator.Core.SearchCustomerByCustomerInfoWrapper.Mediator>
    {
        public FlowTest()
        {
            DispatcherMessage.ApiOptions.Add("CoreHttpUsecaseRunnerUsername", "admin");
            DispatcherMessage.ApiOptions.Add("CoreHttpUsecaseRunnerPassword", "abcd1234");
            DispatcherMessage.ApiOptions.Add("CoreHttpUsecaseRunnerIP", "127.0.0.1");
            DispatcherMessage.ApiOptions.Add("CoreHttpUsecaseRunnerCurrentBranch", "1");
        }

        public Mediator.Core.GetCustomerNumberByNationalId.Mediator Mediator2 =>
         (Mediator.Core.GetCustomerNumberByNationalId.Mediator)Activator.CreateInstance(typeof(Mediator.Core.GetCustomerNumberByNationalId.Mediator));
        public Mediator.SearchCustomerByNumber.Mediator Mediator3 =>
        (Mediator.SearchCustomerByNumber.Mediator)Activator.CreateInstance(typeof(Mediator.SearchCustomerByNumber.Mediator));
        public Mediator.Core.NationalNumberMatching.Mediator Mediator4 =>
        (Mediator.Core.NationalNumberMatching.Mediator)Activator.CreateInstance(typeof(Mediator.Core.NationalNumberMatching.Mediator));
        public Mediator.Core.GetCustomerDeposits.Mediator GetCustomerDeposits => (Mediator.Core.GetCustomerDeposits.Mediator)Activator.CreateInstance(typeof(Mediator.Core.GetCustomerDeposits.Mediator));

        [Fact]
        public async Task Mediator_OnlyWithCustomerNumber_ReturnSuccessfulResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    'CustomerNumber':'10002'
                                                                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            await Mediator3.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO>
                                                    <searchCustomerVOs class=""com.fanap.business.customer.valueobjects.SearchEsbRealCustomerVO"">
                                                      <birthCityName>تبريز</birthCityName>
                                                      <birthDate>1289/02/15</birthDate>
                                                      <customerId>10002</customerId>
                                                      <fatherName>جابر</fatherName>
                                                      <firstName>علي</firstName>
                                                      <genderType>MALE</genderType>
                                                      <identificationNumber>0</identificationNumber>
                                                      <lastName>عليزاده</lastName>
                                                      <nationalCode>120637947</nationalCode>
                                                      <birthCountry>hh</birthCountry>
                                                      <validateCustomer>NOTSENDED</validateCustomer>
                                                      <latinFirstName>gholi</latinFirstName>
                                                      <latinLastName>gholidooni</latinLastName>
                                                      <nationality>218</nationality>
                                                      <universalId>120637947</universalId>
                                                      <identificationDocumentExpirationDate>1398/04/20</identificationDocumentExpirationDate>
                                                      <identificationDocumentNumber>58</identificationDocumentNumber>
                                                      <identificationDocumentType>GOZARNAMEH</identificationDocumentType>
                                                      <address>محل کار - آذربايجان شرقي - بابل - ميرداماد - گلبرگ5 -   پلاک 6</address>
                                                      <postCode>1234569874</postCode>
                                                      <addressType>WORK</addressType>
                                                      <provinceCode>01</provinceCode>
                                                      <cityName>بابل</cityName>
                                                      <eparchyCode>94000</eparchyCode>
                                                      <serialNumber></serialNumber>
                                                      <seriNumber>11</seriNumber>
                                                      <cid>10002</cid>
                                                      <approveDate>1399/05/08</approveDate>
                                                      <approveType>MANUALLY</approveType>
                                                      <createBranchCode>1</createBranchCode>
                                                      <createDate>1396/03/06</createDate>
                                                      <createTime>16:12:20.270</createTime>
                                                      <customerType>ForeignRealCustomer</customerType>
                                                      <cellphoneNumber>09125467894</cellphoneNumber>
                                                      <shahab>1000000076860892</shahab>
                                                      <rsCode>-1</rsCode>
                                                      <transactionCode>-1</transactionCode>
                                                      <otherValues/>
                                                      <errorMessage></errorMessage>
                                                      <responseTimeMillis>0</responseTimeMillis>
                                                      <requestId></requestId>
                                                    </searchCustomerVOs>
                                                    <rsCode>CU_01</rsCode>
                                                    <transactionCode>-1</transactionCode>
                                                    <otherValues/>
                                                    <errorMessage></errorMessage>
                                                    <responseTimeMillis>3073</responseTimeMillis>
                                                    <requestDateTime>1399/05/08-15:07.59.974</requestDateTime>
                                                    <responseDateTime>1399/05/08-15:08.03.047</responseDateTime>
                                                </com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO>";

            await Mediator3.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess:true", DispatcherMessage.EndPointResponse.Replace("\"", ""));
        }
        [Fact]
        public async Task Mediator_OnlyWithValidNationalCode_ReturnSuccessfulResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'NationalCode':'5966017975'}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            await Mediator2.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.valueobjects.GeneralVO>
  <rsCode>CU_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues>
    <entry>
      <string>customerNumber</string>
      <string>10094</string>
    </entry>
  </otherValues>
  <errorMessage></errorMessage>
  <responseTimeMillis>30044</responseTimeMillis>
  <requestDateTime>1399/10/27-10:59.51.044</requestDateTime>
  <responseDateTime>1399/10/27-11:00.21.088</responseDateTime>
</com.fanap.business.deposit.valueobjects.GeneralVO>
";
            await Mediator2.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            await Mediator3.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO>
  <searchCustomerVOs class=""com.fanap.business.customer.valueobjects.SearchEsbRealCustomerVO"">
    <birthCityName>آمستردام</birthCityName>
    <birthDate>1329/10/02</birthDate>
    <customerId>10094</customerId>
    <fatherName>وابا</fatherName>
    <firstName>علي نقي</firstName>
          <genderType>MALE</genderType>
          <identificationNumber>100378421</identificationNumber>
          <lastName>ديسرولسبا</lastName>
          <nationalCode>5966017975</nationalCode>
          <birthCountry>PAK</birthCountry>
          <validateCustomer>NOTSENDED</validateCustomer>
          <latinFirstName>ilai laq</latinFirstName>
                <latinLastName>anqva</latinLastName>
                <nationality>PAK</nationality>
                <universalId>5966017975</universalId>
                <identificationDocumentExpirationDate>1399/05/25</identificationDocumentExpirationDate>
                <identificationDocumentIssueDate>1399/05/25</identificationDocumentIssueDate>
                <identificationDocumentNumber>9393913</identificationDocumentNumber>
                <identificationDocumentType>GOZARNAMEH</identificationDocumentType>
                <address> محل کار - خراسان رضوي - &amp;#174input onsubmit=alert(1)&amp;#175 - ققثلق -   پلاک 365</address>
    <postCode>1938844931</postCode>
    <cellphoneNo>22405541</cellphoneNo>
    <addressType>WORK</addressType>
    <provinceCode>11</provinceCode>
    <cityName>&amp;#174input onsubmit=alert(1)&amp;#175</cityName>
    <eparchyCode>10000</eparchyCode>
    <cid>10094</cid>
    <approveDate>1399/10/27</approveDate>
    <approveType>MANUALLY</approveType>
    <createBranchCode>1</createBranchCode>
    <createDate>1397/09/11</createDate>
    <createTime>15:40:43.707</createTime>
          <customerType>ForeignRealCustomer</customerType>
          <cellphoneNumber>09526356510</cellphoneNumber>
          <shahab></shahab>
          <rsCode>-1</rsCode>
          <transactionCode>-1</transactionCode>
          <otherValues/>
          <errorMessage></errorMessage>
          <responseTimeMillis>0</responseTimeMillis>
          <requestId></requestId>
        </searchCustomerVOs>
        <rsCode>CU_01</rsCode>
       <transactionCode>-1</transactionCode>
        <otherValues/>
       <errorMessage></errorMessage>
        <responseTimeMillis>3929</responseTimeMillis>
        <requestDateTime>1399/10/27-11:00.51.153</requestDateTime>
                        <responseDateTime>1399/10/27-11:00.55.082</responseDateTime>
                     </com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO>";

            await Mediator3.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess:true", DispatcherMessage.EndPointResponse.Replace("\"", ""));

        }
        [Fact]
        public async Task Mediator_WithoutInput_ReturnThrowException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{}");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_WithCustomerNumberAndCorrectNationalCode_ReturnSuccessfulResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'NationalCode':'5966017975','CustomerNumber':'10002'}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            await Mediator2.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.valueobjects.GeneralVO>
  <rsCode>CU_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues>
    <entry>
      <string>customerNumber</string>
      <string>10094</string>
    </entry>
  </otherValues>
  <errorMessage></errorMessage>
  <responseTimeMillis>30044</responseTimeMillis>
  <requestDateTime>1399/10/27-10:59.51.044</requestDateTime>
  <responseDateTime>1399/10/27-11:00.21.088</responseDateTime>
</com.fanap.business.deposit.valueobjects.GeneralVO>
";
            await Mediator2.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            await Mediator3.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO>
  <searchCustomerVOs class=""com.fanap.business.customer.valueobjects.SearchEsbRealCustomerVO"">
    <birthCityName>آمستردام</birthCityName>
    <birthDate>1329/10/02</birthDate>
    <customerId>10094</customerId>
    <fatherName>وابا</fatherName>
    <firstName>علي نقي</firstName>
          <genderType>MALE</genderType>
          <identificationNumber>100378421</identificationNumber>
          <lastName>ديسرولسبا</lastName>
          <nationalCode>5966017975</nationalCode>
          <birthCountry>PAK</birthCountry>
          <validateCustomer>NOTSENDED</validateCustomer>
          <latinFirstName>ilai laq</latinFirstName>
                <latinLastName>anqva</latinLastName>
                <nationality>PAK</nationality>
                <universalId>5966017975</universalId>
                <identificationDocumentExpirationDate>1399/05/25</identificationDocumentExpirationDate>
                <identificationDocumentIssueDate>1399/05/25</identificationDocumentIssueDate>
                <identificationDocumentNumber>9393913</identificationDocumentNumber>
                <identificationDocumentType>GOZARNAMEH</identificationDocumentType>
                <address> محل کار - خراسان رضوي - &amp;#174input onsubmit=alert(1)&amp;#175 - ققثلق -   پلاک 365</address>
    <postCode>1938844931</postCode>
    <cellphoneNo>22405541</cellphoneNo>
    <addressType>WORK</addressType>
    <provinceCode>11</provinceCode>
    <cityName>&amp;#174input onsubmit=alert(1)&amp;#175</cityName>
    <eparchyCode>10000</eparchyCode>
    <cid>10094</cid>
    <approveDate>1399/10/27</approveDate>
    <approveType>MANUALLY</approveType>
    <createBranchCode>1</createBranchCode>
    <createDate>1397/09/11</createDate>
    <createTime>15:40:43.707</createTime>
          <customerType>ForeignRealCustomer</customerType>
          <cellphoneNumber>09526356510</cellphoneNumber>
          <shahab></shahab>
          <rsCode>-1</rsCode>
          <transactionCode>-1</transactionCode>
          <otherValues/>
          <errorMessage></errorMessage>
          <responseTimeMillis>0</responseTimeMillis>
          <requestId></requestId>
        </searchCustomerVOs>
        <rsCode>CU_01</rsCode>
       <transactionCode>-1</transactionCode>
        <otherValues/>
       <errorMessage></errorMessage>
        <responseTimeMillis>3929</responseTimeMillis>
        <requestDateTime>1399/10/27-11:00.51.153</requestDateTime>
                        <responseDateTime>1399/10/27-11:00.55.082</responseDateTime>
                     </com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO>";

            await Mediator3.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            await Mediator4.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess:true", DispatcherMessage.EndPointResponse.Replace("\"", ""));
        }
        [Fact]
        public async Task Mediator_WithCustomerNumberAndInCorrectNationalCode_ReturnUnSuccessfulResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'NationalCode':'5','CustomerNumber':'10002'}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            await Mediator2.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.valueobjects.GeneralVO>
  <rsCode>CU_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues>
    <entry>
      <string>customerNumber</string>
      <string>10094</string>
    </entry>
  </otherValues>
  <errorMessage></errorMessage>
  <responseTimeMillis>30044</responseTimeMillis>
  <requestDateTime>1399/10/27-10:59.51.044</requestDateTime>
  <responseDateTime>1399/10/27-11:00.21.088</responseDateTime>
</com.fanap.business.deposit.valueobjects.GeneralVO>
";
            await Mediator2.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            await Mediator3.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO>
  <searchCustomerVOs class=""com.fanap.business.customer.valueobjects.SearchEsbRealCustomerVO"">
    <birthCityName>آمستردام</birthCityName>
    <birthDate>1329/10/02</birthDate>
    <customerId>10094</customerId>
    <fatherName>وابا</fatherName>
    <firstName>علي نقي</firstName>
          <genderType>MALE</genderType>
          <identificationNumber>100378421</identificationNumber>
          <lastName>ديسرولسبا</lastName>
          <nationalCode>5966017975</nationalCode>
          <birthCountry>PAK</birthCountry>
          <validateCustomer>NOTSENDED</validateCustomer>
          <latinFirstName>ilai laq</latinFirstName>
                <latinLastName>anqva</latinLastName>
                <nationality>PAK</nationality>
                <universalId>5966017975</universalId>
                <identificationDocumentExpirationDate>1399/05/25</identificationDocumentExpirationDate>
                <identificationDocumentIssueDate>1399/05/25</identificationDocumentIssueDate>
                <identificationDocumentNumber>9393913</identificationDocumentNumber>
                <identificationDocumentType>GOZARNAMEH</identificationDocumentType>
                <address> محل کار - خراسان رضوي - &amp;#174input onsubmit=alert(1)&amp;#175 - ققثلق -   پلاک 365</address>
    <postCode>1938844931</postCode>
    <cellphoneNo>22405541</cellphoneNo>
    <addressType>WORK</addressType>
    <provinceCode>11</provinceCode>
    <cityName>&amp;#174input onsubmit=alert(1)&amp;#175</cityName>
    <eparchyCode>10000</eparchyCode>
    <cid>10094</cid>
    <approveDate>1399/10/27</approveDate>
    <approveType>MANUALLY</approveType>
    <createBranchCode>1</createBranchCode>
    <createDate>1397/09/11</createDate>
    <createTime>15:40:43.707</createTime>
          <customerType>ForeignRealCustomer</customerType>
          <cellphoneNumber>09526356510</cellphoneNumber>
          <shahab></shahab>
          <rsCode>-1</rsCode>
          <transactionCode>-1</transactionCode>
          <otherValues/>
          <errorMessage></errorMessage>
          <responseTimeMillis>0</responseTimeMillis>
          <requestId></requestId>
        </searchCustomerVOs>
        <rsCode>CU_01</rsCode>
       <transactionCode>-1</transactionCode>
        <otherValues/>
       <errorMessage></errorMessage>
        <responseTimeMillis>3929</responseTimeMillis>
        <requestDateTime>1399/10/27-11:00.51.153</requestDateTime>
                        <responseDateTime>1399/10/27-11:00.55.082</responseDateTime>
                     </com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO>";

            await Mediator3.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            await Mediator4.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess:false", DispatcherMessage.EndPointResponse.Replace("\"", ""));
        }

        [Fact]
        public async Task GetCustomerNumberByNationalIdMediator_WhenDataIsValid_RerurnSuccess()
        {
            DispatcherMessage.EndPointResponse = GenerateSuccessResponseForGetCustomerNumberByNationalId();
            await Mediator2.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var result = JsonConvert.DeserializeObject<Mediator.Core.GetCustomerNumberByNationalId.ResultModel>(DispatcherMessage.EndPointResponse);
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
            Assert.Equal(1, result.RsCode);
        }

        [Fact]
        public async Task GetCustomerNumberByNationalIdMediator_WhenInvalidNationalCode_ReturnUnsuccess()
        {
            DispatcherMessage.EndPointResponse = GenerateUnSuccessResponseForGetCustomerNumberByNationalId();
            await Mediator2.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var result = JsonConvert.DeserializeObject<Mediator.Core.GetCustomerNumberByNationalId.ResultModel>(DispatcherMessage.EndPointResponse);
            Assert.NotNull(result);
            Assert.False(result.IsSuccess);
            Assert.Equal(1673, result.RsCode);
        }

        [Fact]
        public async Task GetCustomerDepositsMediator_WhenDataIsValid_RerurnSuccess()
        {
            DispatcherMessage.EndPointResponse = GenerateSuccessResponseForGetCustomerDeposits();
            await GetCustomerDeposits.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var result = JsonConvert.DeserializeObject<Mediator.Core.GetCustomerDeposits.ResultModel>(DispatcherMessage.EndPointResponse);
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
            Assert.Equal(1, result.RsCode);
        }

        [Fact]
        public async Task GetCustomerDepositsMediator_WhenInvalidCustomerNumber_ReturnUnsuccess()
        {
            DispatcherMessage.EndPointResponse = GenerateUnSuccessResponseForGetCustomerDeposits();
            await GetCustomerDeposits.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var result = JsonConvert.DeserializeObject<Mediator.Core.GetCustomerDeposits.ResultModel>(DispatcherMessage.EndPointResponse);
            Assert.NotNull(result);
            Assert.False(result.IsSuccess);
            Assert.Equal(1673, result.RsCode);
        }

        #region
        private string GenerateSuccessResponseForGetCustomerNumberByNationalId()
        {
            return @"<com.fanap.business.deposit.valueobjects.GeneralVO>
  <rsCode>CU_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues>
    <entry>
      <string>customerNumber</string>
      <string>158138</string>
    </entry>
  </otherValues>
  <errorMessage></errorMessage>
  <responseTimeMillis>27940</responseTimeMillis>
  <requestDateTime>1400/08/05-13:01.45.311</requestDateTime>
  <responseDateTime>1400/08/05-13:02.13.251</responseDateTime>
</com.fanap.business.deposit.valueobjects.GeneralVO>";
        }

        private string GenerateUnSuccessResponseForGetCustomerNumberByNationalId()
        {
            return @"<com.fanap.business.deposit.valueobjects.GeneralVO>
  <rsCode>CU_98</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage> با کد ملی:1مشتری فعالی یافت نشد.</errorMessage>
  <responseTimeMillis>44148</responseTimeMillis>
  <requestDateTime>1400/08/05-12:55.51.265</requestDateTime>
  <responseDateTime>1400/08/05-12:56.35.413</responseDateTime>
</com.fanap.business.deposit.valueobjects.GeneralVO>";
        }

        private string GenerateSuccessResponseForGetCustomerDeposits()
        {
            return @"<com.fanap.business.deposit.service.valueobjects.CustomerDepositsInfoVO>
  <customerNumber>10010</customerNumber>
  <depositInfoVOs>
    <com.fanap.business.deposit.service.valueobjects.DepositInfoLightVO>
      <depositNumber>1.20.10010.1</depositNumber>
      <mainCustomerNumber>10010</mainCustomerNumber>
      <depositTitle>سپرده حقيقي پس انداز جاري- ريالي فاطمه حيدري</depositTitle>
      <depositTypeNumber>20</depositTypeNumber>
      <depositTypeTitle>پس انداز جاري-</depositTypeTitle>
      <customerRelationWithDepositPersian>صاحب سپرده و امضاء</customerRelationWithDepositPersian>
      <customerRelationWithDepositEnglish>depositOwnerAndSignerRelationType</customerRelationWithDepositEnglish>
      <depositState>partialAmountBlockState</depositState>
      <currencyName>ريال</currencyName>
      <currencySwiftCode>IRR</currencySwiftCode>
      <withdrawRight>true</withdrawRight>
      <branchCode>1</branchCode>
      <depositIban>IR250570000102000010010001</depositIban>
      <portion>100</portion>
      <isSpecial>false</isSpecial>
      <isLongTerm>false</isLongTerm>
      <fullName>سوده بالعيزلده</fullName>
      <individualOrSharedDeposit>انفرادی</individualOrSharedDeposit>
      <openingDate>1397/08/26</openingDate>
      <rsCode>-1</rsCode>
      <transactionCode>-1</transactionCode>
      <otherValues/>
      <errorMessage></errorMessage>
      <responseTimeMillis>0</responseTimeMillis>
      <requestId></requestId>
    </com.fanap.business.deposit.service.valueobjects.DepositInfoLightVO>
  </depositInfoVOs>
  <rsCode>DE_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>17859</responseTimeMillis>
  <requestDateTime>1401/01/07-15:02.05.771</requestDateTime>
  <responseDateTime>1401/01/07-15:02.23.630</responseDateTime>
</com.fanap.business.deposit.service.valueobjects.CustomerDepositsInfoVO>";
        }

        private string GenerateUnSuccessResponseForGetCustomerDeposits()
        {
            return @"<com.fanap.business.deposit.valueobjects.GeneralVO>
  <rsCode>CU_98</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>شماره مشتری معتبر نیست</errorMessage>
  <responseTimeMillis>31169</responseTimeMillis>
  <requestDateTime>1400/08/05-12:38.58.286</requestDateTime>
  <responseDateTime>1400/08/05-12:39.29.455</responseDateTime>
</com.fanap.business.deposit.valueobjects.GeneralVO>";
        }
        #endregion
    }
}
