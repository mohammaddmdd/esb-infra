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
using Digital.Test.Unit.Mediators.Pod.CorePlatform.GetUserProfile.Builders.RequestModelBuilder;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.GetUserProfile
{
    public class MediateInFlow : MediatorInitializer<Mediator.Dgt.Pod.CorePlatform.GetUserProfile.Mediator>
    {
        [Theory]
        [MemberData(nameof(Token.InvalidModel), MemberType = typeof(Token))]
        public async Task MediateInFlow_GenerateInvalidNumber_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(BaseRequestModelBuilder.SuccessfulModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetApiOptionsValues();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["client_id"], BaseRequestModelBuilder.ValidModel.ClientId);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["client_secret"], BaseRequestModelBuilder.ValidModel.ClientSecret);
            Assert.Equal("text/plain", DispatcherMessage.ContentType);
            Assert.Contains("_token_issuer_", DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains("_token_", DispatcherMessage.RequestHeaders.Keys);
        }
        #region Private methods
        private void SetApiOptionsValues()
        {
            DispatcherMessage.ApiOptions["Dgt-PodCorePlatformGetUserProfile-TokenIssuer"] = RandomGenerator.StringMaker.GetNumeric(1);
        }
        #endregion
    }
}
