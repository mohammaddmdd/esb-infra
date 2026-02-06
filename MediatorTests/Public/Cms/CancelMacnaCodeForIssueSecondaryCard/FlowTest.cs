using Mediator.In.Cms.CancelMacnaCodeForIssueSecondaryCard.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Cms.CancelMacnaCodeForIssueSecondaryCard
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Cms.CancelMacnaCodeForIssueSecondaryCard.Mediator>
        {
            [Theory]
            [MemberData(nameof(DataGenerator.ExceptionInFlowData), MemberType = typeof(DataGenerator))]
            public async Task Mediator_InvalidData_ESBThrowException(object inputReq)
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputReq.ToJson());
                await Assert.ThrowsAsync<MediatorException>(async () =>
                {
                    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                });
            }
        }

        public class OutflowTest : MediatorInitializer<Mediator.In.Cms.CancelMacnaCodeForIssueSecondaryCard.Mediator>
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
            public async Task Mediator_WhenCustomerNumberIsInvalid_ReturnUnsuccess()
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
                return @"<com.fanap.ccms.valueobjects.service.response.macna.CancelMacnaForIssueSecondaryCardResponseVO>
                          <rsCode>Success</rsCode>
                          <inputData>General</inputData>
                          <message>عمليات با موفقيت انجام شد</message>
                          <macnaCode>i8686</macnaCode>
                          <cardState>3</cardState>
                        </com.fanap.ccms.valueobjects.service.response.macna.CancelMacnaForIssueSecondaryCardResponseVO>";
            }
            private string GenerateUnSuccessCmsResponse()
            {
                return @"<com.fanap.ccms.valueobjects.service.response.macna.CancelMacnaForIssueSecondaryCardResponseVO>
                          <rsCode>BusinessException</rsCode>
                          <inputData>MacnaCode</inputData>
                          <message>شماره کارت با کد مکنا همخوانی ندارد</message>
                          <coreRSCode></coreRSCode>
                        </com.fanap.ccms.valueobjects.service.response.macna.CancelMacnaForIssueSecondaryCardResponseVO>";
            }
            #endregion
        }
    }
}
