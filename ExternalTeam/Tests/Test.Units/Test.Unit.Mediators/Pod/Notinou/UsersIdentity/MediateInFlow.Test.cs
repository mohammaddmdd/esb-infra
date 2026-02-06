using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Pod.Notinou.UsersIdentity.Builders.RequestModelBuilder;
using Mediator.Ex.Pod.UsersIdentity.Models;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using ServiceBus.ApiGateway.Core.Business.Options;

namespace Test.Unit.Mediators.Pod.Notinou.UsersIdentity
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.Pod.UsersIdentity.Mediator>
    {

        [Theory]
        [MemberData(nameof(IdentityType.InvalidModel), MemberType = typeof(IdentityType))]
        public async Task MediateInFlow_GenerateInvalidIdentityType_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(IdentityValue.InvalidModel), MemberType = typeof(IdentityValue))]
        public async Task MediateInFlow_GenerateInvalidIdentityValue_ThrowsException(InputTest inputTest)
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
            DispatcherMessage.ApiOptions["EsbPodClientId"] = SystemSettings.RequestManagerOptions.MediatorOptions["EsbPodClientId"];
            DispatcherMessage.ApiOptions["EsbPodClientSecret"] = SystemSettings.RequestManagerOptions.MediatorOptions["EsbPodClientSecret"];
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Null(DispatcherMessage.SecondaryBodyBytes);
            Assert.Contains("identityType", DispatcherMessage.EndPointModel.QueryStrings.Keys);           
            Assert.Contains("Authorization", DispatcherMessage.RequestHeaders.Keys);
        }
    }
}
