using Xunit;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using System.Linq;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using FluentAssertions;
using Test.Unit.Mediators.Pasargad.Regulatory.ShahkarPlus.Builders.ResponseModels;

namespace Test.Unit.Mediators.Pasargad.Regulatory.ShahkarPlus
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.ShahkarPlus.Mediator>
    {
        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.SuccessResponse), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_ShahkarSuccessResponseModel_SuccessResult(InputTest inputTest)
        {
            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            else
                DispatcherMessage.EndPointResponse = strResponse;


            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("result: OK", DispatcherMessage.EndPointResponse.Replace("\"", ""));
            Assert.Contains("response: 200", DispatcherMessage.EndPointResponse.Replace("\"", ""));
            Assert.NotNull(DispatcherMessage.GetExtraValue<string>("ShahkarResponse"));
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.FailedResponse), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_ShahkarFailedResponseModel_FailedResult(InputTest inputTest)
        {
            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            else
                DispatcherMessage.EndPointResponse = strResponse;


            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("result: InvalidField", DispatcherMessage.EndPointResponse.Replace("\"", ""));
            Assert.Contains("response: 311", DispatcherMessage.EndPointResponse.Replace("\"", ""));
            Assert.NotNull(DispatcherMessage.GetExtraValue<string>("ShahkarResponse"));
        }
    }
}
