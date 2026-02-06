using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.ModernBanking.TransactionCeilingInfo.Builders.RequestModelBuilder;
using Test.Unit.Mediators.ModernBanking.TransactionCeilingInfo.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.ModernBanking.TransactionCeilingInfo.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.ModernBanking.TransactionCeilingInfo
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.In.ModernBanking.TransactionCeilingInfo.Mediator>
    {
        [Theory]
        [MemberData(nameof(TransactionType.InFlowInvalidData), MemberType = typeof(TransactionType))]
        public async Task MediateInFlow_InvalidTransactionType_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception exception)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(exception, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                {
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                }
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(TransferType.InFlowInvalidData), MemberType = typeof(TransferType))]
        public async Task MediateInFlow_InvalidTransferType_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception exception)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(exception, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                {
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                }
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_EmptyAccessToken_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception exception)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(exception, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.Equal(actual.ErrorList.Select(e => e.Code).FirstOrDefault(), RsCodeResource.NoValueHasBeenSentForTheMandatoryInputParameter.ToSafeInt());
            }
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidData_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            DispatcherMessage.RequestHeaders.Add(Consts.InputTokenName, new[] { RandomGenerator.StringMaker.GetBase64String() });
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(Consts.InputContentType, DispatcherMessage.ContentType);
            Assert.Equal(HttpMethodType.Get, DispatcherMessage.HttpMethod);

            Assert.NotEmpty(DispatcherMessage.EndPointModel.QueryStrings);
            var actual = DispatcherMessage.EndPointModel.QueryStrings;
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("TransactionType"), actual["input.trxType"]);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("TransferType"), actual["input.transferType"]);
        }
    }
}
