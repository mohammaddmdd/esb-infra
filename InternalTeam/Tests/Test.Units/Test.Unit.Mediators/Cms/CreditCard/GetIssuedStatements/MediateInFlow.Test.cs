using Apache.NMS;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cms.CreditCard.GetIssuedStatements.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cms.CreditCard.GetIssuedStatements.Builders.RequestModelBuilder.ExceptionProperties;
using Test.Unit.Mediators.Cms.CreditCard.GetIssuedStatements.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cms.CreditCard.GetIssuedStatements
{
    public class MediateInFlow : MediatorInitializer<Mediator.In.Cms.GetIssuedStatements.Mediator>
    {
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            SetApiOptions();
            DispatcherMessage.EndPointModel.EndPointUri = RandomGenerator.StringMaker.Get();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(DispatcherMessage.RequestId, DispatcherMessage.QueueRequest.RequestId);
            Assert.Equal(DispatcherMessage.ApiOptions[ConstVariables.ConnectionName], DispatcherMessage.QueueRequest.ConnectionName);
            Assert.Equal(DispatcherMessage.GetEndPoint().ToLower(), DispatcherMessage.QueueRequest.ConnectionUriString.ToLower());
            Assert.Equal(OutputRequest.Create(BaseRequestModelBuilder.ValidModel).ToSafeJson(), DispatcherMessage.QueueRequest.Content);
            Assert.Equal(ConstVariables.WriteQueue, DispatcherMessage.QueueRequest.WriteQueue);
            Assert.Equal(ConstVariables.ReadQueue, DispatcherMessage.QueueRequest.ReadQueue);
            Assert.False(DispatcherMessage.QueueRequest.IsAsync);
            Assert.Equal(DispatcherMessage.GetRequestTimeout(), DispatcherMessage.QueueRequest.RequestTimeout);
            Assert.True(DispatcherMessage.QueueRequest.ConsumerListenerIsActive);
            Assert.Equal(QueueRequestReadWrite.TextMessage, DispatcherMessage.QueueRequest.ReadWriteMode);
            Assert.Equal(AcknowledgementMode.ClientAcknowledge, DispatcherMessage.QueueRequest.AcknowledgementMode);
            Assert.Equal(DispatcherMessage.ApiOptions[ConstVariables.QueueUsername], DispatcherMessage.QueueRequest.UserName);
            Assert.Equal(DispatcherMessage.ApiOptions[ConstVariables.QueuePassword], DispatcherMessage.QueueRequest.Password);
            Assert.Null(DispatcherMessage.QueueRequest.ExtraData);
            Assert.Equal(MsgPriority.VeryHigh, DispatcherMessage.QueueRequest.Priority);
            Assert.False(DispatcherMessage.QueueRequest.SendNmsReplyTo);
            Assert.Equal(ActiveMqPropertyType.String, DispatcherMessage.QueueRequest.properties.First().Item1);
            Assert.Equal("method", DispatcherMessage.QueueRequest.properties.First().Item2);
            Assert.Equal(ConstVariables.ServiceName, DispatcherMessage.QueueRequest.properties.First().Item3);
        }

        [Theory]
        [MemberData(nameof(CardAccountGroupCode.InvalidModel), MemberType = typeof(CardAccountGroupCode))]
        public async Task MediateInFlow_GenerateInvalidCardAccountGroupCode_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(IssueDate.InvalidModel), MemberType = typeof(IssueDate))]
        public async Task MediateInFlow_GenerateInvalidIssueDate_ThrowsException(InputTest inputTest)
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

        private void SetApiOptions()
        {
            DispatcherMessage.ApiOptions[ConstVariables.ConnectionName] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[ConstVariables.QueueUsername] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[ConstVariables.QueuePassword] = RandomGenerator.StringMaker.Get();
        }
    }
}