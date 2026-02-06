using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Xunit;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.Cbi.Mana.AllowedToEnrollCard.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.Mana.AllowedToEnrollCard.Helpers;
using Test.Unit.Mediators.Cbi.Mana.AllowedToEnrollCard.Models;
using Test.Unit.Mediators.Cbi.Mana.AllowedToEnrollCard.Shared;
using Test.Unit.Mediators.Cbi.Mana.AllowedToEnrollCard.Builders.RequestModelBuilder.Properties;
using Mediator.Ex.Mana.AllowedToEnrollCard.Models;
using Test.Unit.Shared.Helpers;

namespace Test.Unit.Mediators.Cbi.Mana.AllowedToEnrollCard
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.Mana.AllowedToEnrollCard.Mediator>
    {


        #region InvalidTheories
        [Theory, MemberData(nameof(TraceModels.InvalidTheories), MemberType = typeof(TraceModels))]
        public async Task MediateInFlow_GenerateInvalidTrace_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(PersonTypeModels.InvalidTheories), MemberType = typeof(PersonTypeModels))]
        public async Task MediateInFlow_GenerateInvalidPersonType_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(CodeModels.InvalidTheories), MemberType = typeof(PersonTypeModels))]
        public async Task MediateInFlow_GenerateInvalidCode_ThrowsException(InputTest inputTest) => await Execute(inputTest);
        #endregion

        [Theory, MemberData(nameof(BaseRequestModelBuilder.SuccessTheory), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulRequest_Successfull(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            ApiOptionsProvider();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
            Assert.Equal(AllowedToEnrollCardTestConst.ApplicationJson, DispatcherMessage.ContentType);

            var auth = $"{DispatcherMessage.ApiOptions[AllowedToEnrollCardTestConst.KeyOf_Username]}:{DispatcherMessage.ApiOptions[AllowedToEnrollCardTestConst.KeyOf_Password]}";
            string expectedAuthBasic = $"{AllowedToEnrollCardTestConst.AuthorizationType} {Convert.ToBase64String(auth.ConvertToBytes())}";
            var expoectedOutput = OutputRequestTest.Set(inputTest.RequestBody.JsonDeserialize<InputRequestTest>());

            Assert.Contains(DispatcherMessage.RequestHeaders, a => a.Key == AllowedToEnrollCardTestConst.Authorization);
            Assert.Equal(expectedAuthBasic, DispatcherMessage.RequestHeaders.GetValueOrDefault(AllowedToEnrollCardTestConst.Authorization).First());
            Assert.Equal(DispatcherMessage.ApiOptions[AllowedToEnrollCardTestConst.KeyOf_HostName], DispatcherMessage.RequestHeaders.GetValueOrDefault(AllowedToEnrollCardTestConst.Host).First());
            Assert.Equal(AllowedToEnrollCardTestConst.ApplicationJson, DispatcherMessage.RequestHeaders.GetValueOrDefault("Accept").First());
            var expectedSignHeaders = SignatureHelper.SetHarimSignature(DispatcherMessage, expoectedOutput.ToJson().ConvertToBytes(),

                DispatcherMessage.ApiOptions[AllowedToEnrollCardTestConst.KeyOf_AcquirerPrivateKey],
                Logger,
                exceptionHeaders: new[] {
                    AllowedToEnrollCardTestConst.ClientIP,
                    AllowedToEnrollCardTestConst.AcceptVersion,
                    AllowedToEnrollCardTestConst.Signature,
                    AllowedToEnrollCardTestConst.SignedHeaders });

            Assert.Equal(expectedSignHeaders.GetValueOrDefault("Signature").First(), DispatcherMessage.RequestHeaders.GetValueOrDefault("Signature").First());
            Assert.Equal(expectedSignHeaders.GetValueOrDefault("SignedHeaders").First(), DispatcherMessage.RequestHeaders.GetValueOrDefault("SignedHeaders").First());

            //var actualOutputRequest = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<OutputRequest>();
            //var compareResult = ObjectComparer.Compare(actualOutputRequest, expoectedOutput);

            //Assert.Empty(compareResult);
        }


        #region PrivateMethods
        private async Task Execute(InputTest inputTest)
        {
            try
            {
                ApiOptionsProvider();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);

                Assert.Equal(AllowedToEnrollCardTestConst.ApplicationJson, DispatcherMessage.ContentType);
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
            ApiOptionHelper.AddToApiOptions(DispatcherMessage, new Dictionary<string, string>
            {
                { AllowedToEnrollCardTestConst.KeyOf_AcquirerPrivateKey, AllowedToEnrollCardTestConst.ValueOf_AcquirerPrivateKey },
                { AllowedToEnrollCardTestConst.KeyOf_AcquirerPrivateKeyPem, AllowedToEnrollCardTestConst.ValueOf_AcquirerPrivateKeyPem },
                { AllowedToEnrollCardTestConst.KeyOf_AcquirerPublicKeyPem, AllowedToEnrollCardTestConst.ValueOf_AcquirerPublicKeyPem },
                { AllowedToEnrollCardTestConst.KeyOf_Username, AllowedToEnrollCardTestConst.ValueOf_Username },
                { AllowedToEnrollCardTestConst.KeyOf_Password, AllowedToEnrollCardTestConst.ValueOf_Password },
                { AllowedToEnrollCardTestConst.KeyOf_HostName, AllowedToEnrollCardTestConst.ValueOf_HostName },
                { AllowedToEnrollCardTestConst.KeyOf_NahabInvalidCodes, AllowedToEnrollCardTestConst.ValueOf_NahabInvalidCodes },
            });
        }
        #endregion

    }
}
