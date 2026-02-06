using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.CorePlatform.UnblockCustomerAccount.Builders.ResponseModelBuilders;
using Digital.Test.Unit.Mediators.Pod.CorePlatform.UnblockCustomerAccount.Builders.ResultModelBuilder;
using Digital.Test.Unit.Mediators.Pod.CorePlatform.UnblockCustomerAccount.Shared;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using FluentAssertions;
using Mediator.Dgt.Pod.CorePlatform.UnblockCustomerAccount.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.UnblockCustomerAccount
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Dgt.Pod.CorePlatform.UnblockCustomerAccount.Mediator>
    {
        #region PrivateFields

        private readonly ResponseModelBuilder _responseModelBuilder;
        private readonly ResultDataModelBuilder _resultDataModelBuilder;

        #endregion

        #region Constructors

        public MediateOutFlow()
        {
            _responseModelBuilder = new ResponseModelBuilder();
            _resultDataModelBuilder = new ResultDataModelBuilder();
        }

        #endregion

        [Fact]
        public async Task MediateOutFlow_SuccessfulResponse_SuccessfulResult()
        {
            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = _responseModelBuilder.ValidSuccessfulModel.ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            SetStaticValues();
            DispatcherMessage.Transactions.Add(new Transaction { TransactionObject = new DepositStateChangesTransaction() });
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            var expectedResultData = _resultDataModelBuilder.CreateSuccess(_responseModelBuilder.ValidSuccessfulModel);

            actual.ResultData.Should().BeEquivalentTo(expectedResultData);
            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData.Result);
        }

        [Fact]
        public async Task MediateOutFlow_UnSuccessfulResponse_UnSuccessfulResult()
        {
            DispatcherMessage.EndPointResponse = _responseModelBuilder.ValidFailedModel.ToJson();
            SetStaticValues();
            DispatcherMessage.Transactions.Add(new Transaction { TransactionObject = new DepositStateChangesTransaction() });
            DispatcherMessage.IsSuccessStatusCode = false;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.NullModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessfulNullResponse_SuccessfulResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            SetStaticValues();
            DispatcherMessage.Transactions.Add(new Transaction { TransactionObject = new DepositStateChangesTransaction() });
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData.Result);
        }

        #region Private Fields

        private void SetStaticValues()
        {
            DispatcherMessage.StaticValues[ConstVariables.UnblockCustomerAccountDuplicateCodes] = $",";
        }

        #endregion
    }
}
