using Xunit;
using System;
using System.Linq;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cms.Card.IssueVirtualCard.Builders.RequestModelBuilder;
using System.Collections.Generic;
using Test.Unit.Mediators.Cms.Card.IssueVirtualCard.Builders.RequestModelBuilder.Properties;
using Mediator.In.Cms.IssueVirtualCard.Shared;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Apache.NMS;
using System.Text;

namespace Test.Unit.Mediators.Cms.Card.IssueVirtualCard
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.In.Cms.IssueVirtualCard.Mediator>
    {
        public MediateInFlowTest()
        {
            FillOptionsData();
        }
        [Theory]
        [MemberData(nameof(CustomerNumber.InFlowInvalidData), MemberType = typeof(CustomerNumber))]
        public async Task MediateInFlow_GenerateInvalidDataCustomerNumber_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
            }
        }
        [Theory]
        [MemberData(nameof(BranchCode.InFlowInvalidData), MemberType = typeof(BranchCode))]
        public async Task MediateInFlow_GenerateInvalidDataBranchCode_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
            }
        }
        [Theory]
        [MemberData(nameof(CardGroupCode.InFlowInvalidData), MemberType = typeof(CardGroupCode))]
        public async Task MediateInFlow_GenerateInvalidDataOrganizationId_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
            }
        }
        [Theory]
        [MemberData(nameof(DepositNumber.InFlowInvalidData), MemberType = typeof(DepositNumber))]
        public async Task MediateInFlow_GenerateInvalidDataDepositNumber_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
            }
        }
        [Theory]
        [MemberData(nameof(FeePayType.InFlowInvalidData), MemberType = typeof(FeePayType))]
        public async Task MediateInFlow_GenerateInvalidDataFeePayType_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
            }
        }
        [Theory]
        [MemberData(nameof(IsReal.InFlowInvalidData), MemberType = typeof(IsReal))]
        public async Task MediateInFlow_GenerateInvalidDataIsReal_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
            }
        }
        [Theory]
        [MemberData(nameof(TransactionId.InFlowInvalidData), MemberType = typeof(TransactionId))]
        public async Task MediateInFlow_GenerateInvalidDataTransactionId_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
            }
        }
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidData_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var queueRequest = DispatcherMessage.QueueRequest;
            Assert.NotNull(queueRequest);
            Assert.Equal(Consts.ContentType, DispatcherMessage.ContentType);
            Assert.Equal(DispatcherMessage.EndPointModel.EndPointUri, queueRequest.ConnectionUriString.ToUpper());
            Assert.Equal(DispatcherMessage.ApiOptions[Consts.ConnectionName], queueRequest.ConnectionName.ToUpper());
            Assert.Equal(Consts.WriteQueue, DispatcherMessage.QueueRequest.WriteQueue);
            Assert.Equal(Consts.ReadQueue, DispatcherMessage.QueueRequest.ReadQueue);
            Assert.Equal(DispatcherMessage.ApiOptions[Consts.UserName], queueRequest.UserName);
            Assert.Equal(DispatcherMessage.ApiOptions[Consts.Password], queueRequest.Password);
            Assert.Equal(DispatcherMessage.RequestId, queueRequest.RequestId);
            Assert.False(queueRequest.IsAsync);
            Assert.Equal(DispatcherMessage.GetRequestTimeout(), queueRequest.RequestTimeout);
            Assert.True(queueRequest.ConsumerListenerIsActive);
            Assert.Equal(QueueRequestReadWrite.TextMessage, queueRequest.ReadWriteMode);
            Assert.Equal(AcknowledgementMode.ClientAcknowledge, queueRequest.AcknowledgementMode);
            Assert.Equal(MsgPriority.VeryHigh, DispatcherMessage.QueueRequest.Priority);
            Assert.False(DispatcherMessage.QueueRequest.SendNmsReplyTo);
            Assert.Equal(ActiveMqPropertyType.String, DispatcherMessage.QueueRequest.properties.First().Item1);
            Assert.Equal("method", DispatcherMessage.QueueRequest.properties.First().Item2);
            Assert.Equal(Consts.CmsMethod, DispatcherMessage.QueueRequest.properties.First().Item3);
        }
        #region PrivateMethods
        private void FillOptionsData()
        {
            DispatcherMessage.EndPointModel.EndPointUri = RandomGenerator.StringMaker.Get();
            DispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>();
            DispatcherMessage.ApiOptions = new Dictionary<string, string>
            {
                { Consts.UserName,RandomGenerator.StringMaker.Get()},
                { Consts.Password,RandomGenerator.StringMaker.Get()},
                { Consts.ConnectionName,RandomGenerator.StringMaker.Get()},
             };
        }
        #endregion
    }
}
