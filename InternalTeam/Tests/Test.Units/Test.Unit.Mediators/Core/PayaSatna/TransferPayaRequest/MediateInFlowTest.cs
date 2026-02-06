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
using Test.Unit.Mediators.Core.PayaSatna.TransferPayaRequest.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Core.PayaSatna.TransferPayaRequest.Shared;
using Test.Unit.Mediators.Core.PayaSatna.TransferPayaRequest.Builders.RequestModelBuilder.Properties;
using System.Xml.Linq;

namespace Test.Unit.Mediators.Core.PayaSatna.TransferPayaRequest.Builders
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.TransferPayaRequest.Mediator>
    {
        public MediateInFlowTest()
        {
            FillOptionsData();
        }

        [Theory]
        [MemberData(nameof(OptionalAsyncTrackerId.InFlowValidData), MemberType = typeof(OptionalAsyncTrackerId))]
        public async Task MediateInFlow_ValidData_EmptyOrNullOptionalAsyncTrackerId_Success(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await DispatcherMessage.GetTransactionIdVer02();
                DispatcherMessage.GlobalInputBody = RandomGenerator.IntegerMaker.Get().ToString();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = CommonAssertion();
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("AsyncTrackerId"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "AsyncTrackerId").Select(x => x.Attribute("value")).FirstOrDefault().Value);
                Assert.Equal(string.Empty, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "AsyncTrackerId").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            }
        }

        [Theory]
        [MemberData(nameof(OptionalAddress.InFlowValidData), MemberType = typeof(OptionalAddress))]
        public async Task MediateInFlow_ValidData_EmptyOrNullOptionalAddress_Success(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await DispatcherMessage.GetTransactionIdVer02(Consts.TransactionIdVer02);
                DispatcherMessage.GlobalInputBody = RandomGenerator.IntegerMaker.Get().ToString();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = CommonAssertion();
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Address"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "Address").Select(x => x.Attribute("value")).FirstOrDefault().Value);
                Assert.Equal(string.Empty, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "Address").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            }
        }

        [Theory]
        [MemberData(nameof(OptionalTransactionChannelType.InFlowValidData), MemberType = typeof(OptionalTransactionChannelType))]
        public async Task MediateInFlow_ValidData_EmptyOrNullOptionalTransactionChannelType_Success(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await DispatcherMessage.GetTransactionIdVer02(Consts.TransactionIdVer02);
                DispatcherMessage.GlobalInputBody = RandomGenerator.IntegerMaker.Get().ToString();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = CommonAssertion();
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("TransactionChannelType"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "TransactionChannelType").Select(x => x.Attribute("value")).FirstOrDefault().Value);
                Assert.Equal(string.Empty, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "TransactionChannelType").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            }
        }

        [Theory]
        [MemberData(nameof(OptionalClient.InFlowValidData), MemberType = typeof(OptionalClient))]
        public async Task MediateInFlow_ValidData_EmptyOrNullOptionalClient_Success(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await DispatcherMessage.GetTransactionIdVer02(Consts.TransactionIdVer02);
                DispatcherMessage.GlobalInputBody = RandomGenerator.IntegerMaker.Get().ToString();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = CommonAssertion();
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("OptionalClient"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "OptionalClient").Select(x => x.Attribute("value")).FirstOrDefault().Value);
                Assert.Equal(string.Empty, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "OptionalClient").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            }
        }

        [Theory]
        [MemberData(nameof(OptionalCommissionDepositNumber.InFlowValidData), MemberType = typeof(OptionalCommissionDepositNumber))]
        public async Task MediateInFlow_ValidData_EmptyOrNullOptionalCommissionDepositNumber_Success(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await DispatcherMessage.GetTransactionIdVer02(Consts.TransactionIdVer02);
                DispatcherMessage.GlobalInputBody = RandomGenerator.IntegerMaker.Get().ToString();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = CommonAssertion();
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("OptionalCommissionDepositNumber"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "OptionalCommissionDepositNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
                Assert.Equal(string.Empty, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "OptionalCommissionDepositNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            }
        }

        [Theory]
        [MemberData(nameof(OptionalCurrentBranch.InFlowValidData), MemberType = typeof(OptionalCurrentBranch))]
        public async Task MediateInFlow_ValidData_EmptyOrNullOptionalCurrentBranch_Success(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await DispatcherMessage.GetTransactionIdVer02(Consts.TransactionIdVer02);
                DispatcherMessage.GlobalInputBody = RandomGenerator.IntegerMaker.Get().ToString();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = CommonAssertion();
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("OptionalCurrentBranch"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "OptionalCurrentBranch").Select(x => x.Attribute("value")).FirstOrDefault().Value);
                Assert.Equal(string.Empty, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "OptionalCurrentBranch").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            }
        }
        [Theory]
        [MemberData(nameof(OptionalCustomerNumber.InFlowValidData), MemberType = typeof(OptionalCustomerNumber))]
        public async Task MediateInFlow_ValidData_EmptyOrNullOptionalCustomerNumber_Success(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await DispatcherMessage.GetTransactionIdVer02(Consts.TransactionIdVer02);
                DispatcherMessage.GlobalInputBody = RandomGenerator.IntegerMaker.Get().ToString();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = CommonAssertion();
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("OptionalCustomerNumber"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "OptionalCustomerNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
                Assert.Equal(string.Empty, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "OptionalCustomerNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            }
        }

        [Theory]
        [MemberData(nameof(OptionalDetailType.InFlowValidData), MemberType = typeof(OptionalDetailType))]
        public async Task MediateInFlow_ValidData_OptionalDetailType_Success(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await DispatcherMessage.GetTransactionIdVer02(Consts.TransactionIdVer02);
                DispatcherMessage.GlobalInputBody = RandomGenerator.IntegerMaker.Get().ToString();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = CommonAssertion();
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("OptionalDetailType"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "OptionalDetailType").Select(x => x.Attribute("value")).FirstOrDefault().Value);
                Assert.Equal(string.Empty, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "OptionalDetailType").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            }
        }

        [Theory]
        [MemberData(nameof(OptionalFullName.InFlowValidData), MemberType = typeof(OptionalFullName))]
        public async Task MediateInFlow_ValidData_OptionalFullName_Success(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await DispatcherMessage.GetTransactionIdVer02(Consts.TransactionIdVer02);
                DispatcherMessage.GlobalInputBody = RandomGenerator.IntegerMaker.Get().ToString();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = CommonAssertion();
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("OptionalFullName"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "OptionalFullName").Select(x => x.Attribute("value")).FirstOrDefault().Value);
                Assert.Equal(string.Empty, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "OptionalFullName").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            }
        }

        [Theory]
        [MemberData(nameof(OptionalMobileNumber.InFlowValidData), MemberType = typeof(OptionalMobileNumber))]
        public async Task MediateInFlow_ValidData_OptionalMobileNumber_Success(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await DispatcherMessage.GetTransactionIdVer02(Consts.TransactionIdVer02);
                DispatcherMessage.GlobalInputBody = RandomGenerator.IntegerMaker.Get().ToString();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = CommonAssertion();
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("OptionalMobileNumber"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "OptionalMobileNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
                Assert.Equal(string.Empty, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "OptionalMobileNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            }
        }

        [Theory]
        [MemberData(nameof(OptionalNationalCode.InFlowValidData), MemberType = typeof(OptionalNationalCode))]
        public async Task MediateInFlow_ValidData_OptionalNationalCode_Success(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await DispatcherMessage.GetTransactionIdVer02(Consts.TransactionIdVer02);
                DispatcherMessage.GlobalInputBody = RandomGenerator.IntegerMaker.Get().ToString();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = CommonAssertion();
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Address"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "Address").Select(x => x.Attribute("value")).FirstOrDefault().Value);
                Assert.Equal(string.Empty, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "Address").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            }
        }

        [Theory]
        [MemberData(nameof(OptionalNationality.InFlowValidData), MemberType = typeof(OptionalNationality))]
        public async Task MediateInFlow_ValidData_OptionalNationality_Success(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await DispatcherMessage.GetTransactionIdVer02(Consts.TransactionIdVer02);
                DispatcherMessage.GlobalInputBody = RandomGenerator.IntegerMaker.Get().ToString();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = CommonAssertion();
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("OptionalNationality"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "OptionalNationality").Select(x => x.Attribute("value")).FirstOrDefault().Value);
                Assert.Equal(string.Empty, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "OptionalNationality").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            }
        }

        [Theory]
        [MemberData(nameof(OptionalPassword.InFlowValidData), MemberType = typeof(OptionalPassword))]
        public async Task MediateInFlow_ValidData_OptionalNationalCodeOptionalPassword_Success(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await DispatcherMessage.GetTransactionIdVer02(Consts.TransactionIdVer02);
                DispatcherMessage.GlobalInputBody = RandomGenerator.IntegerMaker.Get().ToString();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = CommonAssertion();
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("OptionalPassword"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "OptionalPassword").Select(x => x.Attribute("value")).FirstOrDefault().Value);
                Assert.Equal(string.Empty, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "OptionalPassword").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            }
        }

        [Theory]
        [MemberData(nameof(OptionalPhoneNumber.InFlowValidData), MemberType = typeof(OptionalPhoneNumber))]
        public async Task MediateInFlow_ValidData_OptionalPhoneNumber_Success(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await DispatcherMessage.GetTransactionIdVer02(Consts.TransactionIdVer02);
                DispatcherMessage.GlobalInputBody = RandomGenerator.IntegerMaker.Get().ToString();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = CommonAssertion();
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("OptionalPhoneNumber"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "OptionalPhoneNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
                Assert.Equal(string.Empty, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "OptionalPhoneNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            }
        }

        [Theory]
        [MemberData(nameof(OptionalPostalCode.InFlowValidData), MemberType = typeof(OptionalPostalCode))]
        public async Task MediateInFlow_ValidData_OptionalPostalCode_Success(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await DispatcherMessage.GetTransactionIdVer02(Consts.TransactionIdVer02);
                DispatcherMessage.GlobalInputBody = RandomGenerator.IntegerMaker.Get().ToString();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = CommonAssertion();
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("OptionalPostalCode"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "OptionalPostalCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);
                Assert.Equal(string.Empty, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "OptionalPostalCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            }
        }

        [Theory]
        [MemberData(nameof(OptionalSenderReturnDepositNumber.InFlowValidData), MemberType = typeof(OptionalSenderReturnDepositNumber))]
        public async Task MediateInFlow_ValidData_OptionalSenderReturnDepositNumber_Success(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await DispatcherMessage.GetTransactionIdVer02(Consts.TransactionIdVer02);
                DispatcherMessage.GlobalInputBody = RandomGenerator.IntegerMaker.Get().ToString();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = CommonAssertion();
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("OptionalSenderReturnDepositNumber"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "OptionalSenderReturnDepositNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
                Assert.Equal(string.Empty, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "OptionalSenderReturnDepositNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            }
        }

        [Theory]
        [MemberData(nameof(OptionalSentToCentralBankIban.InFlowValidData), MemberType = typeof(OptionalSentToCentralBankIban))]
        public async Task MediateInFlow_ValidData_OptionalSentToCentralBankIban_Success(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await DispatcherMessage.GetTransactionIdVer02(Consts.TransactionIdVer02);
                DispatcherMessage.GlobalInputBody = RandomGenerator.IntegerMaker.Get().ToString();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = CommonAssertion();
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("OptionalSentToCentralBankIban"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "OptionalSentToCentralBankIban").Select(x => x.Attribute("value")).FirstOrDefault().Value);
                Assert.Equal(string.Empty, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "OptionalSentToCentralBankIban").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            }
        }

        [Theory]
        [MemberData(nameof(OptionalShahabCode.InFlowValidData), MemberType = typeof(OptionalShahabCode))]
        public async Task MediateInFlow_ValidData_OptionalShahabCode_Success(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await DispatcherMessage.GetTransactionIdVer02(Consts.TransactionIdVer02);
                DispatcherMessage.GlobalInputBody = RandomGenerator.IntegerMaker.Get().ToString();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = CommonAssertion();
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("OptionalShahabCode"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "OptionalShahabCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);
                Assert.Equal(string.Empty, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "OptionalShahabCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            }
        }

        [Theory]
        [MemberData(nameof(OptionalSourceDepNum.InFlowValidData), MemberType = typeof(OptionalSourceDepNum))]
        public async Task MediateInFlow_ValidData_OptionalSourceDepNum_Success(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await DispatcherMessage.GetTransactionIdVer02(Consts.TransactionIdVer02);
                DispatcherMessage.GlobalInputBody = RandomGenerator.IntegerMaker.Get().ToString();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = CommonAssertion();
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("OptionalSourceDepNum"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "OptionalSourceDepNum").Select(x => x.Attribute("value")).FirstOrDefault().Value);
                Assert.Equal(string.Empty, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "OptionalSourceDepNum").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            }
        }

        [Theory]
        [MemberData(nameof(OptionalTransactionBillNumber.InFlowValidData), MemberType = typeof(OptionalTransactionBillNumber))]
        public async Task MediateInFlow_ValidData_OptionalTransactionBillNumber_Success(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await DispatcherMessage.GetTransactionIdVer02(Consts.TransactionIdVer02);
                DispatcherMessage.GlobalInputBody = RandomGenerator.IntegerMaker.Get().ToString();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = CommonAssertion();
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("OptionalTransactionBillNumber"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "OptionalTransactionBillNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
                Assert.Equal(string.Empty, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "OptionalTransactionBillNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            }
        }

        [Theory]
        [MemberData(nameof(OptionalSourceTMBillNumber.InFlowValidData), MemberType = typeof(OptionalSourceTMBillNumber))]
        public async Task MediateInFlow_ValidData_OptionalSourceTMBillNumber_Success(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await DispatcherMessage.GetTransactionIdVer02(Consts.TransactionIdVer02);
                DispatcherMessage.GlobalInputBody = RandomGenerator.IntegerMaker.Get().ToString();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = CommonAssertion();
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("OptionalSourceTMBillNumber"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "OptionalSourceTMBillNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
                Assert.Equal(string.Empty, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "OptionalSourceTMBillNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            }
        }

        [Theory]
        [MemberData(nameof(OptionalSrcComment.InFlowValidData), MemberType = typeof(OptionalSrcComment))]
        public async Task MediateInFlow_ValidData_OptionalSrcComment_Success(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await DispatcherMessage.GetTransactionIdVer02(Consts.TransactionIdVer02);
                DispatcherMessage.GlobalInputBody = RandomGenerator.IntegerMaker.Get().ToString();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = CommonAssertion();
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("OptionalSrcComment"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "OptionalSrcComment").Select(x => x.Attribute("value")).FirstOrDefault().Value);
                Assert.Equal(string.Empty, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "OptionalSrcComment").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            }
        }

        [Theory]
        [MemberData(nameof(OptionalUserName.InFlowValidData), MemberType = typeof(OptionalUserName))]
        public async Task MediateInFlow_ValidData_OptionalUserName_Success(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await DispatcherMessage.GetTransactionIdVer02(Consts.TransactionIdVer02);
                DispatcherMessage.GlobalInputBody = RandomGenerator.IntegerMaker.Get().ToString();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = CommonAssertion();
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("OptionalUserName"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "OptionalUserName").Select(x => x.Attribute("value")).FirstOrDefault().Value);
                Assert.Equal(string.Empty, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "OptionalUserName").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            }
        }

        [Theory]
        [MemberData(nameof(Description.InFlowInvalidData), MemberType = typeof(Description))]
        public async Task MediateInFlow_GenerateInvalidDataFormatDescription_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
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

        [Theory]
        [MemberData(nameof(DestinationIban.InFlowInvalidData), MemberType = typeof(DestinationIban))]
        public async Task MediateInFlow_GenerateInvalidDataFormatDestinationIban_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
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

        [Theory]
        [MemberData(nameof(RecieverFullName.InFlowInvalidData), MemberType = typeof(RecieverFullName))]
        public async Task MediateInFlow_GenerateInvalidDataFormatRecieverFullName_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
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

        [Theory]
        [MemberData(nameof(Reversible.InFlowInvalidData), MemberType = typeof(Reversible))]
        public async Task MediateInFlow_GenerateInvalidDataFormatReversible_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (actual.ErrorList != null && !string.IsNullOrEmpty(errorPath))
                {
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                    Assert.NotEmpty(actual.ErrorList?.Select(e => e.Code).Intersect(inputTest.RsCode));
                }
            }
        }

        [Theory]
        [MemberData(nameof(TransactionDate.InFlowInvalidData), MemberType = typeof(TransactionDate))]
        public async Task MediateInFlow_GenerateInvalidDataFormatTransactionDate_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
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

        [Theory]
        [MemberData(nameof(Amount.InFlowInValidData), MemberType = typeof(Amount))]
        public async Task MediateInFlow_InValidData_EmptyOrNullAmount_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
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

        [Theory]
        [MemberData(nameof(IsAutoVerify.InFlowInValidData), MemberType = typeof(IsAutoVerify))]
        public async Task MediateInFlow_InValidData_EmptyOrNullIsAutoVerify_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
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

        [Theory]
        [MemberData(nameof(TransactionId.InFlowInvalidData), MemberType = typeof(TransactionId))]
        public async Task MediateInFlow_GenerateInvalidDataFormatTransactionId_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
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

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidData_Success(InputTest inputTest)
        {
            string asyncTrackerIdHeader = inputTest.RequestBody.GetJsonStrPropValue("AsyncTrackerId");
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            await DispatcherMessage.GetTransactionIdVer02();
            DispatcherMessage.RequestHeaders.Add("AsyncTrackerId", new[] { asyncTrackerIdHeader });
            DispatcherMessage.GlobalInputBody = RandomGenerator.IntegerMaker.Get().ToString();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.X_Www_Form_Urlencoded_Content);
            Assert.Equal(Consts.UrlEncodedContentType, DispatcherMessage.ContentType);
            var actual = DispatcherMessage.X_Www_Form_Urlencoded_Content.LoadXml();

            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("detailType"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "detailType").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Amount"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "amount").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("TransactionBillNumber"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "transactionBillNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("DestinationIban"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "destIBAN").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("RecieverFullName"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "receiverName").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("TransactionDate"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "dueDate").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("SourceDepNum"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "sourceDepositNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("SrcComment"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "srcComment").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("DestComment"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "destComment").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("TransactionId"), actual.Element("usecases").Element("usecase").Attribute("transactionId").Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("NationalCode"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "melliCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("PhoneNumber"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "phoneNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("MobileNumber"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "mobileNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Address"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "address").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("CommissionDepositNumber"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "commissionDepositNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("DestBankCode"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "destBankCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("DetailType"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "detailType").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("CustomerNumber"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "customerNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("SourceTMBillNumber"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "sourceTMBillNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("SenderReturnDepositNumber"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "senderReturnDepositNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("UserName"), actual.Elements("usecases").Select(x => x.Attribute("username").Value).FirstOrDefault());
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Password"), actual.Elements("usecases").Select(x => x.Attribute("password").Value).FirstOrDefault());
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("CurrentBranch"), actual.Elements("usecases").Select(x => x.Attribute("currentBranch").Value).FirstOrDefault());
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Client"), actual.Elements("usecases").Select(x => x.Attribute("client").Value).FirstOrDefault());
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("FullName"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "fullName").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("ShahabCode"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "shahabCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("PostalCode"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "postalCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Nationality"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "nationality").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("SentToCentralBankIban"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "sentToCentralBankIban").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("IsFromBox"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "isFromBox").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("AsyncTrackerId"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "asyncTrackerId").Select(x => x.Attribute("value")).FirstOrDefault().Value);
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

        private XElement CommonAssertion()
        {
            Assert.NotEmpty(DispatcherMessage.X_Www_Form_Urlencoded_Content);
            Assert.Equal(Consts.ContentType, DispatcherMessage.ContentType);
            var actual = DispatcherMessage.X_Www_Form_Urlencoded_Content.LoadXml();
            return actual;
        }
        #endregion
    }
}