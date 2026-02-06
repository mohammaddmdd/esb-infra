using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Cms.InsertCardPrintingRequest
{
    public class FlowTest : MediatorInitializer<Mediator.In.Cms.InsertCardPrintingRequest.Mediator>
    {
        public FlowTest()
        {
            DispatcherMessage.EndPointModel = new EndPointModel();
        }
        public static IEnumerable<object[]> invalidDatas = new List<object[]>()
        {
            new object[] {@"{""CardNumber"":""""}"},
           };

        [Theory]
        [MemberData(nameof(invalidDatas))]
        public async Task Mediator_InvalidData_ThrowException(string input)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });

        }

        [Fact]
        public async Task Mediator_ValidData_ReturnSuccessfulResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CardNumber"":""5022291000011633""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.ResponseVO>
                                                      <rsCode>Success</rsCode>
                                                      <inputData>General</inputData>
                                                      <message>عمليات با موفقيت انجام شد</message>
                                                      <coreRSCode></coreRSCode>
                                                    </com.fanap.cms.service.valueobjects.ResponseVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
          }
        [Fact]
        public async Task Mediator_InvalidData_ReturnUnsuccessfulResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CardNumber"":""5022291000011633""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.ResponseVO>
                                                      <rsCode>InvalidInputData</rsCode>
                                                      <inputData>CardPAN</inputData>
                                                      <message>اطلاعات ورودي صحيح نیست</message>
                                                      <coreRSCode></coreRSCode>
                                                    </com.fanap.cms.service.valueobjects.ResponseVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
