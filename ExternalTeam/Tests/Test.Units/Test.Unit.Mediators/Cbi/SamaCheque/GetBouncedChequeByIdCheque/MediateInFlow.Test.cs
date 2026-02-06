using Xunit;
using System;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Test.Unit.Mediators.Cbi.SamaCheque.GetBouncedChequeByIdCheque.Builders.RequestModelBuilder;

namespace Test.Unit.Mediators.Cbi.SamaCheque.GetBouncedChequeByIdCheque
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.SamaCheque.GetBouncedChequeByIdCheque.Mediator>
    {
        [Theory]
        [MemberData(nameof(RequestInfo.InvalidModel), MemberType = typeof(RequestInfo))]
        public async Task MediateInFlow_GenerateInvalidRequestInfo_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(RequestInfo.StringInvalidModel), MemberType = typeof(RequestInfo))]
        public async Task MediateInFlow_GenerateStringInvalidRequestInfo_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(IdCheque.InvalidModel), MemberType = typeof(IdCheque))]
        public async Task MediateInFlow_GenerateInvalidIdCheque_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(IdCheque.StringInvalidModel), MemberType = typeof(IdCheque))]
        public async Task MediateInFlow_GenerateStringInvalidIdCheque_ThrowsException(InputTest inputTest)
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
        public async Task MediateInFlow_SuccessfulRequest_Successful(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.ApiOptions["SamachequeUserName"] = SystemSettings.RequestManagerOptions.MediatorOptions["SamachequeUserName"];
            DispatcherMessage.ApiOptions["SamachequePassword"] = SystemSettings.RequestManagerOptions.MediatorOptions["SamachequePassword"];

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
            Assert.Contains("Authorization", DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains("SOAPAction", DispatcherMessage.RequestHeaders.Keys);
        }
    }
}
