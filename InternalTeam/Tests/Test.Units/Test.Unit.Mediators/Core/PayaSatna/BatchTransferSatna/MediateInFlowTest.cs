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
using Test.Unit.Mediators.Core.PayaSatna.BatchTransferSatna.Models;
using Test.Unit.Mediators.Core.PayaSatna.BatchTransferSatna.Shared;
using Test.Unit.Mediators.Core.PayaSatna.BatchTransferSatna.Builders.RequestModelBuilder.Properties;
using System.Xml.Linq;
using Test.Unit.Mediators.Core.PayaSatna.BatchTransferSatna.Builders.RequestModelBuilder;

namespace Test.Unit.Mediators.Core.PayaSatna.BatchTransferSatna
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.In.Core.BatchTransferSatna.Mediator>
    {
        public MediateInFlowTest()
        {
            FillOptionsData();
        }

        [Theory]
        [MemberData(nameof(FileContent.InvalidData), MemberType = typeof(FileContent))]
        public async Task MediateInFlow_InvalidFileContent_ThrowsException(InputTest inputTest)
        {
            await RunTestWithInvalidInput(inputTest);
        }

        [Theory]
        [MemberData(nameof(FileUniqueIdentifier.InvalidData), MemberType = typeof(FileUniqueIdentifier))]
        public async Task MediateInFlow_InvalidFileUniqueIdentifier_ThrowsException(InputTest inputTest)
        {
            await RunTestWithInvalidInput(inputTest);
        }

        [Theory]
        [MemberData(nameof(TransactionId.InvalidData), MemberType = typeof(TransactionId))]
        public async Task MediateInFlow_InvalidTransactionId_ThrowsException(InputTest inputTest)
        {
            await RunTestWithInvalidInput(inputTest);
        }

        [Theory]
        [MemberData(nameof(SenderDepositNumber.InvalidData), MemberType = typeof(SenderDepositNumber))]
        public async Task MediateInFlow_InvalidSenderDepositNumber_ThrowsException(InputTest inputTest)
        {
            await RunTestWithInvalidInput(inputTest);
        }

        [Theory]
        [MemberData(nameof(OptionalDetailType.InvalidData), MemberType = typeof(OptionalDetailType))]
        public async Task MediateInFlow_NullOrEmptyDetailType_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            RunTestWithValidInput(inputTest);
        }

        [Theory]
        [MemberData(nameof(OptionalCommissionDepositNumber.InvalidData), MemberType = typeof(OptionalCommissionDepositNumber))]
        public async Task MediateInFlow_NullOrEmptyCommissionDepositNumber_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            RunTestWithValidInput(inputTest);
        }

        [Theory]
        [MemberData(nameof(OptionalSenderCustomerNumber.InvalidData), MemberType = typeof(OptionalSenderCustomerNumber))]
        public async Task MediateInFlow_NullOrEmptySenderCustomerNumber_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            RunTestWithValidInput(inputTest);
        }

        [Theory]
        [MemberData(nameof(OptionalAsyncTrackerId.InvalidData), MemberType = typeof(OptionalAsyncTrackerId))]
        public async Task MediateInFlow_NullOrEmptyAsyncTrackerId_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            RunTestWithValidInput(inputTest);
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidData_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = RunTestWithValidInput(inputTest);
            var expected = inputTest.RequestBody.JsonDeserialize<InputRequestModelTest>();
            Assert.Equal(expected.FileContent, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "fileContent").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(expected.FileUniqueIdentifier, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "fileUniqueIdentifier").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(expected.DetailType, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "detailType").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(expected.CommissionDepositNumber, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "commissionDepositNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(expected.SenderDepositNumber, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "senderDepositNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(expected.SenderCustomerNumber, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "senderCustomerNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
        }

        #region PrivateMethods
        private void FillOptionsData()
        {
            DispatcherMessage.ApiOptions = new Dictionary<string, string>
            {
                { Consts.CoreUsername,RandomGenerator.StringMaker.Get()},
                { Consts.CorePassword,RandomGenerator.StringMaker.Get()},
                { Consts.CoreIP,RandomGenerator.StringMaker.Get()},
                { Consts.CoreCurrentBranch,RandomGenerator.StringMaker.Get()},
             };
        }

        private async Task RunTestWithInvalidInput(InputTest inputTest)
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

        private XElement RunTestWithValidInput(InputTest inputTest)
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