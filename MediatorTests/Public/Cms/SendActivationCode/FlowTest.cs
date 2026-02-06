using Xunit;
using Newtonsoft.Json;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Mediator.Ex.Cms.Sahand.SendActivationCode.Models;
using Mediator.Ex.Cms.Sahand.SendActivationCode.Shared;
using System.Collections.Generic;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.BTM.Helpers;

namespace MediatorTests.Public.Cms.SendActivationCode
{
    public class FlowTest : MediatorInitializer<Mediator.Ex.Cms.Sahand.SendActivationCode.Mediator>
    {
        [Theory]
        [MemberData(nameof(DataGenerator.ExceptionInFlowData), MemberType = typeof(DataGenerator))]
        public async Task Mediator_InvalidData_ESBThrowException(object inputReq)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
           // DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputReq.ToJson());
            DispatcherMessage.SetExtraValue(SendActivationCodeConst.DecryptedRequest, inputReq.ToJson());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var result = JsonConvert.DeserializeObject<UnSuccessModel>(DispatcherMessage.EndPointResponse);

            Assert.NotNull(result);
            Assert.Equal((int)SahandStatusType.BusinessException, result.Status);
        }
        [Fact]
        public async Task Mediator_ValidData_SuccessResultFromCMS()
        {
            DispatcherMessage.EndPointResponse = GetSuccessResponse();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var result = JsonConvert.DeserializeObject<SuccessModel>(DispatcherMessage.EndPointResponse);

            Assert.NotNull(result);
            Assert.Equal((int)SahandStatusType.Success, result.Status);
        }
        [Fact]
        public async Task Mediator_InValidData_UnSuccessResultFromCMS()
        {
            var unsuccessData = @"<com.fanap.cms.service.valueobjects.SendEMVTokenActivationCodeResponseVO><rsCode>Duplicate</rsCode><inputData>TransactionId</inputData><message>شماره پیگیری تکراری است</message><coreRSCode></coreRSCode></com.fanap.cms.service.valueobjects.SendEMVTokenActivationCodeResponseVO>";
            DispatcherMessage.EndPointResponse = unsuccessData;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);


            var endPointResponse = JsonConvert.DeserializeObject<UnSuccessModel>(DispatcherMessage.EndPointResponse);

            Assert.NotNull(endPointResponse);
            Assert.Equal((int)SahandStatusType.BusinessException, endPointResponse.Status);
            Assert.NotNull(endPointResponse.Result);
        }



        private string GetSuccessResponse()
        {
            return @"<com.fanap.cms.service.valueobjects.SendEMVTokenActivationCodeResponseVO><rsCode>Success</rsCode><inputData>General</inputData><message>عمليات با موفقيت انجام شد</message><coreRSCode></coreRSCode><trace>565</trace><identifier>02896300016</identifier><uniqueReference>1000009</uniqueReference><correlationId>200000003</correlationId></com.fanap.cms.service.valueobjects.SendEMVTokenActivationCodeResponseVO>";
        }

    }
}
