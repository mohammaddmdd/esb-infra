using Xunit;
using System;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Mediator.Ex.PodIpg.SendOtp.Shared;
using Mediator.Ex.PodIpg.SendOtp.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Test.Unit.Mediators.Pod.Ipg.SendOtp.Builders.RequestModelBuilders;
using Test.Unit.Mediators.Pod.Ipg.SendOtp.Builders.RequestModelBuilders.Properties;

namespace Test.Unit.Mediators.Pod.Ipg.SendOtp
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.PodIpg.SendOtp.Mediator>
    {
        [Theory]
        [MemberData(nameof(KeyId.InvalidModel), MemberType = typeof(KeyId))]
        public async Task MediateInFlow_GenerateInvalidKeyId_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(CellphoneNumber.InvalidModel), MemberType = typeof(CellphoneNumber))]
        public async Task MediateInFlow_GenerateInvalidCellphoneNumber_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(IdentityType.InvalidModel), MemberType = typeof(IdentityType))]
        public async Task MediateInFlow_GenerateInvalidIdentityType_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(ResponseType.InvalidModel), MemberType = typeof(ResponseType))]
        public async Task MediateInFlow_GenerateInvalidResponseType_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(Scope.InvalidModel), MemberType = typeof(Scope))]
        public async Task MediateInFlow_GenerateInvalidScope_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(CodeLength.InvalidModel), MemberType = typeof(CodeLength))]
        public async Task MediateInFlow_GenerateInvalidCodeLength_ThrowsException(InputTest inputTest)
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

        /// <summary>
        /// this method return success result of inflow method of Mediator
        /// </summary>
        /// <param name="inputTest"></param>
        /// <returns></returns>

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidAllInputRequestData_SuccessResultInflow(InputTest inputTest)
        {
            AddApiOptions(DispatcherMessage);

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            JsonConvert.DeserializeObject<InputRequest>(inputTest.RequestBody);

            Assert.Null(DispatcherMessage.SecondaryBodyBytes);
            Assert.NotNull(DispatcherMessage.UrlEncodeParams);
            Assert.Equal(DispatcherMessage.ContentType, SendOtpConst.UrlEncodeContentType);
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey(SendOtpConst.Authorization));
        }

        #region PRIVATE METHODS

        private void AddApiOptions(DispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.ApiOptions.Add(SendOtpConst.PodIpgHeaders, SystemSettings.RequestManagerOptions.MediatorOptions[SendOtpConst.PodIpgHeaders]);

            dispatcherMessage.ApiOptions.Add(SendOtpConst.PodIpgSignature, SystemSettings.RequestManagerOptions.MediatorOptions[SendOtpConst.PodIpgSignature]);
        }

        #endregion
    }
}
