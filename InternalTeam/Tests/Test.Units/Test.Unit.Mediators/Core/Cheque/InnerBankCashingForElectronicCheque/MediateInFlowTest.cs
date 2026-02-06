using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Cheque.InnerBankCashingForElectronicCheque.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Core.Cheque.InnerBankCashingForElectronicCheque.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Core.Cheque.InnerBankCashingForElectronicCheque.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Cheque.InnerBankCashingForElectronicCheque
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.In.Core.InnerBankCashingForElectronicCheque.Mediator>
    {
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

        private async Task RunTestWithValidInput(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            DispatcherMessage.ApiOptions = new Dictionary<string, string>
            {
                { "CoreHttpUsecaseRunnerUsername", RandomGenerator.StringMaker.Get() },
                { "CoreHttpUsecaseRunnerPassword", RandomGenerator.StringMaker.Get() },
                { "CoreHttpUsecaseRunnerIP", RandomGenerator.StringMaker.Get() },
                { "CoreHttpUsecaseRunnerCurrentBranch", RandomGenerator.StringMaker.GetNumeric(3) }
            };

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.X_Www_Form_Urlencoded_Content);
            var actual = await DispatcherMessage.X_Www_Form_Urlencoded_Content.XmlDeserialize<OutputRequestModelTest>();
            var expected = inputTest.RequestBody.JsonDeserialize<InputRequestModelTest>();

            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"], actual.Usecases.Username);
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"], actual.Usecases.Password);
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"], actual.Usecases.Ip);
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"], actual.Usecases.CurrentBranch);
            Assert.Equal(expected.SayadId, actual.Usecases.Usecase.Parameter.Single(p => p.Key == "sayadSerialNumber").Value);
            Assert.Equal(expected.SerialNo, actual.Usecases.Usecase.Parameter.Single(p => p.Key == "serialNumber").Value);
            Assert.Equal(expected.FromIban, actual.Usecases.Usecase.Parameter.Single(p => p.Key == "fromDepositNumber").Value);
            Assert.Equal(expected.CashingAmount.ToSafeString(), actual.Usecases.Usecase.Parameter.Single(p => p.Key == "cashingAmount").Value);
            Assert.Equal(expected.CashingDueDate, actual.Usecases.Usecase.Parameter.Single(p => p.Key == "cashingDueDate").Value);
            Assert.Equal(expected.ChequeType.ToSafeString(), actual.Usecases.Usecase.Parameter.Single(p => p.Key == "chequeType").Value);
            Assert.Equal(expected.ChequeMedia.ToSafeString(), actual.Usecases.Usecase.Parameter.Single(p => p.Key == "chequeMedia").Value);
            Assert.Equal(expected.HolderDepositNumber, actual.Usecases.Usecase.Parameter.Single(p => p.Key == "holderDepositNumber").Value);
            Assert.Equal(expected.BounceCheque.ToSafeString(), actual.Usecases.Usecase.Parameter.Single(p => p.Key == "bounceCheque").Value);
            Assert.Equal(expected.CarrierShahabId.ToSafeString(), actual.Usecases.Usecase.Parameter.Single(p => p.Key == "carrierShahabId").Value);
            Assert.Equal(expected.CarrierIdCode.ToSafeString(), actual.Usecases.Usecase.Parameter.Single(p => p.Key == "carrierIdCode").Value);
            Assert.Equal(expected.CarrierIdentifierType.ToSafeString(), actual.Usecases.Usecase.Parameter.Single(p => p.Key == "carrierIdentifierType").Value);
            if (expected.HolderShahabId != null)
            {
                var expectedHolderShahabId = string.Join("#", expected.HolderShahabId);
                Assert.Equal(expectedHolderShahabId, actual.Usecases.Usecase.Parameter.Single(p => p.Key == "holderShahabId").Value);
            }

            if (expected.HolderIdCode != null)
            {
                var expectedHolderIdCode = string.Join("#", expected.HolderIdCode);
                Assert.Equal(expectedHolderIdCode, actual.Usecases.Usecase.Parameter.Single(p => p.Key == "holderIdCode").Value);
            }

            if (expected.HolderIdentifierType != null)
            {
                var expectedHolderIdentifierType = string.Join("#", expected.HolderIdentifierType);
                Assert.Equal(expectedHolderIdentifierType, actual.Usecases.Usecase.Parameter.Single(p => p.Key == "holderIdentifierType").Value);
            }

            Assert.Equal("application/x-www-form-urlencoded", DispatcherMessage.ContentType);
        }

        [Theory]
        [MemberData(nameof(SayadId.InvalidData), MemberType = typeof(SayadId))]
        public async Task MediateInFlow_InvalidAssuranceSerial_ThrowsException(InputTest inputTest)
        {
            await RunTestWithInvalidInput(inputTest);
        }

        [Theory]
        [MemberData(nameof(SerialNo.InvalidData), MemberType = typeof(SerialNo))]
        public async Task MediateInFlow_InvalidSerialNo_ThrowsException(InputTest inputTest)
        {
            await RunTestWithInvalidInput(inputTest);
        }

        [Theory]
        [MemberData(nameof(FromIban.InvalidData), MemberType = typeof(FromIban))]
        public async Task MediateInFlow_InvalidFromDepositNumber_ThrowsException(InputTest inputTest)
        {
            await RunTestWithInvalidInput(inputTest);
        }

        [Theory]
        [MemberData(nameof(CashingAmount.InvalidData), MemberType = typeof(CashingAmount))]
        public async Task MediateInFlow_InvalidCashingAmount_ThrowsException(InputTest inputTest)
        {
            await RunTestWithInvalidInput(inputTest);
        }

        [Theory]
        [MemberData(nameof(CashingDueDate.InvalidData), MemberType = typeof(CashingDueDate))]
        public async Task MediateInFlow_InvalidCashingDueDate_ThrowsException(InputTest inputTest)
        {
            await RunTestWithInvalidInput(inputTest);
        }

        [Theory]
        [MemberData(nameof(ChequeType.InvalidData), MemberType = typeof(ChequeType))]
        public async Task MediateInFlow_InvalidChequeType_ThrowsException(InputTest inputTest)
        {
            await RunTestWithInvalidInput(inputTest);
        }

        [Theory]
        [MemberData(nameof(ChequeMedia.InvalidData), MemberType = typeof(ChequeMedia))]
        public async Task MediateInFlow_InvalidChequeMedia_ThrowsException(InputTest inputTest)
        {
            await RunTestWithInvalidInput(inputTest);
        }

        [Theory]
        [MemberData(nameof(HolderDepositNumber.InvalidData), MemberType = typeof(HolderDepositNumber))]
        public async Task MediateInFlow_InvalidHolderDepositNumber_ThrowsException(InputTest inputTest)
        {
            await RunTestWithInvalidInput(inputTest);
        }

        [Theory]
        [MemberData(nameof(BounceCheque.InvalidData), MemberType = typeof(BounceCheque))]
        public async Task MediateInFlow_InvalidBounceCheque_ThrowsException(InputTest inputTest)
        {
            await RunTestWithInvalidInput(inputTest);
        }

        [Theory]
        [MemberData(nameof(OptionalHolderShahabId.InvalidData), MemberType = typeof(OptionalHolderShahabId))]
        public async Task MediateInFlow_NullOrEmptyHolderShahabId_Success(InputTest inputTest)
        {
            await RunTestWithValidInput(inputTest);
        }

        [Theory]
        [MemberData(nameof(OptionalHolderIdCode.InvalidData), MemberType = typeof(OptionalHolderIdCode))]
        public async Task MediateInFlow_NullOrEmptyHolderIdCode_Success(InputTest inputTest)
        {
            await RunTestWithValidInput(inputTest);
        }

        [Theory]
        [MemberData(nameof(OptionalHolderIdentifierType.InvalidData), MemberType = typeof(OptionalHolderIdentifierType))]
        public async Task MediateInFlow_NullOrEmptyHolderIdentifierType_Success(InputTest inputTest)
        {
            await RunTestWithValidInput(inputTest);
        }

        [Theory]
        [MemberData(nameof(OptionalCarrierShahabId.InvalidData), MemberType = typeof(OptionalCarrierShahabId))]
        public async Task MediateInFlow_NullOrEmptyCarrierShahabId_Success(InputTest inputTest)
        {
            await RunTestWithValidInput(inputTest);
        }

        [Theory]
        [MemberData(nameof(OptionalCarrierIdCode.InvalidData), MemberType = typeof(OptionalCarrierIdCode))]
        public async Task MediateInFlow_NullOrEmptyCarrierIdCode_Success(InputTest inputTest)
        {
            await RunTestWithValidInput(inputTest);
        }

        [Theory]
        [MemberData(nameof(OptionalCarrierIdentifierType.InvalidData), MemberType = typeof(OptionalCarrierIdentifierType))]
        public async Task MediateInFlow_NullOrEmptyCarrierIdentifierType_Success(InputTest inputTest)
        {
            await RunTestWithValidInput(inputTest);
        }

        [Fact]
        public async Task MediateInFlow_ValidData_Success()
        {
            var inputTest = BaseRequestModelBuilder.SuccessModel;
            await RunTestWithValidInput(inputTest);
        }
    }
}
