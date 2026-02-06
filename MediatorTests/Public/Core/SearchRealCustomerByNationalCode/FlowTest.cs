using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.SearchRealCustomerByNationalCode
{
    public class FlowTest : MediatorInitializer<Mediator.Core.SearchRealCustomerByNationalCode.Mediator>
    {
        public static IEnumerable<object[]> ValidEndPointResponses = new List<object[]>
        {
            new object[]
            {
                @"<com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO>
  <searchCustomerVOs class=""com.fanap.business.customer.valueobjects.SearchEsbLegalCustomerVO"">
    <customerId>202020</customerId>
    <nameDescPe>هستستي</nameDescPe>
    <nationalId>10861665755</nationalId>
    <registerDate>1399/09/04</registerDate>
    <registerNumber>1254</registerNumber>
    <registerLocation>اهواز</registerLocation>
    <state>معتبر</state>
    <validateCustomer>NOTSENDED</validateCustomer>
    <companyType>بيمه</companyType>
    <addressType>WORK</addressType>
    <addressEsbVOList>
      <com.fanap.business.customer.valueobjects.SearchCustomerAddressEsbVO>
        <address>محل کارخانه - آذربايجان شرقي - sadsad - نلسون - young -   پلاک a1 -   طبقه 5 -   واحد 2005</address>
        <postCode>1779975818</postCode>
        <provinceCode>02</provinceCode>
        <cityName>sadsad</cityName>
        <eparchyCode>213123</eparchyCode>
      </com.fanap.business.customer.valueobjects.SearchCustomerAddressEsbVO>
    </addressEsbVOList>
    <cid>202020</cid>
    <approveDate>1400/02/08</approveDate>
    <approveType>MANUALLY</approveType>
    <createBranchCode>103</createBranchCode>
    <createDate>1399/09/04</createDate>
    <createTime>16:19:51.037</createTime>
    <customerType>LegalCustomer</customerType>
    <cellphoneNumber>09123456789</cellphoneNumber>
    <shahab>9653121624</shahab>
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
  <responseTimeMillis>5757</responseTimeMillis>
  <requestDateTime>1400/02/08-15:09.55.897</requestDateTime>
  <responseDateTime>1400/02/08-15:10.01.654</responseDateTime>
</com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO>"
            },
            new object[]
            {
                @"<com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO>
  <searchCustomerVOs class=""com.fanap.business.customer.valueobjects.SearchEsbRealCustomerVO"">
    <birthCityCode>10000</birthCityCode>
    <birthCityName>تهران</birthCityName>
    <birthDate>1364/08/23</birthDate>
    <customerId>10008</customerId>
    <deathStatus>DEAD</deathStatus>
    <degreeType>MA</degreeType>
    <fatherName>مدحم</fatherName>
    <firstName>سامان</firstName>
    <genderType>MALE</genderType>
    <identificationNumber>366666</identificationNumber>
    <lastName>hmmmh</lastName>
    <marriageType>SINGLE</marriageType>
    <nationalCode>0085263970</nationalCode>
    <birthCertificateSerialNumber>ا11111111</birthCertificateSerialNumber>
    <validateCustomer>NOTSENDED</validateCustomer>
    <deathDate>1398/12/12</deathDate>
    <serialNumber>111111</serialNumber>
    <seriNumber>ا11</seriNumber>
    <isSecondary>false</isSecondary>
    <addressEsbVOList>
      <com.fanap.business.customer.valueobjects.SearchCustomerAddressEsbVO>
        <address>محل سکونت - تهران - تهران - سلام - dv -   پلاک سلسيب -   طبقه 1 -   واحد d</address>
        <postCode>1651737481</postCode>
        <cellphoneNo>44232323</cellphoneNo>
        <addressType>HOME</addressType>
        <provinceCode>08</provinceCode>
        <cityName>تهران</cityName>
        <eparchyCode>10000</eparchyCode>
      </com.fanap.business.customer.valueobjects.SearchCustomerAddressEsbVO>
      <com.fanap.business.customer.valueobjects.SearchCustomerAddressEsbVO>
        <address>استعلام آدرس و کدپستی : تهران -  بخش :مرکزی -   نوع منطقه جغرافیایی :شهر -   نام منطقه جغرافیایی :تهران -   محله :آرارات -   معبر ماقبل آخر :خیابان سئول -   معبر آخر :بزرگراه حجت الاسلام هاشمی رفسنجانی -   پلاک :0.0 - طبقه :همکف - نام ساختمان :مجتمع شهرک فجر</address>
        <postCode>1996816636</postCode>
        <cellphoneNo>02188611722</cellphoneNo>
        <addressType>OTHER</addressType>
        <provinceCode></provinceCode>
        <cityName></cityName>
        <eparchyCode></eparchyCode>
      </com.fanap.business.customer.valueobjects.SearchCustomerAddressEsbVO>
      <com.fanap.business.customer.valueobjects.SearchCustomerAddressEsbVO>
        <address>استعلام آدرس و کدپستی : تهران -  بخش :مرکزی -   نوع منطقه جغرافیایی :شهر -   نام منطقه جغرافیایی :تهران -   محله :امانیه -   معبر ماقبل آخر :خیابان شهید سرلشگر غلامعباس سلطانی -   معبر آخر :خیابان مهرشاد -   پلاک :8.0 - طبقه :اول</address>
        <postCode>1967714643</postCode>
        <cellphoneNo>02122058095</cellphoneNo>
        <addressType>OTHER</addressType>
        <provinceCode></provinceCode>
        <cityName></cityName>
        <eparchyCode></eparchyCode>
      </com.fanap.business.customer.valueobjects.SearchCustomerAddressEsbVO>
      <com.fanap.business.customer.valueobjects.SearchCustomerAddressEsbVO>
        <address>استعلام آدرس و کدپستی : مازندران -  بخش :مرکزی -   نوع منطقه جغرافیایی :شهر -   نام منطقه جغرافیایی :ساری -   محله :طبرستان - گل و بلبل -   معبر ماقبل آخر :خیابان دریا ششم [گل وبلبل] -   معبر آخر :بن بست (اول) -   پلاک :19.0</address>
        <postCode>4816815749</postCode>
        <cellphoneNo>01133249482</cellphoneNo>
        <addressType>OTHER</addressType>
        <provinceCode></provinceCode>
        <cityName></cityName>
        <eparchyCode></eparchyCode>
      </com.fanap.business.customer.valueobjects.SearchCustomerAddressEsbVO>
    </addressEsbVOList>
    <cid>10008</cid>
    <approveDate>1400/02/08</approveDate>
    <approveType>MANUALLY</approveType>
    <createBranchCode>1</createBranchCode>
    <createDate>1397/08/23</createDate>
    <createTime>12:34:37.377</createTime>
    <customerType>RealCustomer</customerType>
    <cellphoneNumber>09372719577</cellphoneNumber>
    <shahab>1000004949642894</shahab>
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
  <responseTimeMillis>3666</responseTimeMillis>
  <requestDateTime>1400/02/08-15:19.21.394</requestDateTime>
  <responseDateTime>1400/02/08-15:19.25.060</responseDateTime>
</com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO>"
            },
            new object[]
            {
                @"<com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO>
  <searchCustomerVOs class=""com.fanap.business.customer.valueobjects.SearchEsbRealCustomerVO"">
    <birthCityName>دوشنبه</birthCityName>
    <birthDate>1397/09/12</birthDate>
    <customerId>10105</customerId>
    <deathStatus>ALIVE</deathStatus>
    <fatherName>روسخ</fatherName>
    <firstName>ديويد سوده</firstName>
    <genderType>MALE</genderType>
    <identificationNumber>0</identificationNumber>
    <lastName>د اکپرايل</lastName>
    <nationalCode>0420240608</nationalCode>
    <birthCountry>IRN</birthCountry>
    <validateCustomer>NOTSENDED</validateCustomer>
    <latinFirstName>d omhaoma</latinFirstName>
    <latinLastName>hmafrda a</latinLastName>
    <nationality>AFG</nationality>
    <universalId>0420240608</universalId>
    <identificationDocumentExpirationDate>1399/12/04</identificationDocumentExpirationDate>
    <identificationDocumentIssueDate>1399/11/13</identificationDocumentIssueDate>
    <identificationDocumentNumber>4</identificationDocumentNumber>
    <identificationDocumentType>GOZARNAMEH</identificationDocumentType>
    <serialNumber>123455</serialNumber>
    <seriNumber>ا30</seriNumber>
    <isSecondary>false</isSecondary>
    <addressEsbVOList>
      <com.fanap.business.customer.valueobjects.SearchCustomerAddressEsbVO>
        <address>محل کار - خوزستان - دوشنبه - جردن - 25 -   پلاک 33</address>
        <postCode>3716833899</postCode>
        <email>sxcascasc.asasxasx@bhjbkhjbk.com</email>
        <addressType>WORK</addressType>
        <provinceCode>13</provinceCode>
        <cityName>دوشنبه</cityName>
        <eparchyCode>65397</eparchyCode>
      </com.fanap.business.customer.valueobjects.SearchCustomerAddressEsbVO>
    </addressEsbVOList>
    <cid>10105</cid>
    <approveDate>1400/02/08</approveDate>
    <approveType>MANUALLY</approveType>
    <createBranchCode>323</createBranchCode>
    <createDate>1397/09/14</createDate>
    <createTime>11:29:21.329</createTime>
    <customerType>ForeignRealCustomer</customerType>
    <cellphoneNumber>09351685495</cellphoneNumber>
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
  <responseTimeMillis>3401</responseTimeMillis>
  <requestDateTime>1400/02/08-15:23.18.699</requestDateTime>
  <responseDateTime>1400/02/08-15:23.22.100</responseDateTime>
</com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO>"
            }
        };

        [Fact]
        public async Task Mediator_NationalCodeEmpty_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'nationalCode':''}");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }

        [Fact]
        public async Task Mediator_ValidSearchRealCustomerByNationalCode_SuccessResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'nationalCode':'0083063811'}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO>
  <searchCustomerVOs class=""com.fanap.business.customer.valueobjects.SearchEsbRealCustomerVO"">
    <birthCityCode>10000</birthCityCode>
    <birthCityName>تهران</birthCityName>
    <birthDate>1364/08/23</birthDate>
    <customerId>10008</customerId>
    <deathStatus>DEAD</deathStatus>
    <degreeType>MA</degreeType>
    <fatherName>مدحم</fatherName>
    <firstName>سامان</firstName>
    <genderType>MALE</genderType>
    <identificationNumber>366666</identificationNumber>
    <lastName>hmmmh</lastName>
    <marriageType>SINGLE</marriageType>
    <nationalCode>0085263970</nationalCode>
    <birthCertificateSerialNumber>ا11111111</birthCertificateSerialNumber>
    <validateCustomer>NOTSENDED</validateCustomer>
    <address>محل سکونت - تهران - تهران - سلام - dv -   پلاک سلسيب -   طبقه 1 -   واحد d</address>
    <postCode>1651737481</postCode>
    <cellphoneNo>44232323</cellphoneNo>
    <deathDate>1398/12/12</deathDate>
    <addressType>HOME</addressType>
    <provinceCode>08</provinceCode>
    <cityName>تهران</cityName>
    <eparchyCode>10000</eparchyCode>
    <serialNumber></serialNumber>
    <seriNumber>ا11</seriNumber>
    <cid>10008</cid>
    <approveDate>1399/11/14</approveDate>
    <approveType>MANUALLY</approveType>
    <createBranchCode>1</createBranchCode>
    <createDate>1397/08/23</createDate>
    <createTime>12:34:37.377</createTime>
    <customerType>RealCustomer</customerType>
    <cellphoneNumber>09372719577</cellphoneNumber>
    <shahab>1000004949642894</shahab>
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
  <responseTimeMillis>13012</responseTimeMillis>
  <requestDateTime>1399/11/14-15:16.06.633</requestDateTime>
  <responseDateTime>1399/11/14-15:16.19.645</responseDateTime>
</com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess:true", DispatcherMessage.EndPointResponse.Replace("\"", ""));
        }

        [Fact]
        public async Task Mediator_InValidSearchRealCustomerByNationalCode_UnSuccessResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'nationalCode':'00830638119'}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO>
  <rsCode>CU_98</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>6255</responseTimeMillis>
  <requestDateTime>1399/05/14-10:13.18.818</requestDateTime>
  <responseDateTime>1399/05/14-10:13.25.073</responseDateTime>
</com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Theory]
        [MemberData(nameof(ValidEndPointResponses))]
        public async Task Mediator_IfAddressEsbVoListNotNull_SuccessResult(string data)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'nationalCode':'0083063811'}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = data;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess:true", DispatcherMessage.EndPointResponse.Replace("\"", ""));
        }
    }
}
