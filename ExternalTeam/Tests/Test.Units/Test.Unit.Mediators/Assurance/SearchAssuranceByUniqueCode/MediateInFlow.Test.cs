using System.Text;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Xunit;
using Test.Unit.Mediators.Assurance.SearchAssuranceByUniqueCode.Builders.RequestModelBuilder;
using System;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Assurance.SearchAssuranceByUniqueCode
{
    public class MediateInFlow : MediatorInitializer<Mediator.Dgt.Assurance.SearchAssuranceByUniqueCode.Mediator>
    {
        [Theory]
        [MemberData(nameof(UniqueCode.InvalidModel), MemberType = typeof(UniqueCode))]
        public async Task MediateInFlow_GenerateInvalidIdUniqeCode_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(BaseRequestModelBuilder.SuccessfulModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulRequest_Successful(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetApiOptionValues();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
            Assert.Equal("text/xml", DispatcherMessage.ContentType);
            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
            Assert.Contains("SOAPAction", DispatcherMessage.RequestHeaders.Keys);
        }
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessfulModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_InpureRequest_Successful(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetApiOptionValues();
            DispatcherMessage.SetExtraValue($"REQUEST-{DispatcherMessage.GetMediatorName()}", BaseRequestModelBuilder.ValidModel.ToJson());
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
            Assert.Equal("text/xml", DispatcherMessage.ContentType);
            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
            Assert.Contains("SOAPAction", DispatcherMessage.RequestHeaders.Keys);
        }
        #region Private Method
        private void SetApiOptionValues()
        {
            DispatcherMessage.ApiOptions["CentrallDgtPolicyAssuranceUsername"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["CentrallDgtPolicyAssurancePassword"] = RandomGenerator.StringMaker.Get();
        }
        #endregion
    }
}
