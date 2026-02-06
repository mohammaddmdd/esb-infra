using Mediator.In.Cms.ChangePinByUser.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Cms.ChangePinByUser
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Cms.ChangePinByUser.Mediator>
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

        public class OutflowTest : MediatorInitializer<Mediator.In.Cms.ChangePinByUser.Mediator>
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
            public async Task Mediator_WhenDataIsInValid_RerurnUnSuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessCmsResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(0, result.RsCode);
            }

            #region
            private string GenerateSuccessCmsResponse()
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

            private string GenerateUnSuccessCmsResponse()
            {
                return @"<com.fanap.cms.service.valueobjects.ResponseVO>
                            <rsCode>BusinessException</rsCode>
                            <serviceRsCode>1</serviceRsCode>
                            <serviceRsCodeString>Success</serviceRsCodeString>
                            <inputData>OldPin</inputData>
                            <message>رمز قبلی نادرست است</message>
                            <coreRSCode></coreRSCode>
                         </com.fanap.cms.service.valueobjects.ResponseVO>";
            }
            #endregion
        }
    }
}
