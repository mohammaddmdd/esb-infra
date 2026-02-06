using Mediator.In.ModernBanking.SearchMandateTransaction.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.ModernBanking.SearchMandateTransaction
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.ModernBanking.SearchMandateTransaction.Mediator>
        {
            [Theory]
            [MemberData(nameof(DataGenerator.ExceptionInFlowData), MemberType = typeof(DataGenerator))]
            public async Task Mediator_InvalidData_ESBThrowException(object inputReq)
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputReq.ToJson());
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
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

        public class OutflowTest : MediatorInitializer<Mediator.In.ModernBanking.SearchMandateTransaction.Mediator>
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
         return @"[{ ""uniqueNumber"": 213531151001,
        ""campaignUniqueNumber"": 213531127001,
        ""campaignName"": ""طرح برای مجوز "",
        ""mandateUniqueNumber"": 213531149001,
        ""transferBillNumber"": ""1212312123"",
        ""customerIdentificationNumber"": ""0022206663"",
        ""customerNumber"": ""10068"",
        ""organizationUniqueNumber"": 213520734002,
        ""organizationName"": ""سازمان حسنا"",
        ""amount"": 1.00,
        ""transactionCode"": ""0.0.0.0:443$4079_1639927455342_admin_10.100.8.217_100"",
        ""transactionDate"": ""2021-12-19T11:51:52.8030757Z"",
        ""transactionStatus"": 2  }]";
            }
            private string GenerateUnSuccessResponse()
            {
                return @"[]";
            }
            #endregion
        }
    }
}
