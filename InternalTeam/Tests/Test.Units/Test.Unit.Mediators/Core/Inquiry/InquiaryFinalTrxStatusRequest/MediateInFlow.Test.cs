using Xunit;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.InquiaryFinalTrxStatusRequest.Builders;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Test.Unit.Mediators.Core.InquiaryFinalTrxStatus.Request.Models;
using Test.Unit.Mediators.Core.InquiaryFinalTrxStatusRequest.Shared;

namespace Test.Unit.Mediators.Core.InquiaryFinalTrxStatusRequest
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.In.Core.InquiaryFinalTrxStatus.Request.Mediator>
    {
         
       [Fact]
        public async Task MediateInFlow_GenerateDataWhenTransactionResultHasNoRecord()
        {
            DispatcherMessage.SetExtraValue(Consts.TransactionInformation, TransactionResult.BuildTransactionResultWithNoRecord);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal(DispatcherMessage.MediatorIndex, DispatcherMessage.MediatorNamespaces.IndexOf(Consts.LastStepIndex));
            Assert.True(DispatcherMessage.IsPreMediationStep);
            Assert.Null(DispatcherMessage.DbRequest);
        }

        [Fact]
        public async Task MediateInFlow_GenerateDataWhenTransactionResultWithReversedState()
        {
            DispatcherMessage.SetExtraValue(Consts.TransactionInformation, TransactionResult.BuildTransactionResultWithReversedState);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal(DispatcherMessage.MediatorIndex, DispatcherMessage.MediatorNamespaces.IndexOf(Consts.LastStepIndex));
            Assert.Equal(TransactionState.Failed, DispatcherMessage.GetExtraValue<TransactionState>("TransactionStatus"));
            Assert.True(DispatcherMessage.IsPreMediationStep);
            Assert.Null(DispatcherMessage.DbRequest);
        }

        [Fact]
        public async Task MediateInFlow_GenerateDataWhenTransactionResultWithInProgressState()
        {
            DispatcherMessage.SetExtraValue(Consts.TransactionInformation, TransactionResult.BuildTransactionResultWithInProgressState);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal(DispatcherMessage.MediatorIndex, DispatcherMessage.MediatorNamespaces.IndexOf(Consts.LastStepIndex));
            Assert.Equal(TransactionState.InProgress, DispatcherMessage.GetExtraValue<TransactionState>("TransactionStatus"));
            Assert.True(DispatcherMessage.IsPreMediationStep);
            Assert.Null(DispatcherMessage.DbRequest);
        }
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateDataWhenTransactionResultWithSuccessStateSatna(InputTest inputTest)
        {
            DispatcherMessage.SetExtraValue(Consts.TransactionInformation, TransactionResult.BuildTransactionResultWithSuccessStateSatna);
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(DispatcherMessage.MediatorIndex, DispatcherMessage.MediatorNamespaces.IndexOf(Consts.SearchSatnaStepIndex));
            Assert.Equal(TransactionState.Success, DispatcherMessage.GetExtraValue<TransactionState>("TransactionStatus"));
            Assert.True(DispatcherMessage.GetExtraValue<bool>("CommingFromInquiry"));
            var actual = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
            Assert.Equal(actual.FromDate, DispatcherMessage.GetExtraValue<string>("FromDate"));
            Assert.Equal(actual.ToDate, DispatcherMessage.GetExtraValue<string>("ToDate"));
            Assert.True(DispatcherMessage.IsPreMediationStep);
            Assert.Null(DispatcherMessage.DbRequest);
        }

        [Fact]
        public async Task MediateInFlow_GenerateDataWhenTransactionResultWithSuccessStatePaya()
        {
            DispatcherMessage.SetExtraValue(Consts.TransactionInformation, TransactionResult.BuildTransactionResultWithSuccessStatePaya);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal(TransactionState.Success, DispatcherMessage.GetExtraValue<TransactionState>("TransactionStatus"));
            Assert.True(DispatcherMessage.GetExtraValue<bool>("CommingFromInquiry"));
            Assert.True(DispatcherMessage.IsPreMediationStep);
            Assert.Null(DispatcherMessage.DbRequest);
        }

        [Fact]
        public async Task MediateInFlow_GenerateDataWhenTransactionResultWithSuccessStateIssueDocument()
        {
            DispatcherMessage.SetExtraValue(Consts.TransactionInformation, TransactionResult.BuildTransactionResultWithSuccessStateIssueDocument);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal(TransactionState.Success, DispatcherMessage.GetExtraValue<TransactionState>("TransactionStatus"));
            Assert.Equal(DispatcherMessage.MediatorIndex, DispatcherMessage.MediatorNamespaces.IndexOf(Consts.LastStepIndex));
            Assert.True(DispatcherMessage.IsPreMediationStep);
            Assert.Null(DispatcherMessage.DbRequest);
        }

    }
}
