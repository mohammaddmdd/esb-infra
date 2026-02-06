using Xunit;
using System.Text;
using System;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Options;
using Test.Unit.Mediators.Cbi.Pichak.InquiryCheque.Shared;
using Test.Unit.Mediators.Cbi.Pichak.InquiryCheque.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.Pichak.InquiryCheque.Builders.RequestModelBuilder.Properties;
using HeaderHelper = Test.Unit.Mediators.Cbi.Pichak.InquiryCheque.Helpers.HeaderHelper;
using Test.Unit.Mediators.Cbi.Pichak.InquiryCheque.Models;
using Test.Unit.Shared.Helpers;
using Mediator.Pichak.InquiryCheque.Models;

namespace Test.Unit.Mediators.Cbi.Pichak.InquiryCheque
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Pichak.IssuerInquiry.Mediator>
    {
        [Theory, MemberData(nameof(SayadIdInputModels.InvalidTheories), MemberType = typeof(SayadIdInputModels))]
        public async Task MediateInFlow_GenerateInvalidSayadId_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory, MemberData(nameof(ShahabIdInputModels.InvalidTheories), MemberType = typeof(ShahabIdInputModels))]
        public async Task MediateInFlow_GenerateInvalidShahabId_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory, MemberData(nameof(IdCodeInputModels.InvalidTheories), MemberType = typeof(IdCodeInputModels))]
        public async Task MediateInFlow_GenerateInvalidIdCode_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory, MemberData(nameof(IdTypeInputModels.InvalidTheories), MemberType = typeof(IdTypeInputModels))]
        public async Task MediateInFlow_GenerateInvalidIdType_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory, MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulRequest_Successfull(InputTest inputTest) => await GenerateValidTest(inputTest);

        #region PrivateMethods

        public async Task GenerateValidTest(InputTest inputTest)
        {
            var inputRequest = $@"";
            if (string.IsNullOrWhiteSpace(inputRequest))
            {
                inputRequest = inputTest.RequestBody;
            }

            DispatcherMessage.SetExtraValue(InquiryChequeConsts.PichakSignHeaderPayloadKey, InquiryChequeConsts.PichakSignHeaderPayloadValue);

            AddApiOptions();
            CalculateHeaders();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputRequest);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(InquiryChequeConsts.ContentType, DispatcherMessage.ContentType);
            Assert.NotEmpty(DispatcherMessage.SecondaryBodyBytes);

            CompareHeader();

            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<OutputRequest>();
            var expected = OutputRequestTest.Create(inputTest.RequestBody.JsonDeserialize<InputRequestTest>());
            var compareResult = ObjectComparer.Compare(actual, expected);
            Assert.Empty(compareResult);

            //var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString();
            //Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("SayadId"), actual.GetJsonStrPropValue("sayadId"));
            //Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("ShahabId"), actual.GetJsonStrPropValue("shahabId"));
            //Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("IdCode"), actual.GetJsonStrPropValue("idCode"));
            //Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("IdType"), actual.GetJsonStrPropValue("idType"));
        }

        public async Task GenerateInvalidTest(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);

                Assert.Equal(InquiryChequeConsts.ContentType, DispatcherMessage.ContentType);
                Assert.False(actual.IsSuccess);
                foreach (var code in inputTest.RsCode)
                {
                    Assert.Contains(code, actual.ErrorList.Select(e => e.Code));
                }
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                Assert.Contains(errorPath, actual.ErrorList.Select(e => e.ParamPath));
            }
        }

        private void AddApiOptions()
        {
            DispatcherMessage.ApiOptions[InquiryChequeConsts.PichakCertificateKey] = SystemSettings.RequestManagerOptions.MediatorOptions[InquiryChequeConsts.PichakCertificateKey];
            DispatcherMessage.ApiOptions[InquiryChequeConsts.PichakUserNameKey] = SystemSettings.RequestManagerOptions.MediatorOptions[InquiryChequeConsts.PichakUserNameKey];
            DispatcherMessage.ApiOptions[InquiryChequeConsts.PichakPasswordKey] = SystemSettings.RequestManagerOptions.MediatorOptions[InquiryChequeConsts.PichakPasswordKey];
        }

        private void CompareHeader()
        {
            Assert.Contains(InquiryChequeConsts.AuthorizationKey, DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains(InquiryChequeConsts.XJwsSignatureKey, DispatcherMessage.RequestHeaders.Keys);

            var expectedAuth = CreateAuthHeader();
            var actualAuth = DispatcherMessage.RequestHeaders.FirstOrDefault(h => h.Key.Equals(InquiryChequeConsts.AuthorizationKey));
            Assert.Equal(expectedAuth, actualAuth.Value.First());
        }

        private void CalculateHeaders()
        {
            var headers = new Dictionary<string, string[]>
            {
                { InquiryChequeConsts.CallerTerminalNameKey, new string[] { InquiryChequeConsts.CallerTerminalName } },
                { InquiryChequeConsts.CallerBranchCodeKey, new string[] { InquiryChequeConsts.CallerBranchCode } },
                { InquiryChequeConsts.CallerBranchUserNameKey, new string[] { InquiryChequeConsts.CallerBranchUserName } },
                { InquiryChequeConsts.CustomerAuthStatusKey, new string[] { InquiryChequeConsts.CustomerAuthStatus } },
                { InquiryChequeConsts.ApiVersionKey, new string[] { InquiryChequeConsts.ApiVersion } }
            };
            HeaderHelper.AddHeaders(DispatcherMessage, headers);
        }

        private string CreateAuthHeader()
        {
            var auth = $"{InquiryChequeConsts.PichakUserNameValue}:{InquiryChequeConsts.PichakPasswordValue}";
            return $"{InquiryChequeConsts.AuthorizationType} {Convert.ToBase64String(auth.ConvertToBytes())}";
        }

        #endregion
    }
}
