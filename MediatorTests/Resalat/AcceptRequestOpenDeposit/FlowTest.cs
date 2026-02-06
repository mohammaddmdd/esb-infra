using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Resalat.AcceptRequestOpenDeposit
{
    public class FlowTest: MediatorInitializer<Mediator.Hamyari.AcceptRequestOpenDeposit.Mediator>
    {
        [Fact]
        public async Task Mediator_ValidData_Success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                ""RequestVersion"":""309584"", 
                    ""SerialNumber"":""2007/25655""}");
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"223.8000.2595.1";
            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK;
            DispatcherMessage.ContentType = "text/plain; charset=utf-8";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' ')); 
            Assert.Contains("DepositNumber : 223.8000.2595.1", DispatcherMessage.EndPointResponse.Replace('"', ' ')); 
        }

        [Fact]
        public async Task Mediator_InvalidData_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                ""RequestVersion"":""309584"", 
                    ""SerialNumber"":""2007/25655""}");
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{""ErrorCode"": 26000,
                                        ""Message"": ""درخواست مورد نظر وجود ندارد""}";
            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.InternalServerError;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

    }
}
