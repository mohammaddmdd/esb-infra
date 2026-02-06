using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.ModernBanking.AddAgents.Builders.RequestModelBuilder;
using Test.Unit.Mediators.ModernBanking.AddAgents.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.ModernBanking.AddAgents.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.ModernBanking.AddAgents
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.In.ModernBanking.AddAgents.Mediator>
    {
        [Theory]
        [MemberData(nameof(AgentNationalCodes.InFlowInvalidData), MemberType = typeof(AgentNationalCodes))]
        public async Task MediateInFlow_InvalidAgentNationalCodes_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                DispatcherMessage.RequestHeaders.Add(Consts.InputTokenName, new[] { RandomGenerator.StringMaker.GetBase64String() });
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception exception)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(exception, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                {
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                }
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_EmptyAccessToken_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception exception)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(exception, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.Equal(actual.ErrorList.Select(e => e.Code).FirstOrDefault(), RsCodeResource.NoValueHasBeenSentForTheMandatoryInputParameter.ToSafeInt());
            }

        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidData_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            DispatcherMessage.RequestHeaders.Add(Consts.InputTokenName, new[] { RandomGenerator.StringMaker.GetBase64String() });
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(Consts.ContentType, DispatcherMessage.ContentType);
            Assert.Equal(HttpMethodType.Post, DispatcherMessage.HttpMethod);

            Assert.NotEmpty(DispatcherMessage.SecondaryBodyBytes);
            var actual = Encoding.Default.GetString(DispatcherMessage.SecondaryBodyBytes).ToJobject();
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("AgentNationalCodes"), actual.GetJsonPropValue("agentNationalCodes"));
        }
    }
}
