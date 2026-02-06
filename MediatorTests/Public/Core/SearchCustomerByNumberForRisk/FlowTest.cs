using Mediator.In.Core.SearchCustomerByNumberForRisk.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.SearchCustomerByNumberForRisk
{
    public class InflowTest : MediatorInitializer<Mediator.In.Core.SearchCustomerByNumberForRisk.Mediator>
    {
        [Theory]
        [MemberData(nameof(DataGenerator.ExceptionInFlowDataWithRequestModel), MemberType = typeof(DataGenerator))]
        public async Task Mediator_InvalidDataWithRequestModel_ESBThrowException(object input)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input.ToJson());
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
    }
    public class OutflowTest : MediatorInitializer<Mediator.In.Core.SearchCustomerByNumberForRisk.Mediator>
    {
        [Fact]
        public async Task Mediator_WhenDataIsValid_RerurnSuccess()
        {
            DispatcherMessage.EndPointResponse = GenerateSuccessCoreResponse();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
            Assert.Equal(1, result.RsCode);
        }
        [Fact]
        public async Task Mediator_WhenDataIsInValid_ReturnUnsuccess()
        {
            DispatcherMessage.EndPointResponse = GenerateUnSuccessCoreResponse();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
            Assert.NotNull(result);
            Assert.False(result.IsSuccess);
            Assert.Equal(1673, result.RsCode);
        }
        #region
        private string GenerateSuccessCoreResponse()
        {
            return @"<com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO>
  <searchCustomerVOs class=""com.fanap.business.customer.valueobjects.SearchEsbRealCustomerVO"">
    <birthCityCode>53500</birthCityCode>
    <birthCityName>بوکان</birthCityName>
    <birthDate>1400/12/10</birthDate>
    <customerId>225113</customerId>
    <deathStatus>ALIVE</deathStatus>
    <fatherName>فرامرز</fatherName>
    <firstName>فاطمه</firstName>
    <genderType>MALE</genderType>
    <lastName>کيان</lastName>
    <nationalCode>44022770</nationalCode>
    <birthCountry>207</birthCountry>
    <birthCountryName>انگلستان</birthCountryName>
    <validateCustomer>NOTSENDED</validateCustomer>
    <nationality>207</nationality>
    <universalId>44022770</universalId>
    <identificationDocumentExpirationDate>1400/12/26</identificationDocumentExpirationDate>
    <identificationDocumentIssueDate>NaN/NaN/NaN</identificationDocumentIssueDate>
    <identificationDocumentNumber>4545645</identificationDocumentNumber>
    <identificationDocumentType>GOZARNAMEH</identificationDocumentType>
    <address>محل کار - &amp;#174input onsubmit=alert(1)&amp;#175 - &amp;#174input onsubmit=alert(1)&amp;#175 - ميدان گلها -   پلاک 5</address>
    <postCode>3316969415</postCode>
    <cellphoneNo>32278915</cellphoneNo>
    <addressType>WORK</addressType>
    <provinceCode>222</provinceCode>
    <cityName>&amp;#174input onsubmit=alert(1)&amp;#175</cityName>
    <eparchyCode>40000</eparchyCode>
    <isSecondary>false</isSecondary>
    <cid>225113</cid>
    <approveDate>1401/02/04</approveDate>
    <approveType>MANUALLY</approveType>
    <createBranchCode>1</createBranchCode>
    <createDate>1400/12/17</createDate>
    <createTime>11:05:30.635</createTime>
    <customerType>ForeignRealCustomer</customerType>
    <cellphoneNumber>09784532189</cellphoneNumber>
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
  <responseTimeMillis>2660</responseTimeMillis>
  <requestDateTime>1401/02/04-16:47.13.153</requestDateTime>
  <responseDateTime>1401/02/04-16:47.15.813</responseDateTime>
</com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO>";
        }
        private string GenerateUnSuccessCoreResponse()
        {
            return @"<com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO>
  <rsCode>CU_98</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>شماره مشتری معتبر نیست</errorMessage>
  <responseTimeMillis>17903</responseTimeMillis>
  <requestDateTime>1401/03/01-17:33.27.867</requestDateTime>
  <responseDateTime>1401/03/01-17:33.45.770</responseDateTime>
</com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO>
";
        }
        #endregion
    }
}
