using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetProfiles.Builders.RequestModelBuilders;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetProfiles.Builders.RequestModelBuilders.ExceptionProperties;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetProfiles.Models;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetProfiles.Shared;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetProfiles
{
    public class MediateInFlow : MediatorInitializer<Mediator.Dgt.PodNotinou.GetProfiles.Mediator>
    {
        #region Private Methods

        private void SetApiConfigs()
        {
            DispatcherMessage.ApiOptions[Settings.ApiToken] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[Settings.MaxSize] = ConstVariables.SizeMaxValue;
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
            Assert.Equal(DispatcherMessage.RequestHeaders[ConstVariables.KeyApiToken].Single(), DispatcherMessage.ApiOptions[Settings.ApiToken]);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["primaryId"], BaseRequestModelBuilder.ValidModel.PrimaryId);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["primaryIdType"], BaseRequestModelBuilder.ValidModel.PrimaryIdType);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["owner"], BaseRequestModelBuilder.ValidModel.Owner.ToSafeString());
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["secondaryId"], BaseRequestModelBuilder.ValidModel.SecondaryId);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["secondaryIdType"], BaseRequestModelBuilder.ValidModel.SecondaryIdType);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["size"], BaseRequestModelBuilder.ValidModel.Size.ToSafeString());
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["offset"], BaseRequestModelBuilder.ValidModel.Offset.ToSafeString());
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["withContactInfo"], BaseRequestModelBuilder.ValidModel.ContactInfo.ToSafeString());
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings, expectedOutput);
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