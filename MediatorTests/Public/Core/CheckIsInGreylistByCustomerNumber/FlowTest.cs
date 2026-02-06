using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.In.Core.CheckIsInGreylistByCustomerNumber.Models;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.CheckIsInGreylistByCustomerNumber
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Core.CheckIsInGreylistByCustomerNumber.Mediator>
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

        public class OutflowTest : MediatorInitializer<Mediator.In.Core.CheckIsInGreylistByCustomerNumber.Mediator>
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
                          <customerNumber>419133</customerNumber>
                          <firstName>ميلاد تست</firstName>
                          <lastName>حاجي زاده تست</lastName>
                          <certificateNumber>0</certificateNumber>
                          <fatherName>حاجي زاده تست</fatherName>
                          <birthDate>1373/11/14</birthDate>
                          <nationality>ايران</nationality>
                          <mails>
                            <com.fanap.service.customer.serviceobjects.MailSharedVO>
                              <id>0</id>
                              <mailDate>1401/02/26</mailDate>
                              <number>030303</number>
                            </com.fanap.service.customer.serviceobjects.MailSharedVO>
                          </mails>
                          <birthLocation>تهران - 100100</birthLocation>
                          <guiltType>
                            <com.fanap.service.shared.serviceobjects.CategoryElementVO>
                              <value>کلاهبرداری</value>
                            </com.fanap.service.shared.serviceobjects.CategoryElementVO>
                            <com.fanap.service.shared.serviceobjects.CategoryElementVO>
                              <value>جعل</value>
                            </com.fanap.service.shared.serviceobjects.CategoryElementVO>
                            <com.fanap.service.shared.serviceobjects.CategoryElementVO>
                              <value>سرقت</value>
                            </com.fanap.service.shared.serviceobjects.CategoryElementVO>
                            <com.fanap.service.shared.serviceobjects.CategoryElementVO>
                              <value>مظنون</value>
                            </com.fanap.service.shared.serviceobjects.CategoryElementVO>
                          </guiltType>
                          <rsCode>CU_01</rsCode>
                          <transactionCode>-1</transactionCode>
                          <otherValues/>
                          <errorMessage></errorMessage>
                          <responseTimeMillis>4699</responseTimeMillis>
                          <requestDateTime>1401/02/26-17:10.07.453</requestDateTime>
                          <responseDateTime>1401/02/26-17:10.12.152</responseDateTime>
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
  <responseTimeMillis>2693</responseTimeMillis>
  <requestDateTime>1401/02/27-12:07.18.482</requestDateTime>
  <responseDateTime>1401/02/27-12:07.21.175</responseDateTime>
</com.fanap.business.customer.valueobjects.CustomerBlacklistVO>";
            }
            #endregion
        }
    }
}
