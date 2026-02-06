using Mediator.In.Core.LastCalculationPeriodInfo.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.LastCalculationPeriodInfo
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Core.LastCalculationPeriodInfo.Mediator>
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
        public class OutflowTest : MediatorInitializer<Mediator.In.Core.LastCalculationPeriodInfo.Mediator>
        {
            [Fact]
            public async Task Mediator_WhenDataIsValid_RerurnRsCode1()
            {
                DispatcherMessage.EndPointResponse = GenerateSuccessCoreResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.True(result.IsSuccess);
                Assert.Equal(1, result.RsCode);
            }

            [Fact]
            public async Task Mediator_WhenServerError_ReturnRsCode0()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessCoreResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(0, result.RsCode);
            }

            [Fact]
            public async Task Mediator_WhenDataNotFound_ReturnRsCode1132()
            {
                DispatcherMessage.EndPointResponse = GenerateNotFoundCoreResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(1132, result.RsCode);
            }
        }
        private static string GenerateSuccessCoreResponse()
        {
            return @"{
    ""StatusCode"": 200,
    ""StatusMessage"": ""عملیات با موفقیت انجام شد"",
    ""Result"": {
                ""LastFourMonthPeriodInstanceCalculated"": ""آذر - اسفند  1400"",
        ""CurrentLevelName"": ""طلایی3"",
        ""LastLevel"": null,
        ""NextLevelName"": ""پلاتینی"",
        ""AvarageBalanceFourMonth"": null,
        ""LastBalance"": null,
        ""TotalFourMonthPeriodScore"": null,
        ""LastFourMonthDurationPoint"": null,
        ""TotalOneMonthPeriodScore"": null,
        ""OneMonthPeriodScore"": null,
        ""NextLevelMinimumPoint"": null,
        ""NextLevelMinimumAmount"": null,
        ""FromDate"": ""2021-11-22T00:00:00"",
        ""ToDate"": ""2022-03-20T00:00:00""
    },
    ""Errors"": null
}";
        }

        private static string GenerateUnSuccessCoreResponse()
        {
            return @"{
    ""StatusCode"": 500,
    ""StatusMessage"": ""رخداد خطا در سرور"",
    ""Result"": null,
    ""Errors"": [
        ""خطایی در حین پردازش درخواست رخ داده است""
    ]
}";
        }

        private static string GenerateNotFoundCoreResponse()
        {
            return @"{
    ""StatusCode"": 404,
    ""StatusMessage"": ""عدم وجود داده"",
    ""Result"": null,
    ""Errors"": [
        ""داده‌ای برای مشتری وارد شده وجود ندارد""
    ]
}";
        }
    }
}
