using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.CorePlatform.BlockAccount.Builders.ResponseModelBuilder;
using Digital.Test.Unit.Mediators.Pod.CorePlatform.BlockAccount.Models;
using Digital.Test.Unit.Mediators.Pod.CorePlatform.BlockAccount.Shared;
using Digital.Test.Unit.Shared.Helpers;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using FluentAssertions;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.BlockAccount
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Dgt.PodDgt.BlockAccount.Mediator>
    {
        [Fact]
        public async Task MediateOutFlow_SuccessfulResponse_SuccessfulResult()
        {
            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = ResponseModelBuilder.SuccessResponseModel.ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            SetStaticAndApiValues();
            DispatcherMessage.Transactions.Add(new Transaction { TransactionObject = new DepositStateChangesTransaction() });
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultTest>();
            var successMessage = await RequestManager.GetResultMessageByRsCode(RsCodeResource.SuccessResult.ToSafeInt());
            var expectedResult = ResultTest.Create(successMessage, ResponseModelBuilder.SuccessResponseModel);
            var compareResult = ObjectComparer.Compare(actual, expectedResult);

            Assert.Empty(compareResult);
            actual.Should().BeEquivalentTo(expectedResult);
            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData.Result);
        }

        [Fact]
        public async Task MediateOutFlow_UnSuccessfulResponse_UnSuccessfulResult()
        {
            DispatcherMessage.EndPointResponse = ResponseModelBuilder.UnsuccessResponseModel.ToJson();
            SetStaticAndApiValues();
            DispatcherMessage.Transactions.Add(new Transaction { TransactionObject = new DepositStateChangesTransaction() });
            DispatcherMessage.IsSuccessStatusCode = false;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultTest>();
            var unsuccessMessage = await RequestManager.GetThirdPartyResultMessages(ConstVariables.PodSiaghSource, ResponseModelBuilder.UnsuccessResponseModel.ErrorCode);
            var expectedResult = ResultTest.Create(unsuccessMessage, ResponseModelBuilder.UnsuccessResponseModel);

            Assert.Equal(expectedResult.RsCode, actual.RsCode);
            actual.Should().BeEquivalentTo(expectedResult);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.SuccessNullPerPropertyModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessNullPerPropertyResponse_SuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            SetStaticAndApiValues();
            DispatcherMessage.Transactions.Add(new Transaction { TransactionObject = new DepositStateChangesTransaction() });
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultTest>();

            Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.UnsuccessNullPerPropertyModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_UnsuccessNullPerPropertyResponse_UnsuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            SetStaticAndApiValues();
            DispatcherMessage.Transactions.Add(new Transaction { TransactionObject = new DepositStateChangesTransaction() });
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultTest>();

            Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Fact]
        public async Task MediateOutFlow_SuccessFullNullResponse_SuccessfulResult()
        {
            DispatcherMessage.EndPointResponse = ResponseModelBuilder.SuccessFullNullResponseModel.ToJson();

            SetStaticAndApiValues();
            DispatcherMessage.Transactions.Add(new Transaction { TransactionObject = new DepositStateChangesTransaction() });
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultTest>();

            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Fact]
        public async Task MediateOutFlow_UnsuccessResponseWithDuplicateCode_UnsuccessResult()
        {
            DispatcherMessage.EndPointResponse = ResponseModelBuilder.UnsuccessDuplicateCodeResponseModel.ToJson();
            SetStaticAndApiValues();
            DispatcherMessage.Transactions.Add(new Transaction { TransactionObject = new DepositStateChangesTransaction() });
            DispatcherMessage.StaticValues[ConstVariables.KeyBlockAccountDuplicateCodes] = ResponseModelBuilder.UnsuccessDuplicateCodeResponseModel.ErrorCode;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultTest>();

            Assert.Equal(actual.Message, ResponseModelBuilder.UnsuccessDuplicateCodeResponseModel.Message);
            Assert.False(actual.IsSuccess);
        }

        #region Private Methods

        private void SetStaticAndApiValues()
        {
            DispatcherMessage.StaticValues[ConstVariables.KeyBlockAccountDuplicateCodes] = $",";
        }

        #endregion
    }
}