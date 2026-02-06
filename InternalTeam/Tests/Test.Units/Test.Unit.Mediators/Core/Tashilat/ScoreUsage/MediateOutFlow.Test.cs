using FluentAssertions;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Tashilat.ScoreUsage.Builders.ResponseModelBuilders;
using Test.Unit.Mediators.Core.Tashilat.ScoreUsage.Models;
using Test.Unit.Mediators.Core.Tashilat.ScoreUsage.Shareds;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Tashilat.ScoreUsage
{
    public class MediateOutFlow : MediatorInitializer<Mediator.In.Core.ScoreUsage.Mediator>
    {
        #region Private Methods

        private void SetStaticValues()
        {
            DispatcherMessage.StaticValues[Settings.DuplicateCodes] = RandomGenerator.StringMaker.GetNumeric(3);
        }

        #endregion

        [Fact]
        public async Task MediateOutFlow_UnsuccessResponse_UnsuccessResult()
        {
            DispatcherMessage.EndPointResponse = ResponseModelBuilder.UnsuccessWrongUsernameOrPasswordModel;
            SetStaticValues();
            DispatcherMessage.Transactions.Add(new Transaction { TransactionObject = new ScoreUsageTransaction() });
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);
            var message = await RequestManager.GetResultMessageByRsCode(RsCodeResource.WrongUsernameOrPassword.ToSafeInt());
            var expected = ResultTest.Create(message, null);

            Assert.Equal(actual.RsCode, expected.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Equal(actual.Message, expected.Message);
            Assert.Null(actual.ErrorList);
        }

        [Fact]
        public async Task MediateOutFlow_SuccessResponse_SuccessResult()
        {
            var response = @"";

            if (string.IsNullOrEmpty(response))
                DispatcherMessage.EndPointResponse = ResponseModelBuilder.SuccessModel;
            else
                DispatcherMessage.EndPointResponse = response;

            SetStaticValues();
            DispatcherMessage.Transactions.Add(new Transaction { TransactionObject = new ScoreUsageTransaction() });
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var transaction = DispatcherMessage.Transactions.Last();
            var transactionObject = (ScoreUsageTransaction)transaction.TransactionObject;

            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);
            var successMessage = await RequestManager.GetResultMessageByRsCode(RsCodeResource.SuccessResult.ToSafeInt());
            var deserializeResponse = await BaseResponseModelBuilder.SuccessModel.XmlDeserialize<ResponseTest>();
            var expected = ResultTest.Create(successMessage, deserializeResponse);

            Assert.Equal(ValidTestData.ContentType_Json, DispatcherMessage.ContentType);
            actual.Should().BeEquivalentTo(expected);
            Assert.Equal(expected.RsCode, actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
            Assert.Equal(deserializeResponse.RsCode, transactionObject.ErrorCode);
            Assert.Equal(actual.IsSuccess, transactionObject.IsSuccess);
            Assert.Equal(actual.Message, transactionObject.Message);
            Assert.Equal(deserializeResponse.TransactionCode, transactionObject.TransactionCode);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.NullModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_ValidNullObjectResponse_SuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            SetStaticValues();
            DispatcherMessage.Transactions.Add(new Transaction { TransactionObject = new ScoreUsageTransaction() });
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);
            var successMessage = await RequestManager.GetResultMessageByRsCode(RsCodeResource.SuccessResult.ToSafeInt());
            var deserializeResponse = await inputTest.RequestBody.XmlDeserialize<ResponseTest>();
            var expected = ResultTest.Create(successMessage, deserializeResponse);

            actual.Should().BeEquivalentTo(expected);
            Assert.Equal(expected.RsCode, actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
        }

        [Fact]
        public async Task MediateOutFlow_SuccessResponseWithOtherValues_SuccessResult()
        {
            DispatcherMessage.EndPointResponse = ResponseModelBuilder.ValidWithOtherValuesModel;

            SetStaticValues();
            DispatcherMessage.Transactions.Add(new Transaction { TransactionObject = new ScoreUsageTransaction() });
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);
            var successMessage = await RequestManager.GetResultMessageByRsCode(RsCodeResource.SuccessResult.ToSafeInt());
            var deserializeResponse = await ResponseModelBuilder.ValidWithOtherValuesModel.XmlDeserialize<ResponseTest>();
            var expected = ResultTest.Create(successMessage, deserializeResponse);

            actual.Should().BeEquivalentTo(expected);
            Assert.Equal(expected.RsCode, actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
        }
    }
}