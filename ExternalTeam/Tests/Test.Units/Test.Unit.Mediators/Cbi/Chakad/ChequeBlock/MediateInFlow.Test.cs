using Xunit;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Test.Unit.Mediators.Cbi.Chakad.ChequeBlock.Shares;
using Test.Unit.Mediators.Cbi.Chakad.ChequeBlock.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.Chakad.ChequeBlock.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Cbi.Chakad.ChequeBlock.Builders.RequestModelBuilder.Properties.SignProperties;
using Test.Unit.Mediators.Cbi.Chakad.ChequeBlock.Builders.RequestModelBuilder.Properties.BlockerProperties;
using Test.Unit.Mediators.Cbi.Chakad.ChequeBlock.Builders.RequestModelBuilder.Properties.ChequeBlockProperties;
using Test.Unit.Mediators.Cbi.Chakad.ChequeBlock.Builders.RequestModelBuilder.Properties.BlockerAgentProperties;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeBlock
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.Chakad.ChequeBlock.Mediator>
    {
        #region SIGN
        [Theory]
        [MemberData(nameof(Sign.ValidDataModel), MemberType = typeof(Sign))]
        public async Task MediateInFlow_GenerateValidModelWithNullSign_ReturnSuccess(InputTest inputTest)
        {
            await GenerateSuccess(inputTest);
            var actual = DispatcherMessage.SecondaryBodyBytes?.ConvertToString();
            Assert.Empty(actual.GetJsonStrPropValue("sign"));
            BlockChequeAssertions(inputTest, actual);
            BlockerAssertions(inputTest, actual);
            BlockerAgentAssertions(inputTest, actual);

        }
        [Theory]
        [MemberData(nameof(CmsSign.ValidDataModel), MemberType = typeof(CmsSign))]
        public async Task MediateInFlow_GenerateValidModelWithNullEmptyCms_ReturnSuccess(InputTest inputTest)
        {
            await GenerateSuccess(inputTest);
            var actual = DispatcherMessage.SecondaryBodyBytes?.ConvertToString();
            Assert.NotNull(actual.GetJsonStrPropValue("sign"));
            Assert.Empty(actual.GetJsonStrPropValue("sign.cms"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Sign.TokenType"), actual.GetJsonStrPropValue("sign.tokenType"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Sign.SignerOrganizationShahabId"), actual.GetJsonStrPropValue("sign.signerOrganizationShahabId"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Sign.SignDate"), actual.GetJsonStrPropValue("sign.signDate"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Sign.LegalStamp"), actual.GetJsonStrPropValue("sign.legalStamp"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Sign.SigningStatus"), actual.GetJsonStrPropValue("sign.signingStatus"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Sign.SignerShahabId"), actual.GetJsonStrPropValue("sign.signerShahabId"));
            BlockChequeAssertions(inputTest, actual);
            BlockerAssertions(inputTest, actual);
            BlockerAgentAssertions(inputTest, actual);

        }
        [Theory]
        [MemberData(nameof(SignerOrganizationShahabId.ValidDataModel), MemberType = typeof(SignerOrganizationShahabId))]
        public async Task MediateInFlow_GenerateValidModelWithNullEmptySignerOrganizationShahabId_ReturnSuccess(InputTest inputTest)
        {
            await GenerateSuccess(inputTest);
            var actual = DispatcherMessage.SecondaryBodyBytes?.ConvertToString();
            Assert.NotNull(actual.GetJsonStrPropValue("sign"));
            Assert.Empty(actual.GetJsonStrPropValue("sign.signerOrganizationShahabId"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Sign.Cms"), actual.GetJsonStrPropValue("sign.cms"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Sign.TokenType"), actual.GetJsonStrPropValue("sign.tokenType"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Sign.SignDate"), actual.GetJsonStrPropValue("sign.signDate"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Sign.LegalStamp"), actual.GetJsonStrPropValue("sign.legalStamp"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Sign.SigningStatus"), actual.GetJsonStrPropValue("sign.signingStatus"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Sign.SignerShahabId"), actual.GetJsonStrPropValue("sign.signerShahabId"));
            BlockChequeAssertions(inputTest, actual);
            BlockerAssertions(inputTest, actual);
            BlockerAgentAssertions(inputTest, actual);
        }
        [Theory]
        [MemberData(nameof(SignDate.ValidDataModel), MemberType = typeof(SignDate))]
        public async Task MediateInFlow_GenerateValidModelWithNullEmptySignDate_ReturnSuccess(InputTest inputTest)
        {
            await GenerateSuccess(inputTest);
            var actual = DispatcherMessage.SecondaryBodyBytes?.ConvertToString();
            Assert.NotNull(actual.GetJsonStrPropValue("sign"));
            Assert.Empty(actual.GetJsonStrPropValue("sign.signDate"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Sign.Cms"), actual.GetJsonStrPropValue("sign.cms"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Sign.TokenType"), actual.GetJsonStrPropValue("sign.tokenType"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Sign.SignerOrganizationShahabId"), actual.GetJsonStrPropValue("sign.signerOrganizationShahabId"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Sign.LegalStamp"), actual.GetJsonStrPropValue("sign.legalStamp"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Sign.SigningStatus"), actual.GetJsonStrPropValue("sign.signingStatus"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Sign.SignerShahabId"), actual.GetJsonStrPropValue("sign.signerShahabId"));
            BlockChequeAssertions(inputTest, actual);
            BlockerAssertions(inputTest, actual);
            BlockerAgentAssertions(inputTest, actual);
        }
        [Theory]
        [MemberData(nameof(SigningStatus.InvalidModel), MemberType = typeof(SigningStatus))]
        public async Task MediateInFlow_GenerateInvalidSigningStatus_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        private async Task GenerateSuccess(InputTest inputTest)
        {
            var inputRequest = $"";
            if (string.IsNullOrWhiteSpace(inputRequest))
                inputRequest = inputTest.RequestBody;

            GetApiOptions();
            DispatcherMessage.SetExtraValue(ChequeBlockConst.Payload, ChequeBlockConst.HeaderCalculator);
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputRequest);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            CommonSuccessAssertions();
        }

        [Theory]
        [MemberData(nameof(SignerShahabId.InvalidModel), MemberType = typeof(SignerShahabId))]
        public async Task MediateInFlow_GenerateInvalidSignerShahabId_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(TokenType.InvalidModel), MemberType = typeof(TokenType))]
        public async Task MediateInFlow_GenerateInvalidTokenType_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);
        [Theory]
        [MemberData(nameof(SignerOrganizationShahabId.InvalidModel), MemberType = typeof(SignerOrganizationShahabId))]
        public async Task MediateInFlow_GenerateInvalidSignerOrganizationShahabId_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);
        [Theory]
        [MemberData(nameof(LegalStamp.InvalidModel), MemberType = typeof(LegalStamp))]
        public async Task MediateInFlow_GenerateInvalidLegalStamp_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);
        [Theory]
        [MemberData(nameof(SignDate.InvalidModel), MemberType = typeof(SignDate))]
        public async Task MediateInFlow_GenerateInvalidSignDate_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);


        #endregion
        #region BLOCKER
        [Theory]
        [MemberData(nameof(ShahabIdBlocker.InvalidModel), MemberType = typeof(ShahabIdBlocker))]
        public async Task MediateInFlow_GenerateInvalidBlockerShahabId_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(IdCodeBlocker.InvalidModel), MemberType = typeof(IdCodeBlocker))]
        public async Task MediateInFlow_GenerateInvalidBlockerIdCode_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);
        [Theory]
        [MemberData(nameof(IdTypeBlocker.InvalidModel), MemberType = typeof(IdTypeBlocker))]
        public async Task MediateInFlow_GenerateInvalidBlockerIdType_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);
        #endregion
        #region BLOCK CHEQUE

        [Theory]
        [MemberData(nameof(ReasonCode.ValidDataModel), MemberType = typeof(ReasonCode))]
        public async Task MediateInFlow_GenerateValidModelWithNullReasonCode_ReturnSuccess(InputTest inputTest)
        {
            await GenerateSuccess(inputTest);
            var actual = DispatcherMessage.SecondaryBodyBytes?.ConvertToString();
            Assert.NotEmpty(actual.GetJsonStrPropValue("sign"));
            Assert.Empty(actual.GetJsonStrPropValue("blockCheque.reasonCode")); 
            Assert.NotEmpty(actual.GetJsonStrPropValue("blockCheque"));
            Assert.NotEmpty(actual.GetJsonStrPropValue("blockCheque.blocker"));
            Assert.NotEmpty(actual.GetJsonStrPropValue("blockCheque.blockerAgent"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("BlockCheque.SayadId"), actual.GetJsonStrPropValue("blockCheque.sayadId"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("BlockCheque.LetterDate"), actual.GetJsonStrPropValue("blockCheque.letterDate"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("BlockCheque.RequestDate"), actual.GetJsonStrPropValue("blockCheque.requestDate"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("BlockCheque.LetterNumber"), actual.GetJsonStrPropValue("blockCheque.letterNumber"));

            SignAssertions(inputTest, actual);
            BlockerAssertions(inputTest, actual);
            BlockerAgentAssertions(inputTest, actual);
        }
        [Theory]
        [MemberData(nameof(LetterNumber.ValidDataModel), MemberType = typeof(LetterNumber))]
        public async Task MediateInFlow_GenerateValidModelWithNullLetterNumber_ReturnSuccess(InputTest inputTest)
        {
            await GenerateSuccess(inputTest);
            var actual = DispatcherMessage.SecondaryBodyBytes?.ConvertToString();
            Assert.NotEmpty(actual.GetJsonStrPropValue("sign"));
            Assert.Empty(actual.GetJsonStrPropValue("blockCheque.letterNumber")); 
            Assert.NotEmpty(actual.GetJsonStrPropValue("blockCheque"));
            Assert.NotEmpty(actual.GetJsonStrPropValue("blockCheque.blocker"));
            Assert.NotEmpty(actual.GetJsonStrPropValue("blockCheque.blockerAgent"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("BlockCheque.SayadId"), actual.GetJsonStrPropValue("blockCheque.sayadId"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("BlockCheque.LetterDate"), actual.GetJsonStrPropValue("blockCheque.letterDate"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("BlockCheque.RequestDate"), actual.GetJsonStrPropValue("blockCheque.requestDate"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("BlockCheque.ReasonCode"), actual.GetJsonStrPropValue("blockCheque.reasonCode"));

            SignAssertions(inputTest, actual);
            BlockerAssertions(inputTest, actual);
            BlockerAgentAssertions(inputTest, actual);
        }
        [Theory]
        [MemberData(nameof(LetterDate.ValidDataModel), MemberType = typeof(LetterDate))]
        public async Task MediateInFlow_GenerateValidModelWithNullLetterDate_ReturnSuccess(InputTest inputTest)
        {
            await GenerateSuccess(inputTest);
            var actual = DispatcherMessage.SecondaryBodyBytes?.ConvertToString();
            Assert.NotEmpty(actual.GetJsonStrPropValue("sign"));
            Assert.Empty(actual.GetJsonStrPropValue("blockCheque.letterDate")); 
            Assert.NotEmpty(actual.GetJsonStrPropValue("blockCheque"));
            Assert.NotEmpty(actual.GetJsonStrPropValue("blockCheque.blocker"));
            Assert.NotEmpty(actual.GetJsonStrPropValue("blockCheque.blockerAgent"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("BlockCheque.SayadId"), actual.GetJsonStrPropValue("blockCheque.sayadId"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("BlockCheque.LetterNumber"), actual.GetJsonStrPropValue("blockCheque.letterNumber"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("BlockCheque.RequestDate"), actual.GetJsonStrPropValue("blockCheque.requestDate"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("BlockCheque.ReasonCode"), actual.GetJsonStrPropValue("blockCheque.reasonCode"));

            SignAssertions(inputTest, actual);
            BlockerAssertions(inputTest, actual);
            BlockerAgentAssertions(inputTest, actual);
        }
        [Theory]
        [MemberData(nameof(BlockCheque.InvalidModel), MemberType = typeof(BlockCheque))]
        public async Task MediateInFlow_GenerateInvalidBlockCheque_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);
        [Theory]
        [MemberData(nameof(BlockerChequeBlock.InvalidModel), MemberType = typeof(BlockerChequeBlock))]
        public async Task MediateInFlow_GenerateInvalidBlocker_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);
        [Theory]
        [MemberData(nameof(RequestDateChequeBlock.InvalidModel), MemberType = typeof(RequestDateChequeBlock))]
        public async Task MediateInFlow_GenerateInvalidRequestDate_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);
        [Theory]
        [MemberData(nameof(LetterDateChequeBlock.InvalidModel), MemberType = typeof(LetterDateChequeBlock))]
        public async Task MediateInFlow_GenerateInvalidLetterDate_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);
        [Theory]
        [MemberData(nameof(LetterNumber.InvalidModel), MemberType = typeof(LetterNumber))]
        public async Task MediateInFlow_GenerateInvalidLetterNumber_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);
        [Theory]
        [MemberData(nameof(SayadIdChequeBlock.InvalidModel), MemberType = typeof(SayadIdChequeBlock))]
        public async Task MediateInFlow_GenerateInvalidSayadId_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        #endregion
        #region BLOCKER AGENT

        [Theory]
        [MemberData(nameof(BlockerAgent.ValidDataModel), MemberType = typeof(BlockerAgent))]
        public async Task MediateInFlow_GenerateValidModelWithNullBlockerAgent_ReturnSuccess(InputTest inputTest)
        {
            await GenerateSuccess(inputTest);
            var actual = DispatcherMessage.SecondaryBodyBytes?.ConvertToString();
            Assert.NotEmpty(actual.GetJsonStrPropValue("sign"));
            Assert.Empty(actual.GetJsonStrPropValue("blockCheque.blockerAgent"));
            Assert.NotEmpty(actual.GetJsonStrPropValue("blockCheque"));
            Assert.NotEmpty(actual.GetJsonStrPropValue("blockCheque.blocker"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("BlockCheque.SayadId"), actual.GetJsonStrPropValue("blockCheque.sayadId"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("BlockCheque.ReasonCode"), actual.GetJsonStrPropValue("blockCheque.reasonCode"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("BlockCheque.LetterDate"), actual.GetJsonStrPropValue("blockCheque.letterDate"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("BlockCheque.RequestDate"), actual.GetJsonStrPropValue("blockCheque.requestDate"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("BlockCheque.LetterNumber"), actual.GetJsonStrPropValue("blockCheque.letterNumber"));
            BlockerAssertions(inputTest, actual);
            SignAssertions(inputTest, actual);
        }
        [Theory]
        [MemberData(nameof(ShahabIdBlockerAgent.InvalidModel), MemberType = typeof(ShahabIdBlockerAgent))]
        public async Task MediateInFlow_GenerateInvalidShahabId_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(IdCodeBlockerAgent.InvalidModel), MemberType = typeof(IdCodeBlockerAgent))]
        public async Task MediateInFlow_GenerateInvalidIdCode_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);
        [Theory]
        [MemberData(nameof(IdTypeBlockerAgent.InvalidModel), MemberType = typeof(IdTypeBlockerAgent))]
        public async Task MediateInFlow_GenerateInvalidIdType_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);
        #endregion
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulRequest_Successful(InputTest inputTest)
        {
            await GenerateSuccess(inputTest);
            var actual = DispatcherMessage.SecondaryBodyBytes?.ConvertToString();
            Assert.NotEmpty(actual.GetJsonStrPropValue("sign"));
            Assert.NotEmpty(actual.GetJsonStrPropValue("blockCheque"));
            SignAssertions(inputTest, actual);
            BlockChequeAssertions(inputTest, actual);
            BlockerAssertions(inputTest, actual);
            BlockerAgentAssertions(inputTest, actual);
        }


        [Fact]
        public async Task MediateInFlow_GenerateInvalidInput_ThrowsException()
        {
            try
            {
                var inputRequest = RandomGenerator.StringMaker.Get();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputRequest);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.Contains(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.ErrorList.Select(e => e.Code));

            }
        }
        #region PRIVATE METHODS
        private void GetApiOptions()
        {
            DispatcherMessage.ApiOptions.Add(ChequeBlockConst.ChakadCertificate, SystemSettings.RequestManagerOptions.MediatorOptions[ChequeBlockConst.ChakadCertificate]);
            DispatcherMessage.ApiOptions.Add(ChequeBlockConst.ChakadUserName, SystemSettings.RequestManagerOptions.MediatorOptions[ChequeBlockConst.ChakadUserName]);
            DispatcherMessage.ApiOptions.Add(ChequeBlockConst.ChakadPassword, SystemSettings.RequestManagerOptions.MediatorOptions[ChequeBlockConst.ChakadPassword]);
        }
        private async Task GenerateInvalidTest(InputTest inputTest)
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
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(errorPath, actual.ErrorList.Select(x => x.ParamPath));
            }
        }
        private string GenerateAuthorizationHeader()
        {
            var auth = $"{DispatcherMessage.ApiOptions[ChequeBlockConst.ChakadUserName]}:{DispatcherMessage.ApiOptions[ChequeBlockConst.ChakadPassword]}";
            return $"{ChequeBlockConst.Basic} {Convert.ToBase64String(auth.ConvertToBytes())}";
        }


        private void CommonSuccessAssertions()
        {
            var authorizationHeader = GenerateAuthorizationHeader();
            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
            Assert.Equal(HttpMethodType.Post, DispatcherMessage.HttpMethod);
            Assert.Equal(ChequeBlockConst.JsonContentType, DispatcherMessage.ContentType);
            Assert.Contains(ChequeBlockConst.Authorization, DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains(authorizationHeader, DispatcherMessage.RequestHeaders[ChequeBlockConst.Authorization]);
            Assert.Contains(ChequeBlockConst.JwsSignature, DispatcherMessage.RequestHeaders.Keys);
        }

        private void BlockChequeAssertions(InputTest inputTest, string actual)
        {
            Assert.NotEmpty(actual.GetJsonStrPropValue("blockCheque"));
            Assert.NotEmpty(actual.GetJsonStrPropValue("blockCheque.blocker"));
            Assert.NotEmpty(actual.GetJsonStrPropValue("blockCheque.blockerAgent"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("BlockCheque.SayadId"), actual.GetJsonStrPropValue("blockCheque.sayadId"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("BlockCheque.ReasonCode"), actual.GetJsonStrPropValue("blockCheque.reasonCode"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("BlockCheque.LetterDate"), actual.GetJsonStrPropValue("blockCheque.letterDate"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("BlockCheque.RequestDate"), actual.GetJsonStrPropValue("blockCheque.requestDate"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("BlockCheque.LetterNumber"), actual.GetJsonStrPropValue("blockCheque.letterNumber"));
        }
        private void BlockerAssertions(InputTest inputTest, string actual)
        {
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("BlockCheque.Blocker.ShahabId"), actual.GetJsonStrPropValue("blockCheque.blocker.shahabId"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("BlockCheque.Blocker.IdCode"), actual.GetJsonStrPropValue("blockCheque.blocker.idCode"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("BlockCheque.Blocker.IdType"), actual.GetJsonStrPropValue("blockCheque.blocker.idType"));
        }
        private void BlockerAgentAssertions(InputTest inputTest, string actual)
        {
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("BlockCheque.BlockerAgent.ShahabId"), actual.GetJsonStrPropValue("blockCheque.blockerAgent.shahabId"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("BlockCheque.BlockerAgent.IdCode"), actual.GetJsonStrPropValue("blockCheque.blockerAgent.idCode"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("BlockCheque.BlockerAgent.IdType"), actual.GetJsonStrPropValue("blockCheque.blockerAgent.idType"));
        }
            private void SignAssertions(InputTest inputTest, string actual)
        {
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Sign.Cms"), actual.GetJsonStrPropValue("sign.cms"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Sign.TokenType"), actual.GetJsonStrPropValue("sign.tokenType"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Sign.SignerOrganizationShahabId"), actual.GetJsonStrPropValue("sign.signerOrganizationShahabId"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Sign.SignDate"), actual.GetJsonStrPropValue("sign.signDate"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Sign.LegalStamp"), actual.GetJsonStrPropValue("sign.legalStamp"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Sign.SigningStatus"), actual.GetJsonStrPropValue("sign.signingStatus"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Sign.SignerShahabId"), actual.GetJsonStrPropValue("sign.signerShahabId"));
        }
        #endregion
    }
}
