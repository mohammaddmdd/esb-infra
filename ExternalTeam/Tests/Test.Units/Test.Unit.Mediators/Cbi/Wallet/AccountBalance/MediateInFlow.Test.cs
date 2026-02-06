using Xunit;
using System;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Test.Unit.Mediators.Cbi.Wallet.AccountBalance.Shared;
using Test.Unit.Mediators.Cbi.Wallet.AccountBalance.Models;
using Test.Unit.Mediators.Cbi.Wallet.AccountBalance.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.Wallet.AccountBalance.Builders.RequestModelBuilder.Properties;

namespace Test.Unit.Mediators.Cbi.Wallet.AccountBalance
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.Wallet.AccountBalance.Mediator>
    {
        public MediateInFlowTest()
        {
            DispatcherMessage.ApiOptions.Add(WalletConst.WalletHostSignature, string.Empty);
            DispatcherMessage.ApiOptions.Add(WalletConst.WalletAcceptVersion, string.Empty);
            DispatcherMessage.ApiOptions.Add(WalletConst.WalletHostKey, WalletConst.HostKeyValue);
            DispatcherMessage.SetExtraValue(WalletConst.TokenWallet, RandomGenerator.StringMaker.Get());
            DispatcherMessage.MediatorNamespaces[0] = WalletConst.MediatorName;
        }

        [Theory]
        [MemberData(nameof(HostKeyInputModels.InvalidModels), MemberType = typeof(HostKeyInputModels))]
        public async Task MediateInFlow_GenerateInvalidHostKey_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<EsbStandardUnsuccessResponse>();
                var expected = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(AccountNoInput.InvalidModels), MemberType = typeof(AccountNoInput))]
        public async Task MediateInFlow_GenerateInvalidAccountNo_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<EsbStandardUnsuccessResponse>();
                var expected = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Fact]
        public async Task MediateInFlow_CoreResponseIsNull_ThrowsException()
        {
            try
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<EsbStandardUnsuccessResponse>();
                Assert.False(actual.IsSuccess);
                Assert.Equal(WalletConst.JsonContentType, DispatcherMessage.ContentType);
            }
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateValidModel_SuccessInflow(InputTest inputTest)
        {
            DispatcherMessage.SetExtraValue(WalletConst.TokenWallet, RandomGenerator.StringMaker.Get());
            var input = $@"";
            if (!string.IsNullOrWhiteSpace(input))
                inputTest.RequestBody = input;
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            var inputRequest = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(WalletConst.JsonContentType, DispatcherMessage.ContentType);
            //Assert.Empty(DispatcherMessage.SecondaryBodyBytes);
            Assert.NotEmpty(DispatcherMessage.RequestHeaders[WalletConst.Authorization]);
            //Assert.NotEmpty(DispatcherMessage.RequestHeaders[WalletConst.ContentType]);
            Assert.NotEmpty(DispatcherMessage.RequestHeaders[WalletConst.HostSignature]);
            Assert.NotEmpty(DispatcherMessage.RequestHeaders[WalletConst.HostKey]);
            Assert.Equal(HttpMethodType.Get, DispatcherMessage.HttpMethod);
            //Assert.Equal(WalletConst.TextContentType, DispatcherMessage.ContentType);

            var actualQueryStrings = DispatcherMessage.EndPointModel.QueryStrings;
            var expectedQueryStrings = OutputRequestTest.Create(inputRequest);
            //var compareResult = ObjectComparer.Compare(actualQueryStrings, expectedQueryStrings);
            //Assert.Empty(compareResult);
        }
    }
}
