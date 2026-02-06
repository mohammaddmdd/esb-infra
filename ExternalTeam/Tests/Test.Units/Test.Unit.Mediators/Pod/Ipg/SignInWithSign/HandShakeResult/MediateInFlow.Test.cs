using FluentAssertions;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Pod.Ipg.SignInWithSign.HandShakeResult.Builders.RequestModelBuilders;
using Test.Unit.Mediators.Pod.Ipg.SignInWithSign.HandShakeResult.Builders.RequestModelBuilders.ExceptionProperties;
using Test.Unit.Mediators.Pod.Ipg.SignInWithSign.HandShakeResult.Builders.ResultModelBuilders;
using Test.Unit.Mediators.Pod.Ipg.SignInWithSign.HandShakeResult.Builders.ResultModelBuilders.ResultHandShakeModels;
using Test.Unit.Mediators.Pod.Ipg.SignInWithSign.HandShakeResult.Shared;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Pod.Ipg.SignInWithSign.HandShakeResult
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.PodIpg.HandShake.Result.Mediator>
    {
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            DispatcherMessage.SetExtraValue($"{ConstVariables.PrefixResponse}-{ConstVariables.HandShakeMediatorName}", ResultHandShakeModelBuilder.ValidResultHandShake.ToJson());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var extraData = DispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixRequest}-{ConstVariables.SignInWithSignMediatorName}");
            var expected = extraData.JsonDeserialize<OutputRequest>();

            var actual = inputTest.RequestBody.JsonDeserialize<OutputRequest>();
            actual.KeyId = ResultHandShakeModelBuilder.ValidResultHandShake.ResultData.KeyId;

            Assert.True(DispatcherMessage.IsPreMediationStep);
            actual.Should().BeEquivalentTo(expected);
        }

        [Theory]
        [MemberData(nameof(ResponseType.InvalidModel), MemberType = typeof(ResponseType))]
        public async Task MediateInFlow_GenerateInvalidResponseType_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(Identity.InvalidModel), MemberType = typeof(Identity))]
        public async Task MediateInFlow_GenerateInvalidIdentity_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(ResultHandShakeModelBuilder.UnSuccessResultHandShake), MemberType = typeof(ResultHandShakeModelBuilder))]
        public async Task MediateInFlow_GenerateUnSuccessResultHandShake_UnSuccessResponse(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(BaseRequestModelBuilder.ValidModel.ToJson());
            DispatcherMessage.SetExtraValue($"{ConstVariables.PrefixResponse}-{ConstVariables.HandShakeMediatorName}", inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultHandShake>>(DispatcherMessage.EndPointResponse);

            Assert.False(actual.IsSuccess);
            Assert.Contains(actual.RsCode, inputTest.RsCode);
        }

        [Theory]
        [MemberData(nameof(ResultHandShakeModelBuilder.InvalidResultHandShake), MemberType = typeof(ResultHandShakeModelBuilder))]
        public async Task MediateInFlow_GenerateInvalidResultHandShake_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(BaseRequestModelBuilder.ValidModel.ToJson());
                DispatcherMessage.SetExtraValue($"{ConstVariables.PrefixResponse}-{ConstVariables.HandShakeMediatorName}", inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);

                Assert.False(actual.IsSuccess);
                Assert.Contains(actual.RsCode, inputTest.RsCode);
            }
        }
    }
}