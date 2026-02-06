using FluentAssertions;
using Mediator.In.Cms.CardAccountPaymentsList.Models;
using Newtonsoft.Json;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cms.CreditCard.CardAccountPaymentsList.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.Cms.CreditCard.CardAccountPaymentsList.Builders.ResultModelBuilder;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cms.CreditCard.CardAccountPaymentsList
{
    public class MediateOutFlow : MediatorInitializer<Mediator.In.Cms.CardAccountPaymentsList.Mediator>
    {
        #region Fields

        private readonly ResultDataModelBuilder _resultDataModelBuilder;
        private readonly ResponseModelBuilder _responseModelBuilder;

        #endregion

        #region Constructor

        public MediateOutFlow()
        {
            _resultDataModelBuilder = new ResultDataModelBuilder();
            _responseModelBuilder = new ResponseModelBuilder();
        }

        #endregion

        #region Private Methods

        private void SetStaticValues()
        {
            DispatcherMessage.StaticValues["CardAccountPaymentsListDuplicateCodes"] = RandomGenerator.StringMaker.GetNumeric(3);
        }

        #endregion

        [Fact]
        public async Task MediateOutFlow_UnSuccessResponse_UnSuccessResult()
        {
            DispatcherMessage.EndPointResponse = _responseModelBuilder.ValidFailedModel.ToJson();
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.Equal(actual.RsCode, RsCodeResource.UnknownError.ToSafeInt());
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Fact]
        public async Task MediateOutFlow_SuccessResponse_SuccessResult()
        {
            var response = @"";

            if (string.IsNullOrEmpty(response))
                DispatcherMessage.EndPointResponse = BaseResponseModelBuilder.ValidModel.ToJson();
            else
                DispatcherMessage.EndPointResponse = response;

            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            var expectedResultData = _resultDataModelBuilder.CreateSuccessful(BaseResponseModelBuilder.ValidModel);

            actual.ResultData.Should().BeEquivalentTo(expectedResultData);
            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.NullModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_ValidNullObjectResponse_SuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }
    }
}