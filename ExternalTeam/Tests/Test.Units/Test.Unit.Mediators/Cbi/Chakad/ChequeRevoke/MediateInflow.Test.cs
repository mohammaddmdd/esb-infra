using Mediator.Ex.Chakad.ChequeRevoke.Shared;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Options;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Chakad.ChequeRevoke.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.Chakad.ChequeRevoke.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Cbi.Chakad.ChequeRevoke.Builders.RequestModelBuilder.Properties.RevokeChequeProperties;
using Test.Unit.Mediators.Cbi.Chakad.ChequeRevoke.Builders.RequestModelBuilder.Properties.SignProperties;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeRevoke
{
    public class MediateInflowTest : MediatorInitializer<Mediator.Ex.Chakad.ChequeRevoke.Mediator>
    {
        public MediateInflowTest()
        {
            FillOptionsData();
        }        

        [Theory]
        [MemberData(nameof(RevokerCheque.InvalidModel), MemberType = typeof(RevokerCheque))]
        public async Task MediateInFlow_GenerateInvalidRevokeCheque_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(Sign.ValidModels), MemberType = typeof(Sign))]
        public async Task MediateInFlow_GenerateValidSign_ThrowsSuccess(InputTest inputTest) => await GenerateValidTest(inputTest);

        [Theory]
        [MemberData(nameof(SayadId.InvalidModel), MemberType = typeof(SayadId))]
        public async Task MediateInFlow_GenerateInvalidSayadId_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(Revoker.InvalidModel), MemberType = typeof(Revoker))]
        public async Task MediateInFlow_GenerateInvalidRevoker_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(RevokerAgent.ValidModels), MemberType = typeof(RevokerAgent))]
        public async Task MediateInFlow_GenerateValidRevokerAgent_ThrowsSuccess(InputTest inputTest) => await GenerateValidTest(inputTest);

        [Theory]
        [MemberData(nameof(RevokerDate.InvalidModel), MemberType = typeof(RevokerDate))]
        public async Task MediateInFlow_GenerateInvalidRevokeDate_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(Builders.RequestModelBuilder.Properties.RevokerProperties.ShahabId.InvalidModel), MemberType = typeof(Builders.RequestModelBuilder.Properties.RevokerProperties.ShahabId))]
        public async Task MediateInFlow_GenerateInvalidRevokerShahabId_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(Builders.RequestModelBuilder.Properties.RevokerProperties.IdCode.InvalidModel), MemberType = typeof(Builders.RequestModelBuilder.Properties.RevokerProperties.IdCode))]
        public async Task MediateInFlow_GenerateInvalidRevokerIdCode_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(Builders.RequestModelBuilder.Properties.RevokerProperties.IdType.InvalidModel), MemberType = typeof(Builders.RequestModelBuilder.Properties.RevokerProperties.IdType))]
        public async Task MediateInFlow_GenerateInvalidRevokerIdType_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(Builders.RequestModelBuilder.Properties.RevokerAgentProperties.ShahabId.InvalidModel), MemberType = typeof(Builders.RequestModelBuilder.Properties.RevokerAgentProperties.ShahabId))]
        public async Task MediateInFlow_GenerateInvalidRevokerAgentShahabId_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(Builders.RequestModelBuilder.Properties.RevokerAgentProperties.IdCode.InvalidModel), MemberType = typeof(Builders.RequestModelBuilder.Properties.RevokerAgentProperties.IdCode))]
        public async Task MediateInFlow_GenerateInvalidRevokerAgentIdCode_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(Builders.RequestModelBuilder.Properties.RevokerAgentProperties.IdType.InvalidModel), MemberType = typeof(Builders.RequestModelBuilder.Properties.RevokerAgentProperties.IdType))]
        public async Task MediateInFlow_GenerateInvalidRevokerAgentIdType_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(Cms.ValidModels), MemberType = typeof(Cms))]
        public async Task MediateInFlow_GenerateValidCms_ThrowsSuccess(InputTest inputTest) => await GenerateValidTest(inputTest);

        [Theory]
        [MemberData(nameof(SigningStatus.InValidModels), MemberType = typeof(SigningStatus))]
        public async Task MediateInFlow_GenerateValidSigningStatus_ThrowsSuccess(InputTest inputTest) => await GenerateInvalidTest(inputTest);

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
        [MemberData(nameof(SignerOrganizationShahabId.ValidModels), MemberType = typeof(SignerOrganizationShahabId))]
        public async Task MediateInFlow_GenerateValidSignerOrganizationShahabId_ThrowsSuccess(InputTest inputTest) => await GenerateValidTest(inputTest);

        [Theory]
        [MemberData(nameof(LegalStamp.InvalidModel), MemberType = typeof(LegalStamp))]
        public async Task MediateInFlow_GenerateInvalidLegalStamp_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(SignDate.InvalidModel), MemberType = typeof(SignDate))]
        public async Task MediateInFlow_GenerateInvalidSignDate_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(SignDate.ValidModels), MemberType = typeof(SignDate))]
        public async Task MediateInFlow_GenerateValidSignDate_ThrowsException(InputTest inputTest) => await GenerateValidTest(inputTest);       

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest) => await GenerateValidTest(inputTest);
        

        #region PrivateMethods

        private void FillOptionsData()
        {
            DispatcherMessage.RequestHeaders.Add("requestTraceId", new string[] { RandomGenerator.StringMaker.Get() });
            DispatcherMessage.SetExtraValue(ChequeRevokeConsts.Payload, "HeaderCalculatorResult");
            DispatcherMessage.ApiOptions.Add(ChequeRevokeConsts.ChakadCertificate, SystemSettings.RequestManagerOptions.MediatorOptions[ChequeRevokeConsts.ChakadCertificate]);
            DispatcherMessage.ApiOptions.Add(ChequeRevokeConsts.ChakadUserName, SystemSettings.RequestManagerOptions.MediatorOptions[ChequeRevokeConsts.ChakadUserName]);
            DispatcherMessage.ApiOptions.Add(ChequeRevokeConsts.ChakadPassword, SystemSettings.RequestManagerOptions.MediatorOptions[ChequeRevokeConsts.ChakadPassword]);

        }

        private string GenerateAuth()
        {
            var auth = $"{DispatcherMessage.ApiOptions[ChequeRevokeConsts.ChakadUserName]}:{DispatcherMessage.ApiOptions[ChequeRevokeConsts.ChakadPassword]}";
            var authorization = $"{ChequeRevokeConsts.Basic} {Convert.ToBase64String(auth.ConvertToBytes())}";
            return authorization;
        }

        private async Task GenerateValidTest(InputTest inputTest)
        {
            var inputRequest = $"";
            if (string.IsNullOrWhiteSpace(inputRequest))
                inputRequest = inputTest.RequestBody;

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputRequest);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
            Assert.Equal(HttpMethodType.Post, DispatcherMessage.HttpMethod);
            Assert.Equal(ChequeRevokeConsts.JsonContentType, DispatcherMessage.ContentType);
            Assert.Contains(ChequeRevokeConsts.Authorization, DispatcherMessage.RequestHeaders.Keys);
            Assert.Equal(GenerateAuth(), DispatcherMessage.RequestHeaders.FirstOrDefault(a => a.Key == ChequeRevokeConsts.Authorization).Value[0]);
            Assert.Contains(ChequeRevokeConsts.JwsSignature, DispatcherMessage.RequestHeaders.Keys);
            Assert.True(DispatcherMessage.IsSuccessStatusCode);
            Assert.Contains("requestTraceId", DispatcherMessage.RequestHeaders.Keys);

            var actual = DispatcherMessage.SecondaryBodyBytes?.ConvertToString();

            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("sayadId"), actual.GetJsonStrPropValue("sayadId"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("ShahabId"), actual.GetJsonStrPropValue("ShahabId"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("idCode"), actual.GetJsonStrPropValue("idCode"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("idType"), actual.GetJsonStrPropValue("idType"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("revokeDate"), actual.GetJsonStrPropValue("revokeDate"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("cms"), actual.GetJsonStrPropValue("cms"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("signingStatus"), actual.GetJsonStrPropValue("signingStatus"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("signerShahabId"), actual.GetJsonStrPropValue("signerShahabId"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("tokenType"), actual.GetJsonStrPropValue("tokenType"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("signerOrganizationShahabId"), actual.GetJsonStrPropValue("signerOrganizationShahabId"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("legalStamp"), actual.GetJsonStrPropValue("legalStamp"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("signDate"), actual.GetJsonStrPropValue("signDate"));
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
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
            }
        }

        #endregion
    }
}
