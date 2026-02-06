using Mediator.In.ModernBanking.SearchMandate.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.ModernBanking.SearchMandate
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.ModernBanking.SearchMandate.Mediator>
        {
            [Theory]
            [MemberData(nameof(DataGenerator.ExceptionInFlowData), MemberType = typeof(DataGenerator))]
            public async Task Mediator_InvalidData_ESBThrowException(object inputReq)
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputReq.ToJson());
                DispatcherMessage.RequestHeaders.Add("AccessToken", new string[] { "test" });
                await Assert.ThrowsAsync<MediatorException>(async () =>
                {
                    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                });
            }

            [Theory]
            [MemberData(nameof(DataGenerator.ExceptionInFlowForHeader), MemberType = typeof(DataGenerator))]
            public async Task Mediator_InvalidToken_ESBThrowException(object inputReq)
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputReq.ToJson());
                await Assert.ThrowsAsync<MediatorException>(async () =>
                {
                    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                });
            }

        }

        public class OutflowTest : MediatorInitializer<Mediator.In.ModernBanking.SearchMandate.Mediator>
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
            public async Task Mediator_WhenDataIsInvalid_ReturnUnsuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);

                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
            }

            #region
            private string GenerateSuccessResponse()
            {
                return @"[{
        ""campaignUniqueNumber"": 213600810002,
        ""campaignName"": ""نام"",
        ""organizationRelationUniqueNumber"": 213520905001,
        ""parentOrganizationUniqueNumber"": 213341443001,
        ""childOrganizationUniqueNumber"": 213520734002,
        ""parentOrganizationName"": ""ویرایش سازمان"",
        ""childOrganizationName"": ""سازمان حسنا"",
        ""customerIdentificationNumber"": ""0022206663"",
        ""customerNumber"": ""10068"",
        ""customerName"": ""سينا سحنيس"",
        ""depositNumber"": ""201.40.10068.1"",
        ""uniqueNumber"": 213600811001,
        ""clientRequestId"": ""2322"",
        ""createDate"": ""2021-12-26T08:11:02.9305602Z"",
        ""recordStatus"": 1,
        ""recordVersion"": 18107,
        ""campaignExpireDate"": ""2022-12-25T05:40:56.157Z"",
        ""campaignLimitations"": [
            {
                    ""value"": 3.00,
                ""actionType"": 1,
                ""periodType"": 1,
                ""valueType"": 3
            }
        ]
    }
]";
            }
            private string GenerateUnSuccessResponse()
            {
                return @"[]";
            }
            #endregion
        }
    }
}
