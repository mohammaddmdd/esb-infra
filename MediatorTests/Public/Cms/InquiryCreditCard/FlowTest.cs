using Mediator.Cms.InquiryCreditCard.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Models;
using UnitTest.Infrastructure;
using Xunit;
using System.Collections.Generic;
using ServiceBus.ApiGateway.BTM.Helpers;
using Newtonsoft.Json;

namespace MediatorTests.Public.Cms.InquiryCreditCard
{
    public class FlowTest : MediatorInitializer<Mediator.Cms.InquiryCreditCard.Mediator>
    {
        public FlowTest()
        {
            DispatcherMessage.EndPointModel = new EndPointModel();
        }

        public class InflowTest : MediatorInitializer<Mediator.Cms.InquiryCreditCard.Mediator>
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

        public class OutflowTest : MediatorInitializer<Mediator.Cms.InquiryCreditCard.Mediator>
        {
            [Fact]
            public async Task Mediator_WhenDataIsValid_RerurnSuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateSuccessCmsResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.True(result.IsSuccess);
                Assert.Equal(1, result.RsCode);
            }

            [Fact]
            public async Task Mediator_WhenDataIsValid_RerurnSuccessWithErrorMessage()
            {
                DispatcherMessage.EndPointResponse = GenerateSuccessCmsResponseWithErrorMessage();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.True(result.IsSuccess);
                Assert.Equal(1, result.RsCode);
            }

            [Fact]
            public async Task Mediator_WhenCustomerNumberIsInvalid_ReturnUnsuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessCmsResponseWithCustomerNumberIsInvalid();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(0, result.RsCode);
            }

            [Fact]
            public async Task Mediator_WhenCardAccountGroupCodeIsInvalid_ReturnUnsuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessCmsResponseWithCardAccountGroupCodeIsInvalid();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(0, result.RsCode);
            }

            [Fact]
            public async Task Mediator_WhenAccessDenied_ReturnUnsuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessCmsResponseWithAccessDenied();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(0, result.RsCode);
            }
            #region
            private string GenerateSuccessCmsResponse()
            {
                return @"<com.fanap.ccms.valueobjects.service.response.cardaccountrequest.InquiryCardAccountResponseVO>
                            <rsCode>Success</rsCode>
                            <message>عمليات با موفقيت انجام شد</message>
                            <inputData>General</inputData>
                            <coreRSCode></coreRSCode>
                            <inquiryCardAccounts>
    <com.fanap.ccms.valueobjects.service.response.cardaccountrequest.InquiryCardAccountVO>
      <cardIssuanceRequestDate>1399/08/25-09:16.24.000</cardIssuanceRequestDate>
      <fileNumber>11005533</fileNumber>
      <cardAccountState>فعال</cardAccountState>
      <cardAccountExpireDate>1400/08/26-23:59.59.000</cardAccountExpireDate>
      <cardPAN>5022296600001371</cardPAN>
      <cardIssuanceState>صادر شده</cardIssuanceState>
      <cardExpireDate>1401/08/26-23:59.59.000</cardExpireDate>
    </com.fanap.ccms.valueobjects.service.response.cardaccountrequest.InquiryCardAccountVO>
  </inquiryCardAccounts>
</com.fanap.ccms.valueobjects.service.response.cardaccountrequest.InquiryCardAccountResponseVO>";
            }

            private string GenerateSuccessCmsResponseWithErrorMessage()
            {
                return @"<com.fanap.ccms.valueobjects.service.response.cardaccountrequest.InquiryCardAccountResponseVO>
  <rsCode>Success</rsCode>
  <inputData>General</inputData>
  <message>عمليات با موفقيت انجام شد</message>
  <coreRSCode></coreRSCode>
  <inquiryCardAccounts>
    <com.fanap.ccms.valueobjects.service.response.cardaccountrequest.InquiryCardAccountVO>
      <cardIssuanceRequestDate>1400/04/08-10:00.36.000</cardIssuanceRequestDate>
      <cardAccountState>پردازش نشده</cardAccountState>
      <cardIssuanceState>صادر نشده</cardIssuanceState>
      <errorMsg>اين سپرده متعلق به اين مشتري نيست</errorMsg>
    </com.fanap.ccms.valueobjects.service.response.cardaccountrequest.InquiryCardAccountVO>
  </inquiryCardAccounts>
</com.fanap.ccms.valueobjects.service.response.cardaccountrequest.InquiryCardAccountResponseVO>";
            }

            private string GenerateUnSuccessCmsResponseWithCustomerNumberIsInvalid()
            {
                return @"<com.fanap.ccms.valueobjects.service.response.cardaccountrequest.InquiryCardAccountResponseVO>
                                                        <rsCode>InvalidInputData</rsCode>
                                                        <inputData>CustomerNumber</inputData>
                                                        <message>شماره مشتري نامعتبر است</message>
                                                        <coreRSCode></coreRSCode>
                                                   </com.fanap.ccms.valueobjects.service.response.cardaccountrequest.InquiryCardAccountResponseVO>";
            }

            private string GenerateUnSuccessCmsResponseWithCardAccountGroupCodeIsInvalid()
            {
                return @"<com.fanap.ccms.valueobjects.service.response.cardaccountrequest.InquiryCardAccountResponseVO>
                                                        <rsCode>BusinessException</rsCode>
                                                        <inputData>General</inputData>
                                                        <message>گروه پرونده اعتباري مورد نظر يافت نشد</message>
                                                    </com.fanap.ccms.valueobjects.service.response.cardaccountrequest.InquiryCardAccountResponseVO>";
            }

            private string GenerateUnSuccessCmsResponseWithAccessDenied()
            {
                return @"<com.fanap.cms.service.valueobjects.ResponseVO>
                                                        <rsCode>SecurityException</rsCode>
                                                        <inputData>General</inputData>
                                                        <message>این کاربر مجوز استفاده از این سرویس را ندارد</message>
                                                    </com.fanap.cms.service.valueobjects.ResponseVO>";
            }
            #endregion
        }
    }
}
