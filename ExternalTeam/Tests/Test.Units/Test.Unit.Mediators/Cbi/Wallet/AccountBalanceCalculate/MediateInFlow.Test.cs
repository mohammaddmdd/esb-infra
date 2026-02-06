using Xunit;
using System;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Generators;
using Mediator.Ex.Wallet.AccountBalance.Calculate.Models;
using Test.Unit.Mediators.Cbi.Wallet.AccountBalanceCalculate.Shared;
using Test.Unit.Mediators.Cbi.Wallet.AccountBalanceCalculate.Models;
using Test.Unit.Mediators.Cbi.Wallet.AccountBalanceCalculate.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.Wallet.AccountBalanceCalculate.Builders.ResponseModelBuilder;

namespace Test.Unit.Mediators.Cbi.Wallet.AccountBalanceCalculate
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.Wallet.AccountBalance.Calculate.Mediator>
    {
        public MediateInFlow()
        {
            DispatcherMessage.ApiOptions.Add(WalletConst.HostKey, WalletConst.ValidHostKeys);
        }

        [Fact]
        public async Task MediateInFlow_GenerateInvalidData_ThrowsException()
        {
            try
            {
                var response = $@"{RandomGenerator.StringMaker.Get()}";
                DispatcherMessage.SetExtraValue(WalletConst.CustomerDetails, response);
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

        [Fact]
        public async Task MediateInFlow_CoreResponseIsUnSuccess_ThrowsException()
        {
            try
            {
                var response = new CoreInputRequest { IsSuccess = false };
                DispatcherMessage.SetExtraValue(WalletConst.CustomerDetails, response);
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
        public async Task MediateInFlow_GenerateSuccessResult_Success(InputTest inputTest)
        {
            var response = BaseResponseModelBuilder.SuccessResult();
            DispatcherMessage.SetExtraValue(WalletConst.CustomerDetails, response.ToJson());
            var input = $@"";
            if (!string.IsNullOrWhiteSpace(input))
                inputTest.RequestBody = input;
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(WalletConst.JsonContentType, DispatcherMessage.ContentType);
            Assert.True(DispatcherMessage.IsPreMediationStep);
            Assert.NotEmpty(DispatcherMessage.BodyBytes);

            var actualBodyBytes = DispatcherMessage.GetExtraValue<string>($"{WalletConst.Request}-{WalletConst.WalletAuthenticateTrust}").JsonDeserialize<AuthenticationOutputRequest>();
            var cellPhoneNumber = response.ResultData.CellPhoneNumber;

            var inputRequest = DispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestTest>();
            var expectedBodyBytes = AuthenticationOutputRequestTest.Create(inputRequest, cellPhoneNumber);
            var compareResult = ObjectComparer.Compare(actualBodyBytes, expectedBodyBytes);
            Assert.Empty(compareResult);
        }

    }
}
