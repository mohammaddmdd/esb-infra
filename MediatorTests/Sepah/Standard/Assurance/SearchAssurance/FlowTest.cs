using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Sepah.Standard.Assurance.SearchAssurance
{
    public class FlowTest : MediatorInitializer<Mediator.SearchAssurance.Mediator>
    {

        public static IEnumerable<object[]> invalidDatas = new List<object[]>()
        {
            new object[] {@"{""Serial"":""""}" },

        };
        [Fact]
        public async Task WithValidData_MediatorForBailReturnSuccessResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""Serial"":""29540""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.loan.valueobjects.SearchAssuranceVO>
  <assuranceVOs>
    <com.fanap.business.loan.valueobjects.AssuranceVO>
      <remainingPrice>100</remainingPrice>
      <assurancePrice>464</assurancePrice>
      <assuranceTypeName>سند ملکي مسکوني</assuranceTypeName>
      <assuranceTypeCode>4</assuranceTypeCode>
      <mortgageDuration>110</mortgageDuration>
      <customerNumber>100</customerNumber>
      <createDate>1397/09/13</createDate>
      <expireDate>1406/11/13</expireDate>
      <stateCode>08</stateCode>
      <cityCode>2323</cityCode>
      <address>23</address>
      <postalCode>23</postalCode>
      <nationalityCode>0430508832</nationalityCode>
      <customerTitle>شيوا دهاطلبازا</customerTitle>
      <isLoanSubject>false</isLoanSubject>
    </com.fanap.business.loan.valueobjects.AssuranceVO>
  </assuranceVOs>
  <rsCode>LO_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>2808</responseTimeMillis>
  <requestDateTime>1400/04/10-15:00.56.557</requestDateTime>
  <responseDateTime>1400/04/10-15:00.59.365</responseDateTime>
</com.fanap.business.loan.valueobjects.SearchAssuranceVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task WithValidData_MediatorForLoanReturnSuccessResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""Serial"":""29540""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.loan.valueobjects.SearchAssuranceVO>
  <assuranceVOs>
    <com.fanap.business.loan.valueobjects.AssuranceVO>
      <assurancePrice>100000000</assurancePrice>
      <assuranceTypeName>کالا</assuranceTypeName>
      <assuranceTypeCode>1</assuranceTypeCode>
      <mortgageDuration>10</mortgageDuration>
      <customerNumber>10074</customerNumber>
      <fileNumbers></fileNumbers>
      <createDate>1400/04/10</createDate>
      <expireDate>1399/09/23</expireDate>
      <stateCode>01</stateCode>
      <cityCode>45000</cityCode>
      <address>1</address>
      <postalCode>1236547891</postalCode>
      <nationalityCode>1110678381</nationalityCode>
      <customerTitle>اکبر زدکابرک ي</customerTitle>
      <isLoanSubject>true</isLoanSubject>
    </com.fanap.business.loan.valueobjects.AssuranceVO>
  </assuranceVOs>
  <rsCode>LO_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>3260</responseTimeMillis>
  <requestDateTime>1400/04/10-15:26.03.340</requestDateTime>
  <responseDateTime>1400/04/10-15:26.06.600</responseDateTime>
</com.fanap.business.loan.valueobjects.SearchAssuranceVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task WithInvalidData_MediatorReturnUnsuccessResult()
        {

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""Serial"":""2""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.loan.valueobjects.SearchAssuranceVO>
  <rsCode>LO_1006</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>ترهین وثیقه انجام نشده است. امکان ثبت بیمه وجود ندارد.</errorMessage>
  <responseTimeMillis>2340</responseTimeMillis>
  <requestDateTime>1400/04/10-15:09.21.969</requestDateTime>
  <responseDateTime>1400/04/10-15:09.24.309</responseDateTime>
</com.fanap.business.loan.valueobjects.SearchAssuranceVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Theory]
        [MemberData(nameof(invalidDatas))]
        public async Task Mediator_InvalidData_ThrowException(string input)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });

        }

    }
}
