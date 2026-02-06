using Xunit;
using System;
using System.Linq;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Core.Cheque.RevokElectronicCheque.Builders.RequestModelBuilder;
using System.Collections.Generic;
using Test.Unit.Mediators.Core.Cheque.RevokElectronicCheque.Builders.RequestModelBuilder.Properties;
using System.Xml.Linq;

namespace Test.Unit.Mediators.Core.Cheque.RevokElectronicCheque
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.In.Core.RevokElectronicCheque.Mediator>
    {
        public MediateInFlowTest()
        {
            FillOptionsData();
        }
        [Theory]
        [MemberData(nameof(CertificateProfileTypeId.InvalidData), MemberType = typeof(CertificateProfileTypeId))]
        public async Task MediateInFlow_GenerateInvalidCertificateProfileTypeId_ThrowsException(InputTest inputTest)
        {
            CommonAsserationForFailed(inputTest);
        }
        [Theory]
        [MemberData(nameof(Holder.InvalidData), MemberType = typeof(Holder))]
        public async Task MediateInFlow_GenerateInvalidHolder_ThrowsException(InputTest inputTest)
        {
            CommonAsserationForFailed(inputTest);
        }
        [Theory]
        [MemberData(nameof(ChequeMedia.InvalidData), MemberType = typeof(ChequeMedia))]
        public async Task MediateInFlow_GenerateInvalidChequeMedia_ThrowsException(InputTest inputTest)
        {
            CommonAsserationForFailed(inputTest);
        }
        [Theory]
        [MemberData(nameof(Owner.InvalidData), MemberType = typeof(Owner))]
        public async Task MediateInFlow_GenerateInvalidOwner_ThrowsException(InputTest inputTest)
        {
            CommonAsserationForFailed(inputTest);
        }
        [Theory]
        [MemberData(nameof(RevokeDate.InvalidData), MemberType = typeof(RevokeDate))]
        public async Task MediateInFlow_GenerateInvalidRevokeDate_ThrowsException(InputTest inputTest)
        {

            CommonAsserationForFailed(inputTest);
        }
        [Theory]
        [MemberData(nameof(SayadId.InvalidData), MemberType = typeof(SayadId))]
        public async Task MediateInFlow_GenerateInvalidSayadId_ThrowsException(InputTest inputTest)
        {
            await CommonAsserationForFailed(inputTest);
        }
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateEmptyHeader_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.True(false);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.Equal(actual.ErrorList.Select(e => e.Code).FirstOrDefault(), RsCodeResource.NoValueHasBeenSentForTheMandatoryInputParameter.ToSafeInt());
            }
        }
        [Theory]
        [MemberData(nameof(OptionalCertificateAlias.InFlowValidData), MemberType = typeof(OptionalCertificateAlias))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullOptionalCertificateAlias_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            GenerateHeader();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            CommonAssertion(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalChallengeCode.InFlowValidData), MemberType = typeof(OptionalChallengeCode))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullOptionalChallengeCode_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            GenerateHeader();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            CommonAssertion(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalRevokerIdCode.InFlowValidData), MemberType = typeof(OptionalRevokerIdCode))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullOptionalRevokerIdCode_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            GenerateHeader();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            CommonAssertion(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalRevokerIdentifierType.InFlowValidData), MemberType = typeof(OptionalRevokerIdentifierType))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullOptionalRevokerIdentifierType_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            GenerateHeader();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            CommonAssertion(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalRevokerShahabId.InFlowValidData), MemberType = typeof(OptionalRevokerShahabId))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullOptionalRevokerShahabId_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            GenerateHeader();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            CommonAssertion(inputTest);
        }
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidData_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            GenerateHeader();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.X_Www_Form_Urlencoded_Content);
            Assert.Equal("application/x-www-form-urlencoded", DispatcherMessage.ContentType);

            CommonAssertion(inputTest);

        }
        #region PrivateMethods
        private async Task CommonAsserationForFailed(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.True(false);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        private void GenerateHeader()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.RequestHeaders["accessToken"] = new[] { RandomGenerator.StringMaker.Get() };
        }
        private XElement CommonAssertion(InputTest inputTest)
        {
            var actual = DispatcherMessage.X_Www_Form_Urlencoded_Content.LoadXml();
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"], actual.Elements("usecases").Select(x => x.Attribute("username").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"], actual.Elements("usecases").Select(x => x.Attribute("password").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"], actual.Elements("usecases").Select(x => x.Attribute("currentBranch").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"], actual.Elements("usecases").Select(x => x.Attribute("ip").Value).FirstOrDefault());
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("SayadId"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "sayadSerialNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("ChequeMedia"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "chequeMedia").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("RevokeDate"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "revokeDate").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("RevokerShahabId"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "revokerShahabId").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("RevokerIdCode"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "revokerIdCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("RevokerIdentifierType"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "revokerIdentifierType").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("ChallengeCode"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "challengeCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("TokenType"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "tokenType").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Owner"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "owner").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Holder"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "holder").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("CertificateProfileTypeId"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "certificateProfileTypeId").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("CertificateAlias"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "certificateAlias").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("SerialNo"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "serialNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            return actual;
        }
        private void FillOptionsData()
        {
            DispatcherMessage.ApiOptions = new Dictionary<string, string>
            {
                {"CoreHttpUsecaseRunnerUsername",RandomGenerator.StringMaker.Get()},
                {"CoreHttpUsecaseRunnerPassword",RandomGenerator.StringMaker.Get()},
                {"CoreHttpUsecaseRunnerCurrentBranch",RandomGenerator.StringMaker.Get()},
                {"CoreHttpUsecaseRunnerIP",RandomGenerator.StringMaker.Get()},
             };
        }
        #endregion
    }
}

