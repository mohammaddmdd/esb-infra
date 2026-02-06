using Xunit;
using System;
using System.Linq;
using System.Text;
using Test.Unit.Shared.Helpers;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Mediator.Ex.Mana.CardModify.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Test.Unit.Mediators.Cbi.Mana.CardModify.Models;
using Test.Unit.Mediators.Cbi.Mana.CardModify.Shares;
using Test.Unit.Mediators.Cbi.Mana.CardModify.Helpers;
using Test.Unit.Mediators.Cbi.Mana.CardModify.Models.SubModels;
using Test.Unit.Mediators.Cbi.Mana.CardModify.Builders.RequestModel;
using Test.Unit.Mediators.Cbi.Mana.CardModify.Builders.RequestModel.Properties;

namespace Test.Unit.Mediators.Cbi.Mana.CardModify
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.Mana.CardModify.Mediator>
    {
        public MediateInFlow()
        {
            GenerateApiOptions();
        }

        #region Invalid Inputs
        [Theory]
        [MemberData(nameof(TraceInput.InvalidData), MemberType = typeof(TraceInput))]
        public async Task MediateInFlow_GenerateInvalidTrace_ThrowsException(InputTest inputTest) => await GenerateUnsuccess(inputTest);

        [Theory]
        [MemberData(nameof(FirstNameInput.InvalidData), MemberType = typeof(FirstNameInput))]
        public async Task MediateInFlow_GenerateInvalidFirstName_ThrowsException(InputTest inputTest) => await GenerateUnsuccess(inputTest);

        [Theory]
        [MemberData(nameof(LastNameInput.InvalidData), MemberType = typeof(LastNameInput))]
        public async Task MediateInFlow_GenerateInvalidLastName_ThrowsException(InputTest inputTest) => await GenerateUnsuccess(inputTest);
        [Theory]
        [MemberData(nameof(PersonTypeInput.InvalidData), MemberType = typeof(PersonTypeInput))]
        public async Task MediateInFlow_GenerateInvalidPersonType_ThrowsException(InputTest inputTest) => await GenerateUnsuccess(inputTest);

        [Theory]
        [MemberData(nameof(CodeInput.InvalidData), MemberType = typeof(CodeInput))]
        public async Task MediateInFlow_GenerateInvalidCode_ThrowsException(InputTest inputTest) => await GenerateUnsuccess(inputTest);

        [Theory]
        [MemberData(nameof(PanInput.InvalidData), MemberType = typeof(PanInput))]
        public async Task MediateInFlow_GenerateInvalidPan_ThrowsException(InputTest inputTest) => await GenerateUnsuccess(inputTest);

        [Theory]
        [MemberData(nameof(MobileNumberInput.InvalidData), MemberType = typeof(MobileNumberInput))]
        public async Task MediateInFlow_GenerateInvalidMobileNumber_ThrowsException(InputTest inputTest) => await GenerateUnsuccess(inputTest);
        [Theory]
        [MemberData(nameof(IbanInput.InvalidData), MemberType = typeof(IbanInput))]
        public async Task MediateInFlow_GenerateInvalidIban_ThrowsException(InputTest inputTest) => await GenerateUnsuccess(inputTest);
        [Theory]
        [MemberData(nameof(AccountsInput.InvalidData), MemberType = typeof(AccountsInput))]
        public async Task MediateInFlow_GenerateInvalidAccounts_ThrowsException(InputTest inputTest) => await GenerateUnsuccess(inputTest);
        [Theory]
        [MemberData(nameof(StateInput.InvalidData), MemberType = typeof(StateInput))]
        public async Task MediateInFlow_GenerateInvalidState_ThrowsException(InputTest inputTest) => await GenerateUnsuccess(inputTest);
        #endregion

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessfulModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateValidModel_SuccessInflow(InputTest inputTest)
        {
            var input = $@"";
            if (!string.IsNullOrWhiteSpace(input))
                inputTest.RequestBody = input;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.SecondaryBodyBytes);
            Assert.Equal(HttpMethodType.Post, DispatcherMessage.HttpMethod);
            Assert.Equal(MediatorConstTest.JsonContentType, DispatcherMessage.ContentType);

            #region headers
            Assert.NotEmpty(DispatcherMessage.RequestHeaders.GetValueOrDefault(MediatorConstTest.Authorization).First());
            var auth = $"{DispatcherMessage.ApiOptions[MediatorConstTest.Username]}:{DispatcherMessage.ApiOptions[MediatorConstTest.Password]}";
            string expectedAuth = $"{MediatorConstTest.Basic} {Convert.ToBase64String(auth.ConvertToBytes())}";
            Assert.Equal(expectedAuth, DispatcherMessage.RequestHeaders.GetValueOrDefault(MediatorConstTest.Authorization).First());
            Assert.Equal(DispatcherMessage.ApiOptions[MediatorConstTest.HostName], DispatcherMessage.RequestHeaders.GetValueOrDefault(MediatorConstTest.Host).First());
            var expectedOutputRequest = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<OutputRequestTest>();
            var encCardInfo = expectedOutputRequest.EncCardnfo;
            var expectedInputTest = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
            var expectedOutputRequestIns = OutputRequestTest.Create(expectedInputTest, encCardInfo);
            var expectedSign = SignatureHelper.SetHarimSignature(DispatcherMessage, expectedOutputRequestIns.ToJson().ConvertToBytes(), DispatcherMessage.ApiOptions[MediatorConstTest.AcquirerPrivateKey], Logger, exceptionHeaders: new[] { MediatorConstTest.ClientIp, MediatorConstTest.AcceptVersion, MediatorConstTest.Signature, MediatorConstTest.SignedHeaders });
            Assert.Equal(expectedSign.GetValueOrDefault(MediatorConstTest.Signature).First(), DispatcherMessage.RequestHeaders.GetValueOrDefault(MediatorConstTest.Signature).First());
            Assert.Equal(expectedSign.GetValueOrDefault(MediatorConstTest.SignedHeaders).First(), DispatcherMessage.RequestHeaders.GetValueOrDefault(MediatorConstTest.SignedHeaders).First());
            Assert.Equal(MediatorConstTest.JsonContentType, DispatcherMessage.RequestHeaders.GetValueOrDefault(MediatorConstTest.Accept).First());
            #endregion 

            var actualOutputRequest = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<OutputRequest>();
            var compareResult = ObjectComparer.Compare(actualOutputRequest, expectedOutputRequest);
            Assert.Empty(compareResult);

            var expectedDecryptedPanObj = EncryptionHelper.DecryptAes(encCardInfo, DispatcherMessage.ApiOptions[MediatorConstTest.PrivateKeyPem], Logger);
            var cardInfoPan = CardInfoOutputRequestTest.Create(expectedInputTest.Pan);
            Assert.Equal(cardInfoPan.ToJson().GetJsonStrPropValue("pan"), expectedDecryptedPanObj.GetJsonStrPropValue("pan"));
        }

        #region PRIVATE METHODS
        private void GenerateApiOptions()
        {
            DispatcherMessage.ApiOptions.Add(MediatorConstTest.HostName, RandomGenerator.StringMaker.Get());
            DispatcherMessage.ApiOptions.Add(MediatorConstTest.Username, Faker.Internet.UserName());
            DispatcherMessage.ApiOptions.Add(MediatorConstTest.Password, RandomGenerator.StringMaker.Get());
            DispatcherMessage.ApiOptions.Add(MediatorConstTest.AcquirerPrivateKey, "<RSAKeyValue><Modulus>fTWZNtSZiKz1pJRtRg5Talk2Pcxp9FmGMviOtsvKCqrgA3Ndy2TEoWWpPKThwAzvClAus9uxSlEZDQg0TCzu8gi5MnclKXJVmOPSfRLZaAev0rQhUpDGsUK6QLAemYsx3UIZWldCqzhyC2+C3PfRuLpvCc6Gkd8NXwPZi3gLPIk=</Modulus><Exponent>AQAB</Exponent><P>2ooPw++PLN2ailcdvoHLQ/pLtZfhlZs0hfpqDE9yGsSVvQXtoPdURYqkr8zZuS+e4FKxEdJ93GcheGeV+6Xp/w==</P><Q>kqwIvfqT/kl3iXXMESA81XJZQHCh9ba0UYBciBLOWHEerZPs7UVlgpCSNmvaj2hj1YXTz8hOVG46y3JVmE6Jdw==</Q><DP>bBFJqoKUMoODIFXkB4j3ky36slng27JcTsR+HIhMzJ/ZzBdaYvbrXVgqCCUspT6/Of6qQT3tr0fwbTIMINzy0Q==</DP><DQ>Tsn1RECIIXBLs17BCW4c37g2c6RNjFXiFWnzyvD3QZE6npm5C1hdCD8rG+riFGlKP9hNCPAcC8TO9pzrmA6QTw==</DQ><InverseQ>olTDvtC9Wj/EgAyIhN8JH5c77GVWSMcT0gPbso4x07YF+KJh4sVayFnUBcJ8Cxqy9jWTCm96/Umm8M4+c/3RfQ==</InverseQ><D>Exd+Ij8ungmJdyvusZTzoS6zN58YtNqFvPXrhPHz/8ZoW/5WWfImjVmcAZQ+m/Mc69yoEmK4WNWe1T7gApGDaYq85dNfyahG7uV/RCImqmkBM1NeIwr48KpxxmO+R3OBzpR1a32ye0se4k+A0E1PpnJypRgfJ0hWYAz4pF+6HbU=</D></RSAKeyValue>");

            DispatcherMessage.ApiOptions.Add(MediatorConstTest.PublicKeyPem, "MIGeMA0GCSqGSIb3DQEBAQUAA4GMADCBiAKBgH01mTbUmYis9aSUbUYOU2pZNj3MafRZhjL4jrbLygqq4ANzXctkxKFlqTyk4cAM7wpQLrPbsUpRGQ0INEws7vIIuTJ3JSlyVZjj0n0S2WgHr9K0IVKQxrFCukCwHpmLMd1CGVpXQqs4cgtvgtz30bi6bwnOhpHfDV8D2Yt4CzyJAgMBAAE=");

            DispatcherMessage.ApiOptions.Add(MediatorConstTest.PrivateKeyPem, "MIICWwIBAAKBgH01mTbUmYis9aSUbUYOU2pZNj3MafRZhjL4jrbLygqq4ANzXctkxKFlqTyk4cAM7wpQLrPbsUpRGQ0INEws7vIIuTJ3JSlyVZjj0n0S2WgHr9K0IVKQxrFCukCwHpmLMd1CGVpXQqs4cgtvgtz30bi6bwnOhpHfDV8D2Yt4CzyJAgMBAAECgYATF34iPy6eCYl3K+6xlPOhLrM3nxi02oW89euE8fP/xmhb/lZZ8iaNWZwBlD6b8xzr3KgSYrhY1Z7VPuACkYNpirzl01/JqEbu5X9EIiaqaQEzU14jCvjwqnHGY75Hc4HOlHVrfbJ7Sx7iT4DQTU+mcnKlGB8nSFZgDPikX7odtQJBANqKD8PvjyzdmopXHb6By0P6S7WX4ZWbNIX6agxPchrElb0F7aD3VEWKpK/M2bkvnuBSsRHSfdxnIXhnlful6f8CQQCSrAi9+pP+SXeJdcwRIDzVcllAcKH1trRRgFyIEs5YcR6tk+ztRWWCkJI2a9qPaGPVhdPPyE5UbjrLclWYTol3AkBsEUmqgpQyg4MgVeQHiPeTLfqyWeDbslxOxH4ciEzMn9nMF1pi9utdWCoIJSylPr85/qpBPe2vR/BtMgwg3PLRAkBOyfVEQIghcEuzXsEJbhzfuDZzpE2MVeIVafPK8PdBkTqembkLWF0IPysb6uIUaUo/2E0I8BwLxM72nOuYDpBPAkEAolTDvtC9Wj/EgAyIhN8JH5c77GVWSMcT0gPbso4x07YF+KJh4sVayFnUBcJ8Cxqy9jWTCm96/Umm8M4+c/3RfQ==");

        }
        private async Task GenerateUnsuccess(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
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
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }
        #endregion
    }

}
