using System;
using System.Threading.Tasks;
using Test.Unit.Mediators.Cbi.Mana.CardEnrollment.Builders.RequestModelBuilder.Properties;
using Test.Unit.Shared.Models;
using Xunit;
using Test.Unit.Mediators.Cbi.Mana.CardEnrollment.Builders.RequestModelBuilder;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Mana.CardEnrollment.Models;
using System.Linq;
using Mediator.Ex.Mana.CardEnrollment.Models;
using Test.Unit.Shared.Helpers;
using System.Text;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Mana.CardEnrollment.Helpers;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Cbi.Mana.CardEnrollment
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.Mana.CardEnrollment.Mediator>
    {        
        [Theory]
        [MemberData(nameof(TraceInputModels.InFlowInvalidData), MemberType = typeof(TraceInputModels))]
        public async Task MediateInFlow_GenerateInvalidName_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(PanInputModels.InFlowInvalidData), MemberType = typeof(PanInputModels))]
        public async Task MediateInFlow_GenerateInvalidPan_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(FirstNameInputModels.InFlowInvalidData), MemberType = typeof(FirstNameInputModels))]
        public async Task MediateInFlow_GenerateInvalidFirstName_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(LastNameInputModels.InFlowInvalidData), MemberType = typeof(LastNameInputModels))]
        public async Task MediateInFlow_GenerateInvalidLastName_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(PersonTypeInputModels.InFlowInvalidData), MemberType = typeof(PersonTypeInputModels))]
        public async Task MediateInFlow_GenerateInvalidPersonType_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(CodeInputModels.InFlowInvalidData), MemberType = typeof(CodeInputModels))]
        public async Task MediateInFlow_GenerateInvalidCode_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(MobileNumberInputModels.InFlowInvalidData), MemberType = typeof(MobileNumberInputModels))]
        public async Task MediateInFlow_GenerateInvalidMobileNumber_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(IbanInputModels.InFlowInvalidData), MemberType = typeof(IbanInputModels))]
        public async Task MediateInFlow_GenerateInvalidIban_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(AccountsInputModels.InFlowInvalidData), MemberType = typeof(AccountsInputModels))]
        public async Task MediateInFlow_GenerateInvalidAccounts_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);
       
        #region SuccessTests

        [Theory, MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulRequest_Successfull(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            FillOptionsData();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
            Assert.Equal("application/json", DispatcherMessage.ContentType);

            var auth = $"{DispatcherMessage.ApiOptions["Ex-Mana-Username"]}:{DispatcherMessage.ApiOptions["Ex-Mana-Password"]}";
            string expectedAuthBasic = $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}";

            Assert.Contains(DispatcherMessage.RequestHeaders, a => a.Key == "Authorization");
            Assert.Equal(expectedAuthBasic, DispatcherMessage.RequestHeaders.GetValueOrDefault("Authorization").First());
            Assert.Equal(DispatcherMessage.ApiOptions["Ex-Mana-HostName"], DispatcherMessage.RequestHeaders.GetValueOrDefault("host").First());
            Assert.Equal("application/json", DispatcherMessage.RequestHeaders.GetValueOrDefault("Accept").First());
            var panObj = CardInfoOutputRequestTest.Set(inputTest.RequestBody.JsonDeserialize<InputRequestTest>().Pan);
            var expectedOutputRequest = OutputRequestTest.Set(inputTest.RequestBody.JsonDeserialize<InputRequestTest>(), DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<OutputRequestTest>().EncCardnfo);

            var expectedSignHeaders = SignatureHelper.SetHarimSignature(DispatcherMessage, expectedOutputRequest.ToJson().ConvertToBytes(), DispatcherMessage.ApiOptions["Ex-Mana-AcquirerPrivateKey"], Logger, exceptionHeaders: new[] { "ClientIP", "Accept-Version", "Signature", "SignedHeaders" });
            Assert.Equal(expectedSignHeaders.GetValueOrDefault("Signature").First(), DispatcherMessage.RequestHeaders.GetValueOrDefault("Signature").First());
            Assert.Equal(expectedSignHeaders.GetValueOrDefault("SignedHeaders").First(), DispatcherMessage.RequestHeaders.GetValueOrDefault("SignedHeaders").First());

            var actualOutputRequest = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<OutputRequest>();
            var compareResult = ObjectComparer.Compare(actualOutputRequest, expectedOutputRequest);

            Assert.Empty(compareResult);

            var expectedDecryptedPanObj = EncryptionHelper.DecryptAes(DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<OutputRequestTest>().EncCardnfo, DispatcherMessage.ApiOptions["Ex-Mana-AcquirerPrivateKeyPem"], Logger);

            Assert.Equal(panObj.ToJson(), expectedDecryptedPanObj);
        }

        #endregion
        internal async Task GenerateInvalidTest(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                FillOptionsData();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV08.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<EsbStandardUnsuccessResponseWithValue>();
                var expected = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                foreach (var path in inputTest.ExtraData)
                {
                    if (!string.IsNullOrEmpty(path.ToString()))
                        Assert.Contains(path.ToString(), actual.ErrorList.Select(x => x.ParamPath));
                }
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        #region PrivateMethods       

        private void FillOptionsData()
        {
            DispatcherMessage.ApiOptions["Ex-Mana-AcquirerPrivateKey"] = "<RSAKeyValue><Modulus>fTWZNtSZiKz1pJRtRg5Talk2Pcxp9FmGMviOtsvKCqrgA3Ndy2TEoWWpPKThwAzvClAus9uxSlEZDQg0TCzu8gi5MnclKXJVmOPSfRLZaAev0rQhUpDGsUK6QLAemYsx3UIZWldCqzhyC2+C3PfRuLpvCc6Gkd8NXwPZi3gLPIk=</Modulus><Exponent>AQAB</Exponent><P>2ooPw++PLN2ailcdvoHLQ/pLtZfhlZs0hfpqDE9yGsSVvQXtoPdURYqkr8zZuS+e4FKxEdJ93GcheGeV+6Xp/w==</P><Q>kqwIvfqT/kl3iXXMESA81XJZQHCh9ba0UYBciBLOWHEerZPs7UVlgpCSNmvaj2hj1YXTz8hOVG46y3JVmE6Jdw==</Q><DP>bBFJqoKUMoODIFXkB4j3ky36slng27JcTsR+HIhMzJ/ZzBdaYvbrXVgqCCUspT6/Of6qQT3tr0fwbTIMINzy0Q==</DP><DQ>Tsn1RECIIXBLs17BCW4c37g2c6RNjFXiFWnzyvD3QZE6npm5C1hdCD8rG+riFGlKP9hNCPAcC8TO9pzrmA6QTw==</DQ><InverseQ>olTDvtC9Wj/EgAyIhN8JH5c77GVWSMcT0gPbso4x07YF+KJh4sVayFnUBcJ8Cxqy9jWTCm96/Umm8M4+c/3RfQ==</InverseQ><D>Exd+Ij8ungmJdyvusZTzoS6zN58YtNqFvPXrhPHz/8ZoW/5WWfImjVmcAZQ+m/Mc69yoEmK4WNWe1T7gApGDaYq85dNfyahG7uV/RCImqmkBM1NeIwr48KpxxmO+R3OBzpR1a32ye0se4k+A0E1PpnJypRgfJ0hWYAz4pF+6HbU=</D></RSAKeyValue>";
            DispatcherMessage.ApiOptions["Ex-Mana-AcquirerPublicKeyPem"] = "MIGeMA0GCSqGSIb3DQEBAQUAA4GMADCBiAKBgH01mTbUmYis9aSUbUYOU2pZNj3MafRZhjL4jrbLygqq4ANzXctkxKFlqTyk4cAM7wpQLrPbsUpRGQ0INEws7vIIuTJ3JSlyVZjj0n0S2WgHr9K0IVKQxrFCukCwHpmLMd1CGVpXQqs4cgtvgtz30bi6bwnOhpHfDV8D2Yt4CzyJAgMBAAE=";
            DispatcherMessage.ApiOptions["Ex-Mana-AcquirerPrivateKeyPem"] = "MIICWwIBAAKBgH01mTbUmYis9aSUbUYOU2pZNj3MafRZhjL4jrbLygqq4ANzXctkxKFlqTyk4cAM7wpQLrPbsUpRGQ0INEws7vIIuTJ3JSlyVZjj0n0S2WgHr9K0IVKQxrFCukCwHpmLMd1CGVpXQqs4cgtvgtz30bi6bwnOhpHfDV8D2Yt4CzyJAgMBAAECgYATF34iPy6eCYl3K+6xlPOhLrM3nxi02oW89euE8fP/xmhb/lZZ8iaNWZwBlD6b8xzr3KgSYrhY1Z7VPuACkYNpirzl01/JqEbu5X9EIiaqaQEzU14jCvjwqnHGY75Hc4HOlHVrfbJ7Sx7iT4DQTU+mcnKlGB8nSFZgDPikX7odtQJBANqKD8PvjyzdmopXHb6By0P6S7WX4ZWbNIX6agxPchrElb0F7aD3VEWKpK/M2bkvnuBSsRHSfdxnIXhnlful6f8CQQCSrAi9+pP+SXeJdcwRIDzVcllAcKH1trRRgFyIEs5YcR6tk+ztRWWCkJI2a9qPaGPVhdPPyE5UbjrLclWYTol3AkBsEUmqgpQyg4MgVeQHiPeTLfqyWeDbslxOxH4ciEzMn9nMF1pi9utdWCoIJSylPr85/qpBPe2vR/BtMgwg3PLRAkBOyfVEQIghcEuzXsEJbhzfuDZzpE2MVeIVafPK8PdBkTqembkLWF0IPysb6uIUaUo/2E0I8BwLxM72nOuYDpBPAkEAolTDvtC9Wj/EgAyIhN8JH5c77GVWSMcT0gPbso4x07YF+KJh4sVayFnUBcJ8Cxqy9jWTCm96/Umm8M4+c/3RfQ==";
            DispatcherMessage.ApiOptions["Ex-Mana-HostName"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["Ex-Mana-Username"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["Ex-Mana-Password"] = RandomGenerator.StringMaker.Get();
        }

        #endregion
    }
}
