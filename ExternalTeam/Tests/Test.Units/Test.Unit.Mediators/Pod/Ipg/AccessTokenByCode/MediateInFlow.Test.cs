using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using ServiceBus.ApiGateway.Core.Business.Options;
using Test.Unit.Mediators.Pod.Ipg.AccessTokenByCode.Builders.RequestModelBuilder;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Pod.Ipg.AccessTokenByCode
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.PodIpg.AccessTokenByCode.Mediator>
    {

        [Theory]
        [MemberData(nameof(Code.InvalidModel), MemberType = typeof(Code))]
        public async Task MediateInFlow_GenerateInvalidDeviceUid_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }
       
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.StaticValues["PodIpgProductId"] = RandomGenerator.StringMaker.GetNumeric(5);
            DispatcherMessage.StaticValues["PodIpgGrantType"] = RandomGenerator.StringMaker.GetNumeric(5);
            DispatcherMessage.StaticValues["PodIpgTokenIssuer"] = "1";
            DispatcherMessage.ApiOptions["PodIpgClientId"] = SystemSettings.RequestManagerOptions.MediatorOptions["PodIpgClientId"];
            DispatcherMessage.ApiOptions["PodIPgClientSecret"] = SystemSettings.RequestManagerOptions.MediatorOptions["PodIPgClientSecret"];
            DispatcherMessage.ApiOptions["PodIpgToken"] = SystemSettings.RequestManagerOptions.MediatorOptions["PodIpgToken"];

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Null(DispatcherMessage.SecondaryBodyBytes);
            Assert.NotNull(DispatcherMessage.UrlEncodeParams);
            Assert.Contains("_token_", DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains("_token_issuer_", DispatcherMessage.RequestHeaders.Keys);
            Assert.Equal("application/x-www-form-urlencoded", DispatcherMessage.ContentType);
        }
    }
}
