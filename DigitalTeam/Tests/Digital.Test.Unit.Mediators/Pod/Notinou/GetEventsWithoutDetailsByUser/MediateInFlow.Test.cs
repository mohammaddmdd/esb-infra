using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetailsByUser.Builders.RequestModelBuilder;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetailsByUser.Builders.RequestModelBuilder.ExceptionProperties;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetailsByUser.Models;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetailsByUser.Shared;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetailsByUser
{
    public class MediateInFlow : MediatorInitializer<Mediator.Dgt.PodNotinou.GetEventsWithoutDetailsByUser.Mediator>
    {
        #region Private Methods

        private void SetApiConfigs()
        {
            DispatcherMessage.ApiOptions[Settings.ApiToken] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[Settings.MaxSize] = ConstVariables.MaxSize;
        }

        #endregion

        [Fact]
        public async Task MediateInFlow_SuccessRequest_Success()
        {
            SetApiConfigs();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(BaseRequestModelBuilder.SuccessRequestModel.ToJson());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(ValidTestData.HttpMethodGet.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.Equal(DispatcherMessage.RequestHeaders[ConstVariables.KeyApiToken].Single(), DispatcherMessage.ApiOptions[Settings.ApiToken]);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings, OutputRequestTest.Create(BaseRequestModelBuilder.SuccessRequestModel));
        }

        [Theory]
        [MemberData(nameof(Size.MaxSizeModel), MemberType = typeof(Size))]
        public async Task MediateInFlow_GenerateMoreThanMaxValueSize_ThrowsException(InputTest inputTest)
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