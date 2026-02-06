using Mediator.In.Insurance.InsuranceServicesLogin.Models;
using Newtonsoft.Json;
using System.Net;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Insurance.Login.InsuranceServicesLogin
{
    public class FlowTest
    {

        public class OutflowTest : MediatorInitializer<Mediator.In.Insurance.InsuranceServicesLogin.Mediator>
        {

            [Fact]
            public async Task Mediator_WhenDataIsValid_RerurnSuccess()
            {
                DispatcherMessage.ResponseCookies = new System.Collections.Generic.List<Cookie>();
                DispatcherMessage.ResponseCookies.Add(new Cookie() { Value = "test" });
                DispatcherMessage.ApiOptions.Add("InsuranceSessionIdExpireDate", "90");
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                    Assert.NotNull(DispatcherMessage.ResponseCookies);
               
            }

            [Fact]
            public async Task Mediator_WhenDataIsInvalid_ReturnUnsuccess()
            {
                DispatcherMessage.StatusCode = HttpStatusCode.Unauthorized;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.Equal(0, result.RsCode);
                Assert.False(result.IsSuccess);
            }

        }
    }
}
