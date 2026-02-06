using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.In.Core.CheckIsInBlacklistByCustomerNumber.Models;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.CheckIsInBlacklistByCustomerNumber
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Core.CheckIsInBlacklistByCustomerNumber.Mediator>
        {
            [Theory]
            [MemberData(nameof(DataGenerator.ExceptionInFlowData), MemberType = typeof(DataGenerator))]
            public async Task Mediator_InvalidData_ESBThrowException(object inputReq)
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputReq.ToJson());
                await Assert.ThrowsAsync<MediatorException>(async () =>
                {
                    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                });
            }
        }

        public class OutflowTest : MediatorInitializer<Mediator.In.Core.CheckIsInBlacklistByCustomerNumber.Mediator>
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
                return @"<com.fanap.business.customer.valueobjects.CustomerBlacklistVO>
  <customerNumber>420133</customerNumber>
  <firstName>کوثر</firstName>
  <lastName>مجيدي</lastName>
  <nationalCode>0428749224</nationalCode>
  <certificateNumber>8888888</certificateNumber>
  <fatherName>محمدعلي</fatherName>
  <birthDate>1350/02/26</birthDate>
  <referenceReporter>قوه قضاييه</referenceReporter>
  <nationality>ايران</nationality>
  <restrictions>
    <com.fanap.business.customer.valueobjects.BlackListRestrictionVo>
      <restrictionValue>محرومیت  افتتاح سپرده</restrictionValue>
    </com.fanap.business.customer.valueobjects.BlackListRestrictionVo>
    <com.fanap.business.customer.valueobjects.BlackListRestrictionVo>
      <restrictionValue>محرومیت عدم صدور صورتحساب</restrictionValue>
    </com.fanap.business.customer.valueobjects.BlackListRestrictionVo>
  </restrictions>
  <reasons>
    <com.fanap.service.shared.serviceobjects.CategoryElementVO>
      <value>دستور افشارپاد</value>
    </com.fanap.service.shared.serviceobjects.CategoryElementVO>
    <com.fanap.service.shared.serviceobjects.CategoryElementVO>
      <value>99999</value>
    </com.fanap.service.shared.serviceobjects.CategoryElementVO>
    <com.fanap.service.shared.serviceobjects.CategoryElementVO>
      <value>کارهاي خلاف</value>
    </com.fanap.service.shared.serviceobjects.CategoryElementVO>
    <com.fanap.service.shared.serviceobjects.CategoryElementVO>
      <value>ورژني</value>
    </com.fanap.service.shared.serviceobjects.CategoryElementVO>
  </reasons>
  <mails>
    <com.fanap.service.customer.serviceobjects.MailSharedVO>
      <id>0</id>
      <mailDate>1401/02/26</mailDate>
      <number>010101</number>
    </com.fanap.service.customer.serviceobjects.MailSharedVO>
  </mails>
  <rsCode>CU_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>9819</responseTimeMillis>
  <requestDateTime>1401/02/27-12:35.12.743</requestDateTime>
  <responseDateTime>1401/02/27-12:35.22.562</responseDateTime>
</com.fanap.business.customer.valueobjects.CustomerBlacklistVO>";
            }
            private string GenerateUnSuccessCoreResponse()
            {
                return @"<com.fanap.business.customer.valueobjects.CustomerBlacklistVO>
  <rsCode>CU_98</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>شماره مشتری معتبر نیست
شماره مشتری معتبر نیست</errorMessage>
  <responseTimeMillis>3057</responseTimeMillis>
  <requestDateTime>1401/02/27-12:38.01.406</requestDateTime>
  <responseDateTime>1401/02/27-12:38.04.463</responseDateTime>
</com.fanap.business.customer.valueobjects.CustomerBlacklistVO>";
            }
            #endregion
        }
    }
}