using Xunit;
using System;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using ServiceBus.ApiGateway.Core.Business.Options;
using Test.Unit.Mediators.Pod.PodAccountBalance.Builders.RequestModelBuilders;
using Test.Unit.Mediators.Pod.PodAccountBalance.Builders.RequestModelBuilders.Properties;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Pod.PodAccountBalance
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.Pod.PodAccountBalance.Mediator>
    {
        [Theory]
        [MemberData(nameof(UserId.InvalidModel), MemberType = typeof(UserId))]
        public async Task MediateInFlow_GenerateInvalidUserId_ThrowsException(InputTest inputTest)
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
            }
        }

        [Theory]
        [MemberData(nameof(Wallet.InvalidModel), MemberType = typeof(Wallet))]
        public async Task MediateInFlow_GenerateInvalidWallet_ThrowsException(InputTest inputTest)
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
            }
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.StaticValues["TokenIssuer"] = RandomGenerator.StringMaker.GetNumeric(1);
            DispatcherMessage.ApiOptions["PodToken"] = SystemSettings.RequestManagerOptions.MediatorOptions["PodToken"];
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotNull(DispatcherMessage.EndPointModel.QueryStrings);
            Assert.Null(DispatcherMessage.SecondaryBodyBytes);
            Assert.Contains("_token_", DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains("_token_issuer_", DispatcherMessage.RequestHeaders.Keys);
            Assert.Equal("text/plain", DispatcherMessage.ContentType);
        }

    }
}

