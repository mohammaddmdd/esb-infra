using Mediator.In.Insurance.TaahodSarneshin.Models;
using Newtonsoft.Json;
using System.Net;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Insurance.TaahodSarneshin
{
    public class FlowTest
    {
        public class OutflowTest : MediatorInitializer<Mediator.In.Insurance.TaahodSarneshin.Mediator>
        {
            public OutflowTest()
            {
                DispatcherMessage.ApiOptions.Add("InsuranceSessionIdExpireDate", "90");
                DispatcherMessage.ApiOptions.Add("TaahodSarneshinResponseExpireTime", "365");
            }

            [Fact]
            public async Task Mediator_WhenSuccessIsTrue_RerurnSuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateSuccessResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.True(result.IsSuccess);
                Assert.Equal(1, result.RsCode);
            }

            [Fact]
            public async Task Mediator_WhenSuccessIsFalse_RerurnUnSuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(1651, result.RsCode);
            }

            [Fact]
            public async Task Mediator_WhenHtttpStatusCodeNotOk_RerurnUnSuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessResponse();
                DispatcherMessage.StatusCode = HttpStatusCode.InternalServerError;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(804, result.RsCode);
            }

            #region
            private string GenerateSuccessResponse()
            {
                return @"[
    {
        ""success"": true,
        ""hasError"": false,
        ""validations"": [],
        ""mablaghTaahod"": 3.6E9,
        ""vahedPooli"": ""ريال""
    },
    {
        ""success"": true,
        ""hasError"": false,
        ""validations"": [],
        ""mablaghTaahod"": 4.8E9,
        ""vahedPooli"": ""ريال""
    }
]";
            }

            private string GenerateUnSuccessResponse()
            {
                return @"[
    {
        ""success"": false,
        ""hasError"": false,
        ""validations"": []
    }
]";
            }
            #endregion
        }
    }
}
