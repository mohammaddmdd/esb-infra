using Newtonsoft.Json;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.BI.InquiryScore.Builders.RequestModelBuilders;
using Test.Unit.Mediators.BI.InquiryScore.Builders.RequestModelBuilders.ExceptionProperties;
using Test.Unit.Mediators.BI.InquiryScore.Models;
using Test.Unit.Mediators.BI.InquiryScore.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.BI.InquiryScore
{
    public class MediateInFlow : MediatorInitializer<Mediator.In.Bi.InquiryScore.Mediator>
    {
        #region Private Methods

        private void SetApiConfigs()
        {
            DispatcherMessage.ApiOptions[Settings.Key] = RandomGenerator.StringMaker.Get();
        }

        #endregion

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest)
        {
            SetApiConfigs();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var expectedOutput = OutputRequestTest.Create(JsonConvert.DeserializeObject<InputRequestTest>(inputTest.RequestBody));

            Assert.Equal(ValidTestData.HttpMethodGet.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.Equal(DispatcherMessage.EndPointModel.EndPointUri, DispatcherMessage.ApiOptions[Settings.Key]);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["P_PLAN_CODE"], BaseRequestModelBuilder.ValidModel.PlanCode.ToSafeString());
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["P_TO_DATE"], BaseRequestModelBuilder.ValidModel.ToDate.ReplaceRegex(ConstVariables.DateSeparator, ""));
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["P_FROM_DATE"], BaseRequestModelBuilder.ValidModel.FromDate.ReplaceRegex(ConstVariables.DateSeparator, ""));
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["P_DEPOSIT_NUMBER"], BaseRequestModelBuilder.ValidModel.DepositNumber);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["P_CUSTOMER_NUMBER"], BaseRequestModelBuilder.ValidModel.CustomerNumber.ToSafeString());
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["P_RETURN_TYPE"], BaseRequestModelBuilder.ValidModel.ReturnType.ToSafeString());
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["P_RETURN_TERM"], BaseRequestModelBuilder.ValidModel.ReturnTerm.ToSafeString());
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["P_INSTALLMENT_AMOUNT"], BaseRequestModelBuilder.ValidModel.InstallmentAmount.ToSafeString());
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["P_CONTAIN_BLOCK_AMOUNT"], BaseRequestModelBuilder.ValidModel.BlockAmount.ToSafeString());
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["P_BASE_CALC_AMOUNT"], BaseRequestModelBuilder.ValidModel.BaseAmount.ToSafeString());
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings, expectedOutput);
        }

        [Theory]
        [MemberData(nameof(DepositNumber.InvalidModel), MemberType = typeof(DepositNumber))]
        public async Task MediateInFlow_GenerateInvalidDepositNumber_ThrowsException(InputTest inputTest)
        {
            try
            {
                SetApiConfigs();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);

                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(CustomerNumber.InvalidModel), MemberType = typeof(CustomerNumber))]
        public async Task MediateInFlow_GenerateInvalidCustomerNumber_ThrowsException(InputTest inputTest)
        {
            try
            {
                SetApiConfigs();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);

                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(FromDate.InvalidModel), MemberType = typeof(FromDate))]
        public async Task MediateInFlow_GenerateInvalidFromDate_ThrowsException(InputTest inputTest)
        {
            try
            {
                SetApiConfigs();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);

                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(ToDate.InvalidModel), MemberType = typeof(ToDate))]
        public async Task MediateInFlow_GenerateInvalidToDate_ThrowsException(InputTest inputTest)
        {
            try
            {
                SetApiConfigs();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);

                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(PlanCode.InvalidModel), MemberType = typeof(PlanCode))]
        public async Task MediateInFlow_GenerateInvalidPlanCode_ThrowsException(InputTest inputTest)
        {
            try
            {
                SetApiConfigs();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);

                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(ReturnType.InvalidModel), MemberType = typeof(ReturnType))]
        public async Task MediateInFlow_GenerateInvalidReturnType_ThrowsException(InputTest inputTest)
        {
            try
            {
                SetApiConfigs();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);

                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }
    }
}