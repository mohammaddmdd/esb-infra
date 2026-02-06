using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Cheque.SearchChequev2.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Core.Cheque.SearchChequev2.Builders.RequestModelBuilder.Properties;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Cheque.SearchChequev2
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.In.Core.SearchChequeV2.Mediator>
    {
        public MediateInFlowTest()
        {
            FillOptionsData();
        }

        [Theory]
        [MemberData(nameof(OptionalAcquireDepositNumber.InFlowValidData), MemberType = typeof(OptionalAcquireDepositNumber))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullOptionalAcquireDepositNumber_Success(InputTest inputTest)
        {
            await CommonAssertion(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalChequeMediaTypeCode.InFlowValidData), MemberType = typeof(OptionalChequeMediaTypeCode))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullOptionalChequeMediaTypeCode_Success(InputTest inputTest)
        {
            await CommonAssertion(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalChequeStateCode.InFlowValidData), MemberType = typeof(OptionalChequeStateCode))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullOptionalChequeStateCode_Success(InputTest inputTest)
        {
            await CommonAssertion(inputTest);
        }

        [Theory]
        [MemberData(nameof(OptionalChequeNumber.InFlowValidData), MemberType = typeof(OptionalChequeNumber))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullOptionalChequeNumber_Success(InputTest inputTest)
        {
            await CommonAssertion(inputTest);
        }
      
        [Theory]
        [MemberData(nameof(OptionalCommittedDepositNumber.InFlowValidData), MemberType = typeof(OptionalCommittedDepositNumber))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullOptionalCommittedDepositNumber_Success(InputTest inputTest)
        {
            await CommonAssertion(inputTest);
        }

        [Theory]
        [MemberData(nameof(OptionalIsBlocked.InFlowValidData), MemberType = typeof(OptionalIsBlocked))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullOptionalIsBlocked_Success(InputTest inputTest)
        {
            await CommonAssertion(inputTest);
        }

        [Theory]
        [MemberData(nameof(OptionalIsResolvedNegativeEffect.InFlowValidData), MemberType = typeof(OptionalIsResolvedNegativeEffect))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullOptionalIsResolvedNegativeEffect_Success(InputTest inputTest)
        {
            await CommonAssertion(inputTest);
        }

        [Theory]
        [MemberData(nameof(OptionalMaxResult.InFlowValidData), MemberType = typeof(OptionalMaxResult))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullOptionalMaxResult_Success(InputTest inputTest)
        {
            await CommonAssertion(inputTest);
        }

        [Theory]
        [MemberData(nameof(OptionalPageNumber.InFlowValidData), MemberType = typeof(OptionalPageNumber))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullOptionalPageNumber_Success(InputTest inputTest)
        {
            await CommonAssertion(inputTest);
        }

        [Theory]
        [MemberData(nameof(OptionalSayadRequestCode.InFlowValidData), MemberType = typeof(OptionalSayadRequestCode))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullOptionalSayadRequestCode_Success(InputTest inputTest)
        {
            await CommonAssertion(inputTest);
        }

        [Theory]
        [MemberData(nameof(OptionalSayadSerialNumber.InFlowValidData), MemberType = typeof(OptionalSayadSerialNumber))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullOptionalSayadSerialNumber_Success(InputTest inputTest)
        {
            await CommonAssertion(inputTest);
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidData_Success(InputTest inputTest)
        {
            await CommonAssertion(inputTest);
        }

        #region Private Method
        private void FillOptionsData()
        {
            DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"] = RandomGenerator.StringMaker.Get();
        }
        private async Task CommonAssertion(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal("application/x-www-form-urlencoded", DispatcherMessage.ContentType);
            Assert.Equal(HttpMethodType.Post, DispatcherMessage.HttpMethod);
            Assert.NotEmpty(DispatcherMessage.X_Www_Form_Urlencoded_Content);

            var actualOutputRequest = await DispatcherMessage.X_Www_Form_Urlencoded_Content.XmlDeserialize<CoreRequestModel>();
            var usecases = actualOutputRequest.Usecases;
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"], usecases.Username);
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"], usecases.Password);
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"], usecases.Ip);
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"], usecases.CurrentBranch);

            var parameters = usecases.Usecase.Request.Parameter;
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("ChequeNumber"), parameters.Single(p => p.Key == "chequeNumber").Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("PageNumber"), parameters.Single(p => p.Key == "pageNumber").Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("MaxResult"), parameters.Single(p => p.Key == "maxResult").Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("CommittedDepositNumber"), parameters.Single(p => p.Key == "committedDepositNumber").Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("AcquireDepositNumber"), parameters.Single(p => p.Key == "acquireDepositNumber").Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("SayadRequestCode"), parameters.Single(p => p.Key == "sayadRequestCode").Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("ChequeMediaTypeCode"), parameters.Single(p => p.Key == "chequeMediaTypeCode").Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("ChequeStateCode"), parameters.Single(p => p.Key == "chequeStateCode").Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("IsBlocked"), parameters.Single(p => p.Key == "isBlocked").Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("IsResolvedNegativeEffect"), parameters.Single(p => p.Key == "isResolvedNegativeEffect").Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("SayadSerialNumber"), parameters.Single(p => p.Key == "sayadSerialNumber").Value);

        }
        #endregion
    }
}
