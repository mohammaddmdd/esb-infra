using Mediator.In.Core.ViewDDCOInfo.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;


namespace MediatorTests.Public.Core.ViewDDCOInfo
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Core.ViewDDCOInfo.Mediator>
        {
            [Theory]
            [MemberData(nameof(DataGenerator.ExceptionInFlowData), MemberType = typeof(DataGenerator))]
            public async Task Mediator_InvalidData_ESBThrowException(object input)
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input.ToJson());
                await Assert.ThrowsAsync<MediatorException>(async () =>
                {
                    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                });
            }
        }
        public class OutflowTest : MediatorInitializer<Mediator.In.Core.ViewDDCOInfo.Mediator>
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
            public async Task Mediator_WhenGenerateUnSuccessCoreResponseWhenInputInvalid()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessCoreResponseWhenInputInvalid();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(0, result.RsCode);
            }
        }
        private static string GenerateSuccessCoreResponse()
        {
            return @"<com.fanap.business.directdebit.valueobjects.model.DDCOViewInfoVO>
  <transactionIdentification></transactionIdentification>
  <messageId></messageId>
  <endToEndId>139808180570000008</endToEndId>
  <creditorName>ريحانه غني پاكدل</creditorName>
  <creditorBank>پاسارگاد</creditorBank>
  <creditorIban>IR470572001010100010081004</creditorIban>
  <creditorId>IR43ZZZIR470572001010100010081004</creditorId>
  <creditorBranchId>1</creditorBranchId>
  <debtorName>بانک تعاون</debtorName>
  <debtorBank>توسعه تعاون</debtorBank>
  <debtorIban>IR270220180205112452320001</debtorIban>
  <debtorId>0010481291</debtorId>
  <debtorBranchId>230</debtorBranchId>
  <amount>1000000</amount>
  <requestCollectionDate>1398/08/18</requestCollectionDate>
  <transferMoneyBillNumber></transferMoneyBillNumber>
  <Currency>ريال</Currency>
  <preNotificationDate></preNotificationDate>
  <preNotificationId></preNotificationId>
  <purposeCode></purposeCode>
  <referredDocNumber>1-101-10081-4/4</referredDocNumber>
  <additionalInformation></additionalInformation>
  <dueDate></dueDate>
  <dueTime></dueTime>
  <state>ثبت شده</state>
  <mandateRequestId>1398051805700010001008102</mandateRequestId>
  <rsCode>DD_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>2715</responseTimeMillis>
  <requestDateTime>1401/03/17-18:24.17.329</requestDateTime>
  <responseDateTime>1401/03/17-18:24.20.044</responseDateTime>
</com.fanap.business.directdebit.valueobjects.model.DDCOViewInfoVO>
";
        }
        private static string GenerateUnSuccessCoreResponseWhenInputInvalid()
        {
            return @"
<com.fanap.business.deposit.valueobjects.GeneralVO>
  <rsCode>DD_166</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>درخواستی با کد پیگیری140002050570000001وجود ندارد</errorMessage>
  <responseTimeMillis>28</responseTimeMillis>
  <requestDateTime>1400/11/11-12:35.06.420</requestDateTime>
  <responseDateTime>1400/11/11-12:35.06.448</responseDateTime>
</com.fanap.business.deposit.valueobjects.GeneralVO>";
        }
    }
}