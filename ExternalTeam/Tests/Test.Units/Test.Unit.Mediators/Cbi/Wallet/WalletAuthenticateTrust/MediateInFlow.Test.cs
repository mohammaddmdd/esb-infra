using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Xunit;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.Cbi.Wallet.WalletAuthenticateTrust.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.Wallet.WalletAuthenticateTrust.Helpers;
using Test.Unit.Mediators.Cbi.Wallet.WalletAuthenticateTrust.Models;
using Test.Unit.Mediators.Cbi.Wallet.WalletAuthenticateTrust.Shared;
using Test.Unit.Mediators.Cbi.Wallet.WalletAuthenticateTrust.Builders.RequestModelBuilder.Properties;
using Mediator.Ex.Wallet.WalletAuthenticateTrust.Models;
using Test.Unit.Shared.Helpers;
using Test.Unit.Mediators.Cbi.Wallet.WalletAuthenticateTrust.Mocks;

namespace Test.Unit.Mediators.Cbi.Wallet.WalletAuthenticateTrust
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.Wallet.WalletAuthenticateTrust.Mediator>
    {

        #region InvalidTheories
        [Theory, MemberData(nameof(HostKey.InvalidTheories), MemberType = typeof(HostKey))]
        public async Task MediateInFlow_GenerateInvalidHostKey_ThrowsException(InputTest inputTest) => await ExecuteInvalidTheory(inputTest);

        [Theory, MemberData(nameof(MobileNo.InvalidTheories), MemberType = typeof(MobileNo))]
        public async Task MediateInFlow_GenerateInvalidMobileNo_ThrowsException(InputTest inputTest) => await ExecuteInvalidTheory(inputTest);

        [Theory, MemberData(nameof(NationalCode.InvalidTheories), MemberType = typeof(NationalCode))]
        public async Task MediateInFlow_GenerateInvalidNationalCode_ThrowsException(InputTest inputTest) => await ExecuteInvalidTheory(inputTest);
        #endregion

        #region ValidTheories
        [Theory, MemberData(nameof(BaseRequestModelBuilder.SuccessTheory), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulRequest_Successfull(InputTest inputTest)
        {
            RequestManager = new MockRequestManagerWalletAT();
            ApiOptionsProvider();
            GenerateHeaders();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
            Assert.Equal(WalletATTestConst.ApplicationJson, DispatcherMessage.ContentType);
            Assert.NotNull(DispatcherMessage.RequestHeaders.FirstOrDefault(h => h.Key == WalletATTestConst.HostSignatureName).Value.First());
            Assert.NotNull(DispatcherMessage.RequestHeaders.FirstOrDefault(h => h.Key == WalletATTestConst.HostKeyName).Value.First());

            var expected = OutputRequestTest.Set(inputTest.RequestBody.JsonDeserialize<InputRequestTest>());
            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<OutputRequest>();
            var compareResult = ObjectComparer.Compare(actual, expected);
            Assert.Empty(compareResult);
        }

        //[Theory, MemberData(nameof(BaseRequestModelBuilder.CacheFoundSuccessTheory), MemberType = typeof(BaseRequestModelBuilder))]
        //public async Task MediateInFlow_SuccessfulRequest_CacheFoundSuccessfull(InputTest inputTest)
        //{
        //    RequestManager = new MockRequestManagerWalletAT();
        //    ApiOptionsProvider();
        //    GenerateHeaders();

        //    DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
        //    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
        //    Assert.NotNull(DispatcherMessage.RequestHeaders.FirstOrDefault(h => h.Key == WalletATTestConst.HostSignatureName).Value.First());
        //    Assert.NotNull(DispatcherMessage.RequestHeaders.FirstOrDefault(h => h.Key == WalletATTestConst.HostKeyName).Value.First());
        //    var token = DispatcherMessage.GetExtraValue<string>(WalletATTestConst.TokenWalletName);
        //    Assert.NotNull(token);
        //}

        #endregion

        #region PrivateMethods
        private async Task ExecuteInvalidTheory(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);

                Assert.Equal(WalletATTestConst.ApplicationJson, DispatcherMessage.ContentType);
                Assert.False(actual.IsSuccess);
                foreach (var code in inputTest.RsCode)
                {
                    Assert.Contains(code, actual.ErrorList.Select(e => e.Code));
                }
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);

                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                Assert.Contains(errorPath, actual.ErrorList.Select(e => e.ParamPath));
            }
        }
        private void ApiOptionsProvider()
        {
            ApiOptionHelper.AddOptions(DispatcherMessage, new Dictionary<string, string>
            {
                { WalletATTestConst.HostKeyConfig, WalletATTestConst.HostKeyConfigValue },
                { WalletATTestConst.HostSignatureConfig, WalletATTestConst.HostSignatureConfigValue },
                { WalletATTestConst.TokenWalletExpireTimeConfig, WalletATTestConst.TokenWalletExpireTimeConfigValue },
                { WalletATTestConst.AcceptVersionConfig, WalletATTestConst.AcceptVersionConfigValue },
            });
        }
        private void GenerateHeaders()
        {
            var headers = new Dictionary<string,string>()
            {
                { WalletATTestConst.HostSignatureName,WalletATTestConst.HostSignatureConfigValue }
            };
            HeaderHelper.AddHeaders(DispatcherMessage,headers);
        }
        #endregion
    }
}
