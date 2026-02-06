using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Mediator.In.Core.RegisterDDCO.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.RegisterDDCO
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Core.RegisterDDCO.Mediator>
        {
            [Theory]
            [MemberData(nameof(DataGenerator.ExceptionInFlowData), MemberType = typeof(DataGenerator))]
            public async Task Mediator_InvalidData_ESBThrowException(object input)
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input.ToJson());
                await Assert.ThrowsAsync<MediatorException>(async () =>
                {
                    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                });
            }
        }

        public class OutflowTest : MediatorInitializer<Mediator.In.Core.RegisterDDCO.Mediator>
        {
            [Fact]
            public async Task Mediator_WhenDataIsValid_RerurnRsCode1()
            {
                DispatcherMessage.EndPointResponse = GenerateSuccessCoreResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.True(result.IsSuccess);
                Assert.Equal(1, result.RsCode);
            }

            [Fact]
            public async Task Mediator_WhenDataInvalid_RerurnRsCode0()
            {
                DispatcherMessage.EndPointResponse = GenerateUnsuccessCoreResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(0, result.RsCode);
            }

            [Fact]
            public async Task Mediator_WhenRequestCollectionDateExpire_RerurnRsCode0()
            {
                DispatcherMessage.EndPointResponse = GenerateUnsuccessCoreResponseWhenRequestCollectionDateExpire();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(0, result.RsCode);
            }

            #region Private Methods
            private string GenerateSuccessCoreResponse()
            {
                return @"<com.fanap.business.report.valueobjects.directdebit.RegisterDDCOServiceVO>
  <endToEndId>140103030570000001</endToEndId>
  <creditorName>elham دخابدده</creditorName>
  <creditorBank>پاسارگاد</creditorBank>
  <creditorId>IR53ZZZIR490572001011100010045028</creditorId>
  <creditorIban>IR490572001011100010045028</creditorIban>
  <creditorBranchId>100</creditorBranchId>
  <debtorBank>توسعه تعاون</debtorBank>
  <debtorName>الهام خدابنده لو</debtorName>
  <debtorId>0081068621</debtorId>
  <debtorIban>IR270220180205112452320001</debtorIban>
  <debtorBranchId>1</debtorBranchId>
  <amount>100</amount>
  <requestCollectionDate>1401/06/26</requestCollectionDate>
  <transferMoneyBillNumber>shenasevariz</transferMoneyBillNumber>
  <Currency>ريال</Currency>
  <preNotificationDate>1399/06/26</preNotificationDate>
  <preNotificationId>شناسه اطلاعيه</preNotificationId>
  <purposeCode>پرداخت مربوط به تسهیلات وام خودرو مالی</purposeCode>
  <referredDocNumber>120898ZZ</referredDocNumber>
  <additionalInformation>شرح انتقال</additionalInformation>
  <state>ثبت شده</state>
  <mandateRequestId>14010303057010000006</mandateRequestId>
  <maxAmount>100</maxAmount>
  <fromDate>1401/03/11</fromDate>
  <toDate>1401/12/29</toDate>
  <rsCode>DD_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>2854</responseTimeMillis>
  <requestDateTime>1401/03/03-15:56.28.733</requestDateTime>
  <responseDateTime>1401/03/03-15:56.31.587</responseDateTime>
</com.fanap.business.report.valueobjects.directdebit.RegisterDDCOServiceVO>";
            }

            private string GenerateUnsuccessCoreResponse()
            {
                return @"<com.fanap.business.deposit.valueobjects.GeneralVO>
  <rsCode>DD_161</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>تاریخ دستور برداشت نمی تواند تاریخ گذشته باشد</errorMessage>
  <responseTimeMillis>127</responseTimeMillis>
  <requestDateTime>1401/03/03-15:47.33.754</requestDateTime>
  <responseDateTime>1401/03/03-15:47.33.881</responseDateTime>
</com.fanap.business.deposit.valueobjects.GeneralVO>";
            }

            private string GenerateUnsuccessCoreResponseWhenRequestCollectionDateExpire()
            {
                return @"<com.fanap.business.report.valueobjects.directdebit.RegisterDDCOServiceVO>
  <rsCode>DD_86</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>مجوز در تاریخ ثبت شده منقضی می شود لذا امکان ثبت وجود ندارد</errorMessage>
  <responseTimeMillis>5604</responseTimeMillis>
  <requestDateTime>1400/11/10-11:46.41.718</requestDateTime>
  <responseDateTime>1400/11/10-11:46.47.322</responseDateTime>
</com.fanap.business.report.valueobjects.directdebit.RegisterDDCOServiceVO>";
            }
            #endregion
        }
    }
}
