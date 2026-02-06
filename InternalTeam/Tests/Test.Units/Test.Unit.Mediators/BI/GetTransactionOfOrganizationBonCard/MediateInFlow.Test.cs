using Newtonsoft.Json;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.BI.GetTransactionOfOrganizationBonCard.Builders.RequestModelBuilder;
using Test.Unit.Mediators.BI.GetTransactionOfOrganizationBonCard.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.BI.GetTransactionOfOrganizationBonCard.Models;
 
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.BI.GetTransactionOfOrganizationBonCard
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.In.Bi.GetTransactionOfOrganizationBonCard.Mediator>
    {
        public MediateInFlowTest()
        {
            SetApiConfigs();
        }

       
        [Theory]
        [MemberData(nameof(DepositNumber.InFlowInvalidData), MemberType = typeof(DepositNumber))]
        public async Task MediateInFlow_GenerateInvalidDepositNumber_ThrowsException(InputTest inputTest)
        {
            try
            {
               await ExceptionModeAssersion(inputTest);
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
        [MemberData(nameof(FromDate.InFlowInvalidData), MemberType = typeof(FromDate))]
        public async Task MediateInFlow_GenerateInvalidFromDate_ThrowsException(InputTest inputTest)
        {
            try
            {
                await ExceptionModeAssersion(inputTest);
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
        [MemberData(nameof(ToDate.InFlowInvalidData), MemberType = typeof(ToDate))]
        public async Task MediateInFlow_GenerateInvalidToDate_ThrowsException(InputTest inputTest)
        {
            try
            {
                await ExceptionModeAssersion(inputTest);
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
        [MemberData(nameof(TransactionTypeCode.InFlowInvalidData), MemberType = typeof(TransactionTypeCode))]
        public async Task MediateInFlow_GenerateInvalidTransactionTypeCode_ThrowsException(InputTest inputTest)
        {
            try
            {
                await ExceptionModeAssersion(inputTest);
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
        [MemberData(nameof(ResultCode.InFlowInvalidData), MemberType = typeof(ResultCode))]
        public async Task MediateInFlow_GenerateInvalidResultCode_ThrowsException(InputTest inputTest)
        {
            try
            {
                await ExceptionModeAssersion(inputTest);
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
        [MemberData(nameof(OrganizationId.InFlowInvalidData), MemberType = typeof(OrganizationId))]
        public async Task MediateInFlow_GenerateInvalidOrganizationId_ThrowsException(InputTest inputTest)
        {
            try
            {
                await ExceptionModeAssersion(inputTest);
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
        [MemberData(nameof(OptionalCardNumber.InFlowValidData), MemberType = typeof(OptionalCardNumber))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullOptionalCardNumber_Success(InputTest inputTest)
        {
            await SuccessModeAssersion(inputTest);
        }

        [Theory]
        [MemberData(nameof(OptionalAmountFrom.InFlowValidData), MemberType = typeof(OptionalAmountFrom))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullOptionalAmountFrom_Success(InputTest inputTest)
        {
            await SuccessModeAssersion(inputTest);
        }

        [Theory]
        [MemberData(nameof(OptionalAmountFrom.InFlowInvalidData), MemberType = typeof(OptionalAmountFrom))]
        public async Task MediateInFlow_GenerateInvalidAmountFrom_ThrowsException(InputTest inputTest)
        {
            try
            {
                await ExceptionModeAssersion(inputTest);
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
        [MemberData(nameof(OptionalAmountTo.InFlowValidData), MemberType = typeof(OptionalAmountTo))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullOptionalAmountTo_Success(InputTest inputTest)
        {
            await SuccessModeAssersion(inputTest);
        }

        [Theory]
        [MemberData(nameof(OptionalAmountTo.InFlowInvalidData), MemberType = typeof(OptionalAmountTo))]
        public async Task MediateInFlow_GenerateInvalidAmountTo_ThrowsException(InputTest inputTest)
        {
            try
            {
                await ExceptionModeAssersion(inputTest);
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
        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest)
        {
            await SuccessModeAssersion(inputTest);
        }


        #region Private Methods

        private void SetApiConfigs()
        {
            DispatcherMessage.ApiOptions["In-BI-GetTransactionOfOrganizationBonCardKey"] = RandomGenerator.StringMaker.Get();
        }

        private async Task ExceptionModeAssersion(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.True(false);
        }

        private async Task SuccessModeAssersion(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var expectedOutput = JsonConvert.DeserializeObject<InputRequestModelTest>(inputTest.RequestBody);
            Assert.Equal(ValidTestData.HttpMethodGet.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.Equal(DispatcherMessage.EndPointModel.EndPointUri, DispatcherMessage.ApiOptions["In-BI-GetTransactionOfOrganizationBonCardKey"]);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["V_DATE_FROM"],CommonHelper. ToGregorianDateTimeStringWithFormat(expectedOutput.FromDate,"yyyy/MM/dd HH:mm:ss", "yyyy-MM-dd HH:mm:ss"));
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["V_DATE_TO"], CommonHelper.ToGregorianDateTimeStringWithFormat(expectedOutput.ToDate,"yyyy/MM/dd HH:mm:ss", "yyyy-MM-dd HH:mm:ss"));
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["depositNumber"], expectedOutput.DepositNumber);
            if(!string.IsNullOrEmpty(expectedOutput.CardNumber))
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["v_cardpan"], expectedOutput.CardNumber);
            if (!string.IsNullOrEmpty(expectedOutput.AmountFrom))
                Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["amountfrom"], expectedOutput.AmountFrom);
            if (!string.IsNullOrEmpty(expectedOutput.AmountTo))
                Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["amountto"], expectedOutput.AmountTo);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["Ifxtypes"], expectedOutput.TransactionTypeCode);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["rsCodes"], expectedOutput.ResultCode);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["organizationId"], expectedOutput.OrganizationId);

        }
        #endregion
    }
}