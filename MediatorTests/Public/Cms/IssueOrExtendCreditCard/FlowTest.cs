using Mediator.In.Cms.IssueOrExtendCreditCard.Models;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Cms.IssueOrExtendCreditCard
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Cms.IssueOrExtendCreditCard.Mediator>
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

        public class OutflowTest : MediatorInitializer<Mediator.In.Cms.IssueOrExtendCreditCard.Mediator>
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
            public async Task Mediator_WhenCardNotConfirmedByMacna_ReturnUnsuccess()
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
                return @"<com.fanap.ccms.valueobjects.service.response.card.IssueOrExtendCreditCardResponseVO>
                          <rsCode>Success</rsCode>
                          <inputData>General</inputData>
                          <message>عمليات با موفقيت انجام شد</message>
                          <coreRSCode></coreRSCode>
                          <cardAccountState>6</cardAccountState>
                        </com.fanap.ccms.valueobjects.service.response.card.IssueOrExtendCreditCardResponseVO>";
            }

            private string GenerateUnSuccessCmsResponse()
            {
                return @"<com.fanap.ccms.valueobjects.service.response.card.IssueOrExtendCreditCardResponseVO>
                          <rsCode>CardNotConfirmedByMakna</rsCode>
                          <inputData>Card</inputData>
                          <message>عملیات بر روی کارت تایید نشده توسط مکنا غیرمجاز است</message>
                          <coreRSCode></coreRSCode>
                        </com.fanap.ccms.valueobjects.service.response.card.IssueOrExtendCreditCardResponseVO>";
            }
            #endregion
        }
    }
}
