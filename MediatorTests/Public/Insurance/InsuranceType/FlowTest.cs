using Mediator.In.Insurance.InsuranceType.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Newtonsoft.Json;
using System.Net;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Insurance.InsuranceType
{
    public class FlowTest
    {
        public class OutflowTest : MediatorInitializer<Mediator.In.Insurance.InsuranceType.Mediator>
        {

            [Fact]
            public async Task Mediator_WhenSuccessIsTrueInResponse_RerurnSuccess()
            {
                DispatcherMessage.ResponseCookies = new System.Collections.Generic.List<Cookie>();
                DispatcherMessage.EndPointResponse = GenerateSuccessResponse();
                DispatcherMessage.StatusCode = HttpStatusCode.OK;
                DispatcherMessage.ApiOptions.Add("InsuranceSessionIdExpireDate", "90");
                DispatcherMessage.ApiOptions.Add("InsuranceTypeResponseExpireTime", "2592000000");
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var cashResult = DispatcherMessage.ResponseCookies;

                Assert.NotNull(cashResult);
            }
            [Fact]
            public async Task Mediator_WhenSuccessIsFalseInResponse_ReturnUnsuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessResponse();
                DispatcherMessage.StatusCode = HttpStatusCode.OK;
                DispatcherMessage.ApiOptions.Add("InsuranceSessionIdExpireDate", "90");
                DispatcherMessage.ApiOptions.Add("InsuranceTypeResponseExpireTime", "2592000000");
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
                                 ""anvaBimehID"": 1,
                                 ""noeBimeh"": ""ماشين‌آلات پيمانكاري"",
                                 ""code"": ""bimehmaashinaalaattajhizat""
                             },
                             {
                                 ""success"": true,
                                 ""hasError"": false,
                                 ""validations"": [],
                                 ""anvaBimehID"": 3,
                                 ""noeBimeh"": ""تجهيزات الكترونيكي"",
                                 ""code"": ""bimehtajhizatelectronici""
                             }]";
            }
            private string GenerateUnSuccessResponse()
            {
                return @"[
                             {
                                 ""success"": true,
                                 ""hasError"": false,
                                 ""validations"": [],
                                 ""anvaBimehID"": 7,
                                 ""noeBimeh"": ""عمر و حوادث اسب"",
                                 ""code"": ""bimehasb""
                             },
                             {
                                 ""success"": false,
                                 ""hasError"": false,
                                 ""validations"": [],
                                 ""anvaBimehID"": 8,
                                 ""noeBimeh"": ""بيمه نامه هواپيما"",
                                 ""code"": ""bimehhavapeyma""
                             }]";
            }
            #endregion
        }
    }
}
