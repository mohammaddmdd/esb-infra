using Xunit;
using System;
using System.Linq;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using System.Collections.Generic;
using Test.Unit.Mediators.Core.PayaSatna.BatchTransferPaya.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Core.PayaSatna.BatchTransferPaya.Builders.RequestModelBuilder.Properties;
using System.Xml.Linq;
using Microsoft.AspNetCore.Components.Forms;

namespace Test.Unit.Mediators.Core.PayaSatna.BatchTransferPaya
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Core.BatchTransferPaya.Mediator>
    {
        public MediateInFlowTest()
        {
            FillOptionsData();
        }

        [Theory]
        [MemberData(nameof(OptionalAsyncTrackerId.InFlowValidData), MemberType = typeof(OptionalAsyncTrackerId))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullOptionalAsyncTrackerId_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            CommonAssertionWhenDataIsValid(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalIsRegisterDuplicateFileEnable.InFlowValidData), MemberType = typeof(OptionalIsRegisterDuplicateFileEnable))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullOptionalIsRegisterDuplicateFileEnable_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            CommonAssertionWhenDataIsValid(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalTransferMoneyBillNumber.InFlowValidData), MemberType = typeof(OptionalTransferMoneyBillNumber))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullOptionalTransferMoneyBillNumber_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            CommonAssertionWhenDataIsValid(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalDetailType.InFlowValidData), MemberType = typeof(OptionalDetailType))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullOptionalDetailType_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            CommonAssertionWhenDataIsValid(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalCommissionDepositNumber.InFlowValidData), MemberType = typeof(OptionalCommissionDepositNumber))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullOptionalCommissionDepositNumber_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            CommonAssertionWhenDataIsValid(inputTest);
        }

        [Theory]
        [MemberData(nameof(FileContent.InFlowInValidData), MemberType = typeof(FileContent))]
        public async Task MediateInFlow_GenerateInvalidFileContent_ThrowsException(InputTest inputTest)
        {
            CommonAssertionWhenDataIsInvalid(inputTest);
        }
        [Theory]
        [MemberData(nameof(FileUniqueIdentifier.InFlowInValidData), MemberType = typeof(FileUniqueIdentifier))]
        public async Task MediateInFlow_GenerateInvalidFileUniqueIdentifier_ThrowsException(InputTest inputTest)
        {
            CommonAssertionWhenDataIsInvalid(inputTest);
        }
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateInvalidDataInApiOptions_ThrowsException(InputTest inputTest)
        {
            DispatcherMessage.ApiOptions = new Dictionary<string, string>
            {
                {"MaxPayaItemAllowed","2" }
             };
            CommonAssertionWhenDataIsInvalid(inputTest);
        }
        [Theory]
        [MemberData(nameof(TransactionId.InFlowInValidData), MemberType = typeof(TransactionId))]
        public async Task MediateInFlow_GenerateInvalidTransactionId_ThrowsException(InputTest inputTest)
        {
            await CommonAssertionWhenDataIsInvalid(inputTest);
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidData_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = CommonAssertionWhenDataIsValid(inputTest);
            Assert.Equal(string.Empty, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "asyncTrackerId").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(string.Empty, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "isRegisterDuplicateFileEnable").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal("*1", actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "transferMoneyBillNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(string.Empty, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "detailType").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(string.Empty, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "commissionDepositNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);

        }
        #region PrivateMethods
        private void FillOptionsData()
        {
            DispatcherMessage.ApiOptions = new Dictionary<string, string>
            {
                {"CoreHttpUsecaseRunnerUsername",RandomGenerator.StringMaker.Get()},
                {"CoreHttpUsecaseRunnerPassword",RandomGenerator.StringMaker.Get()},
                {"CoreHttpUsecaseRunnerIP",RandomGenerator.StringMaker.Get()},
                {"CoreHttpUsecaseRunnerCurrentBranch",RandomGenerator.StringMaker.Get()},
                {"MaxPayaItemAllowed",RandomGenerator.StringMaker.GetNumeric(5) }
             };
        }
        private async Task CommonAssertionWhenDataIsInvalid(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.True(false);
            }
            catch (Exception exception)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(exception, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                {
                    Assert.Contains(actual.ErrorList, error => error.ParamPath.Equals(errorPath));
                }
                Assert.NotEmpty(actual.ErrorList.Select(error => error.Code).Intersect(inputTest.RsCode));
            }
        }
        private XElement CommonAssertionWhenDataIsValid(InputTest inputTest)
        {
            Assert.NotEmpty(DispatcherMessage.X_Www_Form_Urlencoded_Content);
            Assert.Equal("application/x-www-form-urlencoded", DispatcherMessage.ContentType);
            var actual = DispatcherMessage.X_Www_Form_Urlencoded_Content.LoadXml();
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"], actual.Elements("usecases").Select(x => x.Attribute("ip").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"], actual.Elements("usecases").Select(x => x.Attribute("username").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"], actual.Elements("usecases").Select(x => x.Attribute("password").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"], actual.Elements("usecases").Select(x => x.Attribute("currentBranch").Value).FirstOrDefault());
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("FileContent"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "fileContent").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("FileUniqueIdentifier"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "fileUniqueIdentifier").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("TransactionId"), actual.Element("usecases").Elements("usecase").Select(x => x.Attribute("transactionId").Value).FirstOrDefault());
            return actual;
        }
        #endregion
    }
}
