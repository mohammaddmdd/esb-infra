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
using Test.Unit.Mediators.Cms.IssueNewCard.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Cms.IssueNewCard.Shared;
using Test.Unit.Mediators.Cms.IssueNewCard.Builders.RequestModelBuilder;

namespace Test.Unit.Mediators.Cms.IssueNewCard
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Cms.IssueNewCard.Mediator>
    {
        public MediateInFlowTest()
        {
            FillOptionsData();
        }
        [Theory]
        [MemberData(nameof(DiscountDescription.InFlowInvalidData), MemberType = typeof(DiscountDescription))]
        public async Task MediateInFlow_GenerateInvalidDiscountDescription_ThrowsException(InputTest inputTest)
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
            }
        }
        [Theory]
        [MemberData(nameof(DiscountCause.InFlowInvalidData), MemberType = typeof(DiscountCause))]
        public async Task MediateInFlow_GenerateInvalidDiscountCause_ThrowsException(InputTest inputTest)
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
            }
        }
        [Theory]
        [MemberData(nameof(BranchCode.InFlowInvalidData), MemberType = typeof(BranchCode))]
        public async Task MediateInFlow_GenerateInvalidDataBranchCode_ThrowsException(InputTest inputTest)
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
            }
        }
        [Theory]
        [MemberData(nameof(CustomerNumber.InFlowInvalidData), MemberType = typeof(CustomerNumber))]
        public async Task MediateInFlow_GenerateInvalidDataCustomerNumber_ThrowsException(InputTest inputTest)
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
            }
        }
        [Theory]
        [MemberData(nameof(CustomerType.InFlowInvalidData), MemberType = typeof(CustomerType))]
        public async Task MediateInFlow_GenerateInvalidDataCustomerType_ThrowsException(InputTest inputTest)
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
            }
        }
        [Theory]
        [MemberData(nameof(DepositNumber.InFlowInvalidData), MemberType = typeof(DepositNumber))]
        public async Task MediateInFlow_GenerateInvalidDataDepositNumber_ThrowsException(InputTest inputTest)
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
            }
        }
        [Theory]
        [MemberData(nameof(FeePayType.InFlowInvalidData), MemberType = typeof(FeePayType))]
        public async Task MediateInFlow_GenerateInvalidDataFeePayType_ThrowsException(InputTest inputTest)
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
            }
        }
        [Theory]
        [MemberData(nameof(FileDescription.InFlowInvalidData), MemberType = typeof(FileDescription))]
        public async Task MediateInFlow_GenerateInvalidDataFileDescription_ThrowsException(InputTest inputTest)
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
            }
        }
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidData_Success(InputTest inputTest)
        {
            await Assertions(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalAdditionalField.SuccessModel), MemberType = typeof(OptionalAdditionalField))]
        public async Task MediateInFlow_ValidDataWithOptionalAdditionalField_Success(InputTest inputTest)
        {
            await Assertions(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalAppliedFeeAmount.SuccessModel), MemberType = typeof(OptionalAppliedFeeAmount))]
        public async Task MediateInFlow_ValidDataWithOptionalAppliedFeeAmount_Success(InputTest inputTest)
        {
            await Assertions(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalApplyFeeDiscount.SuccessModel), MemberType = typeof(OptionalApplyFeeDiscount))]
        public async Task MediateInFlow_ValidDataWithOptionalOptionalApplyFeeDiscount_Success(InputTest inputTest)
        {
            await Assertions(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalCardGroupCode.SuccessModel), MemberType = typeof(OptionalCardGroupCode))]
        public async Task MediateInFlow_ValidDataWithOptionalCardGroupCode_Success(InputTest inputTest)
        {
            await Assertions(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalCardGroupId.SuccessModel), MemberType = typeof(OptionalCardGroupId))]
        public async Task MediateInFlow_ValidDataWithOptionalCardGroupId_Success(InputTest inputTest)
        {
            await Assertions(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalCardHolderFullName.SuccessModel), MemberType = typeof(OptionalCardHolderFullName))]
        public async Task MediateInFlow_ValidDataWithOptionalCardHolderFullName_Success(InputTest inputTest)
        {
            await Assertions(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalCardHolderLatinName.SuccessModel), MemberType = typeof(OptionalCardHolderLatinName))]
        public async Task MediateInFlow_ValidDataWithOptionalCardHolderLatinName_Success(InputTest inputTest)
        {
            await Assertions(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalDiscountCause.SuccessModel), MemberType = typeof(OptionalDiscountCause))]
        public async Task MediateInFlow_ValidDataWithOptionalDiscountCause_Success(InputTest inputTest)
        {
            await Assertions(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalDiscountDescription.SuccessModel), MemberType = typeof(OptionalDiscountDescription))]
        public async Task MediateInFlow_ValidDataWithOptionalDiscountDescription_Success(InputTest inputTest)
        {
            await Assertions(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalExpireDate.SuccessModel), MemberType = typeof(OptionalExpireDate))]
        public async Task MediateInFlow_ValidDataWithOptionalExpireDate_Success(InputTest inputTest)
        {
            await Assertions(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalSubAccountNumbers.SuccessModel), MemberType = typeof(OptionalSubAccountNumbers))]
        public async Task MediateInFlow_ValidDataWithOptionalSubAccountNumbers_Success(InputTest inputTest)
        {
            await Assertions(inputTest);
        }
        #region PrivateMethods
        private void FillOptionsData()
        {
            DispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>();
            DispatcherMessage.ApiOptions = new Dictionary<string, string>
            {
                { Consts.Username,RandomGenerator.StringMaker.Get()},
                { Consts.Password,RandomGenerator.StringMaker.Get()},

             };
        }
        private async Task Assertions(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointModel.QueryStrings);
            Assert.Equal(Consts.ContentType, DispatcherMessage.ContentType);

            var actual = DispatcherMessage.EndPointModel.QueryStrings;

            Assert.Equal(Consts.serviceName, actual["serviceName"]);
            Assert.Equal(DispatcherMessage.ApiOptions["CMSHttpUsername"], actual["userName"]);
            Assert.Equal(DispatcherMessage.ApiOptions["CMSHttpPassword"], actual["password"]);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("CustomerType"), bool.Parse(actual["isReal"]) == true ? "0" : "1");
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("CustomerNumber"), actual["customerNumber"]);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("ChangeNameOnCard"), actual["changeNameOnCard"]);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("CardHolderFullName"), string.Empty);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("CardHolderLatinName"), string.Empty);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("DepositNumber"), actual["depositNumber"]);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("CardGroupId"), actual["cardGroupId"]);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("ExpireDate"), actual["expireDate"]);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("FeePayType") == "1" ? "4" : "2", actual["feePayType"]);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("ApplyFeeDiscount"), actual["applyFeeDiscount"]);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("AppliedFeeAmount"), actual["appliedFeeAmount"]);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("DiscountDesc"), string.Empty);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("DiscountCause"), "0");
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("AdditionalField"), string.Empty);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("FileDescription"), actual["fileDesc"]);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("BranchCode"), actual["branchCode"]);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("CardGroupCode"), actual["cardGroupCode"]);
        }
        #endregion
    }
}
