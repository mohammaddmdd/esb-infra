using Mediator.In.Insurance.InsurerData.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Insurance.InsurerData
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Insurance.InsurerData.Mediator>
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
        public class OutflowTest : MediatorInitializer<Mediator.In.Insurance.InsurerData.Mediator>
        {
            public OutflowTest()
            {
                DispatcherMessage.ApiOptions.Add("InsuranceSessionIdExpireDate", "90");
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
                Assert.Equal(1775, result.RsCode);
            }
            #region
            private string GenerateSuccessResponse()
            {
                return @"[
    {
        ""success"": true,
        ""hasError"": false,
        ""validations"": [],
        ""vasilehBinayiID"": 1,
        ""sharh"": ""بدون وسيله بينايي""
    },
    {
        ""success"": true,
        ""hasError"": false,
        ""validations"": [],
        ""vasilehBinayiID"": 2,
        ""sharh"": ""عينك""
    },
    {
        ""success"": true,
        ""hasError"": false,
        ""validations"": [],
        ""vasilehBinayiID"": 3,
        ""sharh"": ""لنز""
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
        ""vasilehBinayiID"": 1,
        ""sharh"": ""بدون وسيله بينايي""
    },
    {
        ""success"": true,
        ""hasError"": false,
        ""validations"": [],
        ""vasilehBinayiID"": 2,
        ""sharh"": ""عينك""
    },
    {
        ""success"": true,
        ""hasError"": false,
        ""validations"": [],
        ""vasilehBinayiID"": 3,
        ""sharh"": ""لنز""
    }
]";
            }
            #endregion
        }
    }
}
