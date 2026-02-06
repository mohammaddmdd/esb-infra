using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Mediator.In.Cms.DeleteCardServiceItem.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Cms.DeleteCardServiceItem
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Cms.DeleteCardServiceItem.Mediator>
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

        public class OutflowTest : MediatorInitializer<Mediator.In.Cms.DeleteCardServiceItem.Mediator>
        {
            [Fact]
            public async Task Mediator_WhenDataIsValid_RerurnSuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateSuccessResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.True(result.IsSuccess);
                Assert.Equal(1, result.RsCode);
            }
            [Fact]
            public async Task Mediator_ReturnUnsuccessWhenServiceIdIsNotCorrect()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessResponseWhenServiceIdIsNotCorrect();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(1651, result.RsCode);
            }

            [Fact]
            public async Task Mediator_ReturnUnsuccessWhenCardNumberIsNotValied()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessResponseWhenCardNumberIsNotValied();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(1675, result.RsCode);
            }

            [Fact]
            public async Task Mediator_ReturnUnsuccessWhenCardNotFound()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessResponseWhenCardNotFound();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(1651, result.RsCode);
            }

            [Fact]
            public async Task Mediator_ReturnUnsuccessWhenInputIsNoCorrect()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessResponseWhenInputIsNoCorrect();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(0, result.RsCode);
            }

            [Fact]
            public async Task Mediator_ReturnUnsuccessWhenServiceIdNotDeclare()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessResponseWhenServiceIdNotDeclare();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(1651, result.RsCode);
            }

            #region
            private string GenerateSuccessResponse()
            {
                return @"<com.fanap.cms.service.valueobjects.ResponseVO>
                              <rsCode>Success</rsCode>
                              <serviceRsCode>1</serviceRsCode>
                              <serviceRsCodeString>Success</serviceRsCodeString>
                              <inputData>General</inputData>
                              <message>عمليات با موفقيت انجام شد</message>
                              <coreRSCode></coreRSCode>
                            </com.fanap.cms.service.valueobjects.ResponseVO>";
            }
            private string GenerateUnSuccessResponseWhenServiceIdIsNotCorrect()
            {
                return @"<com.fanap.cms.service.valueobjects.ResponseVO>
                            <rsCode>BusinessException</rsCode>
                            <serviceRsCode>1</serviceRsCode>
                            <serviceRsCodeString>Success</serviceRsCodeString>
                            <inputData>General</inputData>
                            <message>محدودیت مورد نظر حجمی نیست</message>
                            <coreRSCode></coreRSCode>
                            </com.fanap.cms.service.valueobjects.ResponseVO>";
            }
            private string GenerateUnSuccessResponseWhenCardNumberIsNotValied()
            {
                return @"<com.fanap.cms.service.valueobjects.ResponseVO>
                            <rsCode>InvalidInputData</rsCode>
                            <serviceRsCode>1</serviceRsCode>
                            <serviceRsCodeString>Success</serviceRsCodeString>
                            <inputData>CardPAN</inputData>
                            <message>شماره کارت نامعتبر است</message>
                            <coreRSCode></coreRSCode>
                            </com.fanap.cms.service.valueobjects.ResponseVO>";
            }
            private string GenerateUnSuccessResponseWhenCardNotFound()
            {
                return @"<com.fanap.cms.service.valueobjects.ResponseVO>
                           <rsCode>BusinessException</rsCode>
                           <serviceRsCode>1</serviceRsCode>
                           <serviceRsCodeString>Success</serviceRsCodeString>
                           <inputData>General</inputData>
                           <message>کارت يافت نشد : شماره کارت = 5022299100003</message>
                           <coreRSCode></coreRSCode>
                           </com.fanap.cms.service.valueobjects.ResponseVO>";
            }
            private string GenerateUnSuccessResponseWhenInputIsNoCorrect()
            {
                return @"<com.fanap.cms.service.valueobjects.ResponseVO>
                            <rsCode>InvalidInputData</rsCode>
                            <serviceRsCode>1</serviceRsCode>
                            <serviceRsCodeString>Success</serviceRsCodeString>
                            <inputData>CardServiceId</inputData>
                            <message>اطلاعات ورودي صحيح نیست</message>
                            <coreRSCode></coreRSCode>
                            </com.fanap.cms.service.valueobjects.ResponseVO>";
            }
            private string GenerateUnSuccessResponseWhenServiceIdNotDeclare()
            {
                return @"<com.fanap.cms.service.valueobjects.ResponseVO>
                            <rsCode>BusinessException</rsCode>
                            <serviceRsCode>1</serviceRsCode>
                            <serviceRsCodeString>Success</serviceRsCodeString>
                            <inputData>General</inputData>
                            <message>محدودیت مورد نظر برای این کارت تعریف نشده است</message>
                            <coreRSCode></coreRSCode>
                            </com.fanap.cms.service.valueobjects.ResponseVO>";
            }
            #endregion
        }
    }
}
