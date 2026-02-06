using Digital.Test.Unit.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;
using Xunit;
using System.Linq;
using System.Threading.Tasks;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Mediators.Notinou.GetProfileEvents.Builders.RequestModelBuilder;
using Digital.Test.Unit.Mediators.Notinou.GetProfileEvents.Shared;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetProfileEvents.Builders.RequestModelBuilder;

namespace Digital.Test.Unit.Mediators.Notinou.GetProfileEvents
{
    public class MediateInFlow : MediatorInitializer<Mediator.Dgt.PodNotinou.GetProfileEvents.Mediator>
    {
        [Theory]
        [MemberData(nameof(PrimaryId.InvalidModel), MemberType = typeof(PrimaryId))]
        public async Task MediateInFlow_GenerateInvalidPrimaryId_ThrowsException(InputTest inputTest)
        {
            try
            {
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
        [Theory]
        [MemberData(nameof(PrimaryIdType.InvalidModel), MemberType = typeof(PrimaryIdType))]
        public async Task MediateInFlow_GenerateInvalidPrimaryIdType_ThrowsException(InputTest inputTest)
        {
            try
            {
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
        [Theory]
        [MemberData(nameof(Size.InvalidModelSizeExceed), MemberType = typeof(Size))]
        public async Task MediateInFlow_GenerateInvalid_Size_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.ApiOptions[ConstVariables.MaxSize] = ConstVariables.MaxSizeValue.ToSafeString();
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
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessfulModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetApiValues();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["offset"], BaseRequestModelBuilder.ValidModel.Offset.ToSafeString());
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["size"], BaseRequestModelBuilder.ValidModel.Size.ToSafeString());
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["owner"], BaseRequestModelBuilder.ValidModel.Owner.ToSafeString());
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["primaryId"], BaseRequestModelBuilder.ValidModel.PrimaryId);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["primaryIdType"], BaseRequestModelBuilder.ValidModel.PrimaryIdType);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["secondaryId"], BaseRequestModelBuilder.ValidModel.SecondaryId);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["secondaryIdType"], BaseRequestModelBuilder.ValidModel.SecondaryIdType);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["withSecondaries"], BaseRequestModelBuilder.ValidModel.WithSecondaries.ToSafeString());
            Assert.Equal(ConstVariables.TextPlainContentType, DispatcherMessage.ContentType);
            Assert.Contains(ConstVariables.KeyToken, DispatcherMessage.RequestHeaders.Keys);
            Assert.Equal(ValidTestData.HttpMethodGet.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
        }
        #region Private methods
        private void SetApiValues()
        {
            DispatcherMessage.ApiOptions[ConstVariables.ValueToken] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[ConstVariables.MaxSize] = RandomGenerator.IntegerMaker.Get(1, 1).ToSafeString();
        }
    }
    #endregion
}
