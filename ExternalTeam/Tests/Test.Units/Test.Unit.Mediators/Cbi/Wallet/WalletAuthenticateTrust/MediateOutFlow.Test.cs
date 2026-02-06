using System;
using Xunit;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Wallet.WalletAuthenticateTrust.Shared;
using Test.Unit.Mediators.Cbi.Wallet.WalletAuthenticateTrust.Mocks;
using Test.Unit.Shared.Resources;
using System.Net;
using Test.Unit.Mediators.Cbi.Wallet.WalletAuthenticateTrust.Helpers;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Cbi.Wallet.WalletAuthenticateTrust
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Ex.Wallet.WalletAuthenticateTrust.Mediator>
    {
        [Fact]
        public async Task MediateOutFlow_FailedResponseStatus_ThrowsException()
        {
            try
            {
                DispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
                DispatcherMessage.IsSuccessStatusCode = false;

                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                var message = await RequestManager.GetResultMessageByRsCode(RsCodeResource.InvalidServerResponse.ToSafeInt());
                Assert.False(actual.IsSuccess);
                Assert.Equal(message.RsCode, actual.RsCode);
                Assert.Equal(message.FaMessage, actual.Message);
            }
        }

        [Fact]
        public async Task MediateOutFlow_ResponseIsNull_ThrowsException()
        {
            try
            {
                DispatcherMessage.EndPointResponse = null;
                DispatcherMessage.StatusCode = HttpStatusCode.OK;
                DispatcherMessage.IsSuccessStatusCode = true;

                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                var message = await RequestManager.GetResultMessageByRsCode(RsCodeResource.InvalidServerResponse.ToSafeInt());
                Assert.False(actual.IsSuccess);
                Assert.Equal(message.RsCode, actual.RsCode);
                Assert.Equal(message.FaMessage, actual.Message);
            }
        }

        //[Fact]
        //public async Task MediateOutFlow_SuccessResponseModel_SuccessResult()
        //{
        //    ApiOptionsProvider();
        //    RequestManager = new MockRequestManagerWalletAT();

        //    var expectedToken = RandomGenerator.StringMaker.Get(64);
        //    DispatcherMessage.EndPointResponse = expectedToken;

        //    DispatcherMessage.StatusCode = HttpStatusCode.OK;
        //    DispatcherMessage.IsSuccessStatusCode = false;

        //    var expectedRedisKey = RandomGenerator.StringMaker.Get();
        //    DispatcherMessage.SetExtraValue(WalletATTestConst.RedisTokenKeyExtraName, expectedRedisKey);
        //    DispatcherMessage.SetExtraValue(WalletATTestConst.RedisTokenKeyExtraName, RandomGenerator.StringMaker.Get(64));
        //    await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

        //    var actualToken = DispatcherMessage.GetExtraValue<string>(WalletATTestConst.TokenWalletName);
           
        //    Assert.NotEmpty(actualToken);
        //    Assert.Equal(expectedToken, actualToken);
        //}

        #region Private methods
        private void ApiOptionsProvider()
        {
            ApiOptionHelper.AddOptions(DispatcherMessage, new Dictionary<string, string>
            {
                { WalletATTestConst.TokenWalletExpireTimeConfig, WalletATTestConst.TokenWalletExpireTimeConfigValue },
            });
        }
        #endregion

    }
}
