using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Podium.VirtualBillReceipt.Builders.RequestModelBuilders;
using Digital.Test.Unit.Mediators.Pod.Podium.VirtualBillReceipt.Builders.RequestModelBuilders.Properties;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Podium.VirtualBillReceipt
{
    public class MediateInFlow : MediatorInitializer<Mediator.Dgt.PodDgt.VirtualBillReceipt.Mediator>
    {

        [Theory]
        [MemberData(nameof(RefId.InvalidModel), MemberType = typeof(RefId))]
        public async Task MediateInFlow_GenerateInvalidRefId_ThrowsException(InputTest inputTest)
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
            }
        }

        [Theory]
        [MemberData(nameof(PayId.InvalidModel), MemberType = typeof(PayId))]
        public async Task MediateInFlow_GenerateInvalidPayId_ThrowsException(InputTest inputTest)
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
            }
        }
        [Theory]
        [MemberData(nameof(SendDate.InvalidModel), MemberType = typeof(SendDate))]
        public async Task MediateInFlow_GenerateInvalidSendDate_ThrowsException(InputTest inputTest)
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
            }
        }

        [Theory]
        [MemberData(nameof(BillId.InvalidModel), MemberType = typeof(BillId))]
        public async Task MediateInFlow_GenerateInvalidBillId_ThrowsException(InputTest inputTest)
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
            }
        }

        [Theory]
        [MemberData(nameof(PayDate.InvalidModel), MemberType = typeof(PayDate))]
        public async Task MediateInFlow_GenerateInvalidPayDate_ThrowsException(InputTest inputTest)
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
            }
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetStaticAndApiValues();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal("application/x-www-form-urlencoded", DispatcherMessage.ContentType);
            Assert.NotNull(DispatcherMessage.UrlEncodeParams);
            Assert.Null(DispatcherMessage.SecondaryBodyBytes);
            Assert.Contains("_token_issuer_", DispatcherMessage.RequestHeaders.Keys);
        }

        #region PrivateMethod
        private void SetStaticAndApiValues()
        {
            DispatcherMessage.ApiOptions["PodToken"] = "40eb3cc9f1b64bd9a9c574ca4d4ed18d";
            DispatcherMessage.ApiOptions["PodDgtTeleKishScApiKey"] = "343b2c22afca4e9d8b7ffa06b194a6ad";
            DispatcherMessage.StaticValues["ScProductIdToken"] = "1240070";
            DispatcherMessage.StaticValues["PodDgtTokenIssuer"] = "1";
        }
        #endregion

    }
}
