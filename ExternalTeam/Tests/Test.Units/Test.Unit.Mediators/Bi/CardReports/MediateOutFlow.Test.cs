using Xunit;
using System;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Mediator.Ex.Bi.CardReports.Shared;
using Mediator.Ex.Bi.CardReports.Models.Results;
using Test.Unit.Mediators.Bi.CardReports.Builders.ResponseModelBuilder;

namespace Test.Unit.Mediators.Bi.CardReports
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Ex.Bi.CardReports.Mediator>
    {
        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.CardToCardSuccessModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_ValidSuccessCardToCardResponse_SuccessResult(InputTest inputTest)
        {
            DispatcherMessage.SetExtraValue(CardReportConsts.ActionType, ((int)TransactionTypes.CardToCard).ToString());
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<List<CardToCardResult>>>(DispatcherMessage.EndPointResponse);

            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
            Assert.Contains(actual.RsCode, inputTest.RsCode);
        }
        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.CardToAccountSuccessModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_ValidSuccessCardToAccountResponse_SuccessResult(InputTest inputTest)
        {
            DispatcherMessage.SetExtraValue(CardReportConsts.ActionType, ((int)TransactionTypes.CardToAccount).ToString());
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<List<CardToAccountResult>>>(DispatcherMessage.EndPointResponse);

            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
            Assert.Contains(actual.RsCode, inputTest.RsCode);
        }
        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.DirectChargeSuccessModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_ValidSuccessDirectChargeResponse_SuccessResult(InputTest inputTest)
        {
            DispatcherMessage.SetExtraValue(CardReportConsts.ActionType, ((int)TransactionTypes.DirectCharge).ToString());
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<List<DirectChargeResult>>>(DispatcherMessage.EndPointResponse);

            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
            Assert.Contains(actual.RsCode, inputTest.RsCode);
        }
        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.ChargeSuccessModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_ValidSuccessChargeResponse_SuccessResult(InputTest inputTest)
        {
            DispatcherMessage.SetExtraValue(CardReportConsts.ActionType, ((int)TransactionTypes.Charge).ToString());
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<List<ChargeResult>>>(DispatcherMessage.EndPointResponse);

            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
            Assert.Contains(actual.RsCode, inputTest.RsCode);
        }
        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.BillPaymentSuccessModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_ValidSuccessBillPaymentResponse_SuccessResult(InputTest inputTest)
        {
            DispatcherMessage.SetExtraValue(CardReportConsts.ActionType, ((int)TransactionTypes.BillPayment).ToString());
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<List<BillPaymentResult>>>(DispatcherMessage.EndPointResponse);

            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
            Assert.Contains(actual.RsCode, inputTest.RsCode);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.InvalidModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_InvalidResponse_NullResultData(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.EndPointResponse = inputTest.RequestBody;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.InvalidTransactionType.ToSafeInt(), actual.RsCode);
                Assert.Null(actual.ErrorList);
                Assert.False(actual.IsSuccess);
            }
        }

        [Fact]
        public async Task MediateOutFlow_InvalidResponse_NullResultDatas()
        {
            DispatcherMessage.SetExtraValue(CardReportConsts.ActionType, ((int)TransactionTypes.CardToCard).ToString());
            DispatcherMessage.EndPointResponse = @"{""سرویس_گزارش_کارت_براساس_نوع_تراکنش_انتقال_وجه_کارت_به_کارت"": []}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<List<ResultData>>>(DispatcherMessage.EndPointResponse);
            Assert.Equal(RsCodeResource.TransactionNotFound.ToSafeInt(), actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }
    }
}