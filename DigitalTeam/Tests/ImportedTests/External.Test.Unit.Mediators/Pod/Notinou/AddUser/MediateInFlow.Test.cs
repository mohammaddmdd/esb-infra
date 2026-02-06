using ServiceBus.ApiGateway.Core.Business.Options;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Pod.Notinou.AddUser.Builders.RequestModelBuilder.Properties;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.Pod.Notinou.AddUser.Builders.RequestModelBuilder;
using Xunit;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Test.Unit.Mediators.Pod.Notinou.AddUser
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.Pod.AddUser.Mediator>
    {
        [Theory]
        [MemberData(nameof(PreferredUsername.InvalidModel), MemberType = typeof(PreferredUsername))]
        public async Task MediateInFlow_GenerateInvalidPreferredUsername_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(PhoneNumber.InvalidModel), MemberType = typeof(PhoneNumber))]
        public async Task MediateInFlow_GenerateInvalidPhoneNumber_ThrowsException(InputTest inputTest)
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

            Assert.Null(DispatcherMessage.SecondaryBodyBytes);
            Assert.NotNull(DispatcherMessage.UrlEncodeParams);
            Assert.Equal("application/x-www-form-urlencoded", DispatcherMessage.ContentType);
            Assert.Contains("_token_", DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains("_token_issuer_", DispatcherMessage.RequestHeaders.Keys);
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("Authorization"));
        }
        #region PRIVATE METHODS
        private void AddApiOptions(DispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.ApiOptions.Add("EsbPodClientId", SystemSettings.RequestManagerOptions.MediatorOptions["EsbPodClientId"]);
            dispatcherMessage.ApiOptions.Add("EsbPodClientSecret", SystemSettings.RequestManagerOptions.MediatorOptions["EsbPodClientSecret"]);
            DispatcherMessage.ApiOptions.Add("PodToken", SystemSettings.RequestManagerOptions.MediatorOptions["PodToken"]);
            DispatcherMessage.StaticValues["_PodTokenIssuer"] = "1";
        }
        #endregion
    }
}