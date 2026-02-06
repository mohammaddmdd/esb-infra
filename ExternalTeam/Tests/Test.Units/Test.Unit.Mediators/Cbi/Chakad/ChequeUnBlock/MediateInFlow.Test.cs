using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Chakad.ChequeUnBlock.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Cbi.Chakad.ChequeUnBlock.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.Chakad.ChequeUnBlock.Shared;
using Test.Unit.Mediators.Cbi.Chakad.ChequeUnBlock.Models;
using Test.Unit.Mediators.Cbi.Chakad.ChequeUnBlock.Helpers;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Mediator.Ex.Chakad.ChequeUnBlock.Models;
using Xunit;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeUnBlock
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.Chakad.ChequeUnBlock.Mediator>
    {
        #region InvalidTheories
        [Theory, MemberData(nameof(UnblockChequeSayadId.InvalidTheories), MemberType = typeof(UnblockChequeSayadId))]
        public async Task MediateInFlow_GenerateInvalidUnblockChequeSayadId_ThrowsException(InputTest inputTest) => await ExecuteInvalidTheory(inputTest);

        [Theory, MemberData(nameof(UnblockChequeRequestDate.InvalidTheories), MemberType = typeof(UnblockChequeRequestDate))]
        public async Task MediateInFlow_GenerateInvalidUnblockChequeRequestDate_ThrowsException(InputTest inputTest) => await ExecuteInvalidTheory(inputTest);

        [Theory, MemberData(nameof(UnblockChequeLetterNumber.InvalidTheories), MemberType = typeof(UnblockChequeLetterNumber))]
        public async Task MediateInFlow_GenerateInvalidUnblockChequeLetterNumber_ThrowsException(InputTest inputTest) => await ExecuteInvalidTheory(inputTest);

        [Theory, MemberData(nameof(UnblockChequeLetterDate.InvalidTheories), MemberType = typeof(UnblockChequeLetterDate))]
        public async Task MediateInFlow_GenerateInvalidUnblockChequeLetterDate_ThrowsException(InputTest inputTest) => await ExecuteInvalidTheory(inputTest);

        [Theory, MemberData(nameof(UnBlockerAgentShahabId.InvalidTheories), MemberType = typeof(UnBlockerAgentShahabId))]
        public async Task MediateInFlow_GenerateInvalidUnBlockerAgentShahabId_ThrowsException(InputTest inputTest) => await ExecuteInvalidTheory(inputTest);

        [Theory, MemberData(nameof(UnBlockerAgentIdType.InvalidTheories), MemberType = typeof(UnBlockerAgentIdType))]
        public async Task MediateInFlow_GenerateInvalidUnBlockerAgentIdType_ThrowsException(InputTest inputTest) => await ExecuteInvalidTheory(inputTest);

        [Theory, MemberData(nameof(UnBlockerAgentIdCode.InvalidTheories), MemberType = typeof(UnBlockerAgentIdCode))]
        public async Task MediateInFlow_GenerateInvalidUnBlockerAgentIdCode_ThrowsException(InputTest inputTest) => await ExecuteInvalidTheory(inputTest);

        [Theory, MemberData(nameof(UnBlockerShahabId.InvalidTheories), MemberType = typeof(UnBlockerShahabId))]
        public async Task MediateInFlow_GenerateInvalidUnBlockerShahabId_ThrowsException(InputTest inputTest) => await ExecuteInvalidTheory(inputTest);

        [Theory, MemberData(nameof(UnBlockerIdType.InvalidTheories), MemberType = typeof(UnBlockerIdType))]
        public async Task MediateInFlow_GenerateInvalidUnBlockerIdType_ThrowsException(InputTest inputTest) => await ExecuteInvalidTheory(inputTest);

        [Theory, MemberData(nameof(UnBlockerIdCode.InvalidTheories), MemberType = typeof(UnBlockerIdCode))]
        public async Task MediateInFlow_GenerateInvalidUnBlockerIdCode_ThrowsException(InputTest inputTest) => await ExecuteInvalidTheory(inputTest);

        [Theory, MemberData(nameof(SignDate.InvalidTheories), MemberType = typeof(SignDate))]
        public async Task MediateInFlow_GenerateInvalidSignDate_ThrowsException(InputTest inputTest) => await ExecuteInvalidTheory(inputTest);

        [Theory, MemberData(nameof(SigningStatus.InvalidTheories), MemberType = typeof(SigningStatus))]
        public async Task MediateInFlow_GenerateInvalidSigningStatus_ThrowsException(InputTest inputTest) => await ExecuteInvalidTheory(inputTest);

        [Theory, MemberData(nameof(SignLegalStamp.InvalidTheories), MemberType = typeof(SignLegalStamp))]
        public async Task MediateInFlow_GenerateInvalidSignLegalStamp_ThrowsException(InputTest inputTest) => await ExecuteInvalidTheory(inputTest);

        [Theory, MemberData(nameof(SignSignerShahabId.InvalidTheories), MemberType = typeof(SignSignerShahabId))]
        public async Task MediateInFlow_GenerateInvalidSignSignerShahabId_ThrowsException(InputTest inputTest) => await ExecuteInvalidTheory(inputTest);

        [Theory, MemberData(nameof(SignSignerOrganizationShahabId.InvalidTheories), MemberType = typeof(SignSignerOrganizationShahabId))]
        public async Task MediateInFlow_GenerateInvalidSignSignerOrganizationShahabId_ThrowsException(InputTest inputTest) => await ExecuteInvalidTheory(inputTest);

        [Theory, MemberData(nameof(SignTokenType.InvalidTheories), MemberType = typeof(SignTokenType))]
        public async Task MediateInFlow_GenerateInvalidSignTokenType_ThrowsException(InputTest inputTest) => await ExecuteInvalidTheory(inputTest);
     
        [Theory, MemberData(nameof(UnBlocker.InvalidTheories), MemberType = typeof(UnBlocker))]
        public async Task MediateInFlow_GenerateInvalidUnBlocker_ThrowsException(InputTest inputTest) => await ExecuteInvalidTheory(inputTest);

        #endregion

        #region ValidTheories
        [Theory, MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulRequest_Successfull(InputTest inputTest) => ExecuteValidTheory(inputTest);

        [Theory, MemberData(nameof(BaseRequestModelBuilder.WithoutOptionalPropsSuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_WithoutOptionalPropsSuccessfulRequest_Successfull(InputTest inputTest) => ExecuteValidTheory(inputTest);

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

                Assert.Equal(ChequeUnBlockTestConsts.ApplicationJson, DispatcherMessage.ContentType);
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
        private async Task ExecuteValidTheory(InputTest inputTest)
        {
            ApiOptionsProvider();
            DispatcherMessage.SetExtraValue(ChequeUnBlockTestConsts.ChakadSignHeaderPayload, RandomGenerator.StringMaker.Get());
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
            Assert.Equal(ChequeUnBlockTestConsts.ApplicationJson, DispatcherMessage.ContentType);
            Assert.NotNull(DispatcherMessage.RequestHeaders.FirstOrDefault(h => h.Key == ChequeUnBlockTestConsts.XJwsSignature).Value.First());
            Assert.Equal(CreateAuthorization(), DispatcherMessage.RequestHeaders.FirstOrDefault(h => h.Key == ChequeUnBlockTestConsts.Authorization).Value.First());

            var expected = OutputRequestTest.Set(inputTest.RequestBody.JsonDeserialize<InputRequestTest>());
            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<OutputRequest>();
            var compareResult = ObjectComparer.Compare(actual, expected);
            Assert.Empty(compareResult);
        }
        private void ApiOptionsProvider()
        {
            ApiOptionHelper.AddOptions(DispatcherMessage, new Dictionary<string, string>
            {
                { ChequeUnBlockTestConsts.Certificate, ChequeUnBlockTestConsts.CertificateValue },
                { ChequeUnBlockTestConsts.Username, ChequeUnBlockTestConsts.UsernameValue },
                { ChequeUnBlockTestConsts.Password, ChequeUnBlockTestConsts.PasswordValue },
            });
        }
        private string CreateAuthorization()
        {
            var auth = $"{ChequeUnBlockTestConsts.UsernameValue}:{ChequeUnBlockTestConsts.PasswordValue}";
            return $"{ChequeUnBlockTestConsts.AuthorizationType} {Convert.ToBase64String(auth.ConvertToBytes())}";
        }
        #endregion
    }
}
