using Mediator.In.Insurance.UsageCode.Models;
using Newtonsoft.Json;
using System.Net;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Insurance.UsageCode
{
    public class FlowTest
    {

        public class OutflowTest : MediatorInitializer<Mediator.In.Insurance.UsageCode.Mediator>
        {
            public OutflowTest()
            {
                DispatcherMessage.ApiOptions.Add("InsuranceSessionIdExpireDate", "90");
                DispatcherMessage.ApiOptions.Add("UsageCodeResponseExpireTime", "30");
            }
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
            public async Task Mediator_WhenSuccessIsFalseInResponse_ReturnUnsuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessResponse();
                DispatcherMessage.StatusCode = HttpStatusCode.OK;

                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(1651, result.RsCode);
            }
            [Fact]
            public async Task Mediator_WhenHttpStatusCodeIsBadRequest_ReturnUnsuccess()
            {
                DispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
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
        ""moredEstefadehID"": 1,
        ""moredEstefadeh"": ""شخصي(سواري)"",
        ""centInsurCode"" : """",
        ""noeVasilehList"": [
            {
                ""noeVasilehID"": 1
            }
        ]
    },
    {
        ""success"": true,
        ""hasError"": false,
        ""validations"": [],
        ""moredEstefadehID"": 2,
        ""moredEstefadeh"": ""كرايه شهري"",
        ""centInsurCode"" : """",
        ""noeVasilehList"": [
            {
                ""noeVasilehID"": 1
            }
        ]
    },
    {
        ""success"": true,
        ""hasError"": false,
        ""validations"": [],
        ""moredEstefadehID"": 3,
        ""moredEstefadeh"": ""تاكسي"",
        ""centInsurCode"" : """",
        ""noeVasilehList"": [
            {
                ""noeVasilehID"": 1
            }
        ]
    }
]";
            }
            private string GenerateUnSuccessResponse()
            {
                return @"[
    {
        ""success"": false,
        ""hasError"": true,
        ""validations"": [],
     }
]";
            }
            #endregion

        }
    }
}