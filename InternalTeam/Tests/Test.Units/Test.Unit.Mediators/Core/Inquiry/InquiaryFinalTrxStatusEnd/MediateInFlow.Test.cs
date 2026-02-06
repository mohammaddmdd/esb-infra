using Xunit;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.InquiaryFinalTrxStatusEnd.Builders;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Test.Unit.Mediators.Core.InquiaryFinalTrxStatusEnd.Shared;
using Test.Unit.Mediators.Core.InquiaryFinalTrxStatusEnd.Models;
using Test.Unit.Mediators.Core.Inquiry.InquiaryFinalTrxStatusEnd.Models;

namespace Test.Unit.Mediators.Core.InquiaryFinalTrxStatusEnd
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.In.Core.InquiaryFinalTrxStatus.End.Mediator>
    {

        [Fact]
        public async Task MediateInFlow_GenerateDataWhenTransactionResultHasNoRecord()
        {
            DispatcherMessage.SetExtraValue(Consts.TransactionInformation, TransactionResult.BuildTransactionResultWithNoRecord);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var transactionResultModel = DispatcherMessage.GetExtraValue<string>(Consts.TransactionInformation).JsonDeserialize<TransactionResultModel>();
            Assert.Equal(Consts.ContentType, DispatcherMessage.ContentType);
            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.Equal(transactionResultModel.RsCode, DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode").ToInt());
            Assert.False(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
        }

        [Fact]
        public async Task MediateInFlow_GenerateDataWhenTransactionResultWithReversedState()
        {
            DispatcherMessage.SetExtraValue(Consts.TransactionInformation, TransactionResult.BuildTransactionResultWithReversedState);
            DispatcherMessage.SetExtraValue("TransactionStatus", TransactionState.Failed);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal(Consts.ContentType, DispatcherMessage.ContentType);
            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.True(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
            Assert.Equal("Unsuccess", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.TransactionStatus"));
            Assert.Equal(Consts.UnSuccessErrorMessage, DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.ErrorMessege"));
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.Result"));
        }

        [Fact]
        public async Task MediateInFlow_GenerateDataWhenTransactionResultWithInProgressState()
        {
            DispatcherMessage.SetExtraValue(Consts.TransactionInformation, TransactionResult.BuildTransactionResultWithInProgressState);
            DispatcherMessage.SetExtraValue("TransactionStatus", TransactionState.InProgress);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal(Consts.ContentType, DispatcherMessage.ContentType);
            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.True(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
            Assert.Equal("InProgress", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.TransactionStatus"));
            Assert.Equal(Consts.InProgressErrorMessage, DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.ErrorMessege"));
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.Result"));
        }
        [Fact]
        public async Task MediateInFlow_GenerateDataWhenTransactionResultWithSuccessStateSatna()
        {
            DispatcherMessage.SetExtraValue(Consts.TransactionInformation, TransactionResult.BuildTransactionResultWithSuccessStateSatna);
            DispatcherMessage.SetExtraValue("TransactionStatus", TransactionState.Success);
            DispatcherMessage.SetExtraValue(Consts.SatnaResult, SearchSatnaResult.BuildSatnaResultSuccess);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var transactionResultModel = DispatcherMessage.GetExtraValue<string>(Consts.TransactionInformation).JsonDeserialize<TransactionResultModel>();
            Assert.Equal(Consts.ContentType, DispatcherMessage.ContentType);
            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.True(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
            Assert.Equal("Success", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.TransactionStatus"));
            Assert.Equal("Satna", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.TransactionKind"));
            Assert.Equal(transactionResultModel.ResultData.TransactionDate, DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.TransactionDate"));
            Assert.Equal(transactionResultModel.ResultData.TransactionCode, DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.TransactionCode"));
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.ErrorMessege"));
            Assert.NotEmpty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.Result"));
            Assert.NotEmpty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.Result.SatnaResult"));
        }

        [Fact]
        public async Task MediateInFlow_GenerateDataWhenTransactionResultWithSuccessStatePaya()
        {
            DispatcherMessage.SetExtraValue(Consts.TransactionInformation, TransactionResult.BuildTransactionResultWithSuccessStatePaya);
            DispatcherMessage.SetExtraValue("TransactionStatus", TransactionState.Success);
            DispatcherMessage.SetExtraValue(Consts.PayaResult, SearchPayaResult.BuildPayaResultSuccess);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var transactionResultModel = DispatcherMessage.GetExtraValue<string>(Consts.TransactionInformation).JsonDeserialize<TransactionResultModel>();
            Assert.Equal(Consts.ContentType, DispatcherMessage.ContentType);
            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.True(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
            Assert.Equal("Success", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.TransactionStatus"));
            Assert.Equal("Paya", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.TransactionKind"));
            Assert.Equal(transactionResultModel.ResultData.TransactionDate, DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.TransactionDate"));
            Assert.Equal(transactionResultModel.ResultData.TransactionCode, DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.TransactionCode"));
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.ErrorMessege"));
            Assert.NotEmpty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.Result"));
            Assert.NotEmpty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.Result.PayaResult"));
        }

        [Fact]
        public async Task MediateInFlow_GenerateDataWhenTransactionResultWithUnSuccessStateSatna()
        {
            DispatcherMessage.SetExtraValue(Consts.TransactionInformation, TransactionResult.BuildTransactionResultWithSuccessStateSatna);
            DispatcherMessage.SetExtraValue("TransactionStatus", TransactionState.Success);
            DispatcherMessage.SetExtraValue(Consts.SatnaResult, SearchSatnaResult.BuildSatnaResultUnSuccess);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var transactionResultModel = DispatcherMessage.GetExtraValue<string>(Consts.TransactionInformation).JsonDeserialize<TransactionResultModel>();
            Assert.Equal(Consts.ContentType, DispatcherMessage.ContentType);
            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.True(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
            Assert.Equal("Success", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.TransactionStatus"));
            Assert.Equal("Satna", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.TransactionKind"));
            Assert.Equal(transactionResultModel.ResultData.TransactionDate, DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.TransactionDate"));
            Assert.Equal(transactionResultModel.ResultData.TransactionCode, DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.TransactionCode"));
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.ErrorMessege"));
            Assert.NotEmpty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.Result"));
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.Result.SatnaResult"));

        }

        [Fact]
        public async Task MediateInFlow_GenerateDataWhenTransactionResultWithUnSuccessStatePaya()
        {
            DispatcherMessage.SetExtraValue(Consts.TransactionInformation, TransactionResult.BuildTransactionResultWithSuccessStatePaya);
            DispatcherMessage.SetExtraValue("TransactionStatus", TransactionState.Success);
            DispatcherMessage.SetExtraValue(Consts.PayaResult, SearchPayaResult.BuildPayaResultUnSuccess);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var transactionResultModel = DispatcherMessage.GetExtraValue<string>(Consts.TransactionInformation).JsonDeserialize<TransactionResultModel>();
            Assert.Equal(Consts.ContentType, DispatcherMessage.ContentType);
            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.True(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
            Assert.Equal("Success", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.TransactionStatus"));
            Assert.Equal("Paya", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.TransactionKind"));
            Assert.Equal(transactionResultModel.ResultData.TransactionDate, DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.TransactionDate"));
            Assert.Equal(transactionResultModel.ResultData.TransactionCode, DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.TransactionCode"));
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.ErrorMessege"));
            Assert.NotEmpty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.Result"));
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.Result.PayaResult"));

        }

        [Fact]
        public async Task MediateInFlow_GenerateDataWhenTransactionResultWithSuccessStateIssueDocument()
        {
            DispatcherMessage.SetExtraValue(Consts.TransactionInformation, TransactionResult.BuildTransactionResultWithSuccessStateIssueDocument);
            DispatcherMessage.SetExtraValue("TransactionStatus", TransactionState.Success);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var transactionResultModel = DispatcherMessage.GetExtraValue<string>(Consts.TransactionInformation).JsonDeserialize<TransactionResultModel>();
            Assert.Equal(Consts.ContentType, DispatcherMessage.ContentType);
            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.True(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
            Assert.Equal("Success", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.TransactionStatus"));
            Assert.Equal("IssueDocument", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.TransactionKind"));
            Assert.Equal(transactionResultModel.ResultData.TransactionDate, DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.TransactionDate"));
            Assert.Equal(transactionResultModel.ResultData.TransactionCode, DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.TransactionCode"));
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.ErrorMessege"));
            Assert.NotEmpty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.Result"));
            Assert.Equal(transactionResultModel.ResultData.DocumentNumber, DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.Result.DocumentNumber"));
        }

        [Fact]
        public async Task MediateInFlow_DataValueByAsyncTrackerId_ReturnSuccessBatchPaya()
        {
            DispatcherMessage.SetExtraValue("RESPONSE-Mediator.In.BTM.AsyncRequestReport".ToUpper(), AsyncRequestReportBuilder.BuildAsyncRequestReport);
            DispatcherMessage.SetExtraValue("RESPONSE-Mediator.In.Core.SearchGroupPayaDetails".ToUpper(), SearchGroupPayaDetailsBuilder.BuildSearchGroupPayaDetails);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            var resultModelTest = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultModelTest>();
            Assert.True(resultModelTest.IsSuccess);
            Assert.Equal(1, resultModelTest.RsCode);
            Assert.Equal("Success", resultModelTest.ResultData.TransactionStatus);
            Assert.Equal("BatchPaya", resultModelTest.ResultData.TransactionKind);


            var searchGroupPayaDetailsJson = DispatcherMessage.GetExtraValue<string>("RESPONSE-Mediator.In.Core.SearchGroupPayaDetails".ToUpper());
            var searchGroupPayaDetailsResponse = searchGroupPayaDetailsJson.JsonDeserialize<SearchGroupPayaDetailsResponseModel>();
            for (int i = 0; i < resultModelTest.ResultData.Result.SuccessBatchPaya.Count; i++)
            {
                var successBatchPayaItem = resultModelTest.ResultData.Result.SuccessBatchPaya[i];
                var searchGroupPayaItem = searchGroupPayaDetailsResponse.ResultData.SearchGroupPaya[i];
                Assert.Equal(successBatchPayaItem.EndNew, searchGroupPayaItem.EndNew);
                Assert.Equal(successBatchPayaItem.Amount, searchGroupPayaItem.Amount);
                Assert.Equal(successBatchPayaItem.DestinationIban, searchGroupPayaItem.DestinationIban);
                Assert.Equal(successBatchPayaItem.TransactionId, searchGroupPayaItem.TransactionId);
                Assert.Equal(successBatchPayaItem.NewFormatState, searchGroupPayaItem.NewFormatState);
                Assert.Equal(successBatchPayaItem.IsSuccess, searchGroupPayaItem.IsSuccess);
            }

            var asyncRequestReportResponseJson = DispatcherMessage.GetExtraValue<string>("RESPONSE-Mediator.In.BTM.AsyncRequestReport".ToUpper());
            var asyncRequestReportResponse = asyncRequestReportResponseJson.JsonDeserialize<AsyncRequestReportResponseModel>();
            for (int i = 0; i < resultModelTest.ResultData.Result.UnSuccessBatchPaya.Count; i++)
            {
                var unSuccessBatchPayaItem = resultModelTest.ResultData.Result.UnSuccessBatchPaya[i];
                var asyncRequestReportItem = asyncRequestReportResponse.ResultData.ResultData[i];
                Assert.Equal(unSuccessBatchPayaItem.TransactionId, asyncRequestReportItem.TransactionId);
                Assert.Equal(unSuccessBatchPayaItem.IsSuccess, asyncRequestReportItem.IsSuccess);
                Assert.Equal(unSuccessBatchPayaItem.Message, asyncRequestReportItem.Message);
                Assert.Equal(unSuccessBatchPayaItem.RsCode, asyncRequestReportItem.RsCode);
            }
        }
    }
}
