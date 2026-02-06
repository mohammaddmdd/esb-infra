using Xunit;
using System;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Mediator.Ex.PodIpg.AccessTokenByRefreshToken.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Test.Unit.Mediators.Pod.Ipg.AccessTokenByRefreshToken.Builders.RequestModelBuilder;

namespace Test.Unit.Mediators.Pod.Ipg.AccessTokenByRefreshToken
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.PodIpg.AccessTokenByRefreshToken.Mediator>
    {
        [Theory]
        [MemberData(nameof(RefreshToken.InvalidModel), MemberType = typeof(RefreshToken))]
        public async Task MediateInFlow_GenerateInvalidKeyId_ThrowsException(InputTest inputTest)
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
            AddApiOptions(DispatcherMessage);

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            JsonConvert.DeserializeObject<InputRequest>(inputTest.RequestBody);

            Assert.Null(DispatcherMessage.SecondaryBodyBytes);
            Assert.NotNull(DispatcherMessage.UrlEncodeParams);
            Assert.Equal("application/x-www-form-urlencoded", DispatcherMessage.ContentType);
        }

        #region Private Method

        private void AddApiOptions(DispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.ApiOptions.Add("PodIpgToken", SystemSettings.RequestManagerOptions.MediatorOptions["PodIpgToken"]);
            dispatcherMessage.ApiOptions.Add("PodIpgClientId", SystemSettings.RequestManagerOptions.MediatorOptions["PodIpgClientId"]);
            dispatcherMessage.ApiOptions.Add("PodIPgClientSecret", SystemSettings.RequestManagerOptions.MediatorOptions["PodIPgClientSecret"]);

            dispatcherMessage.StaticValues.Add("PodIpgTokenIssuer", "1");
            dispatcherMessage.StaticValues.Add("PodIpgProductId", "211719");
            dispatcherMessage.StaticValues.Add("PodIpgGrantType", "refresh_token");
        }

        #endregion
    }
}
