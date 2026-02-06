using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.NotificationInquiryProfile.Builders.RequestModelBuilder;
using Digital.Test.Unit.Mediators.Pod.Notinou.NotificationInquiryProfile.Builders.RequestModelBuilder.Properties;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.NotificationInquiryProfile
{
    public class MediateInFlow : MediatorInitializer<Mediator.Dgt.PodNotinou.NotificationInquiryProfile.Mediator>
    {
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            AddApiOptions(DispatcherMessage);
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Null(DispatcherMessage.SecondaryBodyBytes);
            Assert.Contains("apiToken", DispatcherMessage.RequestHeaders.Keys);
            Assert.Equal("text/plain", DispatcherMessage.ContentType);
            Assert.Null(DispatcherMessage.SecondaryBodyBytes);
            Assert.Contains("size", DispatcherMessage.EndPointModel.QueryStrings.Keys);
            Assert.Contains("offset", DispatcherMessage.EndPointModel.QueryStrings.Keys);
            Assert.Contains("owner", DispatcherMessage.EndPointModel.QueryStrings.Keys);
            Assert.Contains("primaryId", DispatcherMessage.EndPointModel.QueryStrings.Keys);
            Assert.Contains("primaryIdType", DispatcherMessage.EndPointModel.QueryStrings.Keys);
        }

        [Theory]
        [MemberData(nameof(AllEmptySize.InvalidModelSizeExceed), MemberType = typeof(AllEmptySize))]
        public async Task MediateInFlow_AllEmpty_ThrowsException(InputTest inputTest)
        {
            try
            {
                AddApiOptions(DispatcherMessage);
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
                AddApiOptions(DispatcherMessage);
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

        #region private methods

        private void AddApiOptions(DispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.ApiOptions["NotinouToken"] = RandomGenerator.StringMaker.Get();
            dispatcherMessage.StaticValues["MaxSize"] = RandomGenerator.StringMaker.GetNumeric(3).ToSafeString();
        }

        #endregion
    }
}
