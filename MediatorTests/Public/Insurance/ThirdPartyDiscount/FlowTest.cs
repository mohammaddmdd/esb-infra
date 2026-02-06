using Mediator.In.Insurance.ThirdPartyDiscount.Models;
using Newtonsoft.Json;
using System.Net;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Insurance.ThirdPartyDiscount
{
    public class FlowTest
    {
        public class OutflowTest : MediatorInitializer<Mediator.In.Insurance.ThirdPartyDiscount.Mediator>
        {
            public OutflowTest()
            {
                DispatcherMessage.ApiOptions.Add("InsuranceSessionIdExpireDate", "90");
                DispatcherMessage.ApiOptions.Add("ThirdPartyDiscountResponseExpireTime", "365");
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
        ""id"": 146,
        ""title"": ""سه بار خسارت مالي و دو بار خسارت بدني"",
        ""isSarneshin"": 1,
        ""tedadJaani"": 2,
        ""tedadMaali"": 3,
        ""tedadSarneshin"": 2
    },
    {
        ""success"": true,
        ""hasError"": false,
        ""validations"": [],
        ""id"": 145,
        ""title"": ""يك بار خسارت مالي و سه بار خسارت بدني"",
        ""isSarneshin"": 1,
        ""tedadJaani"": 3,
        ""tedadMaali"": 1,
        ""tedadSarneshin"": 3
    },
    {
        ""success"": true,
        ""hasError"": false,
        ""validations"": [],
        ""id"": 144,
        ""title"": ""سه بار خسارت مالي و يك بار خسارت بدني"",
        ""isSarneshin"": 1,
        ""tedadJaani"": 1,
        ""tedadMaali"": 3,
        ""tedadSarneshin"": 1
    },
    {
    ""success"": true,
        ""hasError"": false,
        ""validations"": [],
        ""id"": 65,
        ""title"": ""سه بار خسارت حوادث راننده"",
        ""isSarneshin"": 0,
        ""tedadJaani"": 0,
        ""tedadMaali"": 0,
        ""tedadSarneshin"": 3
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
