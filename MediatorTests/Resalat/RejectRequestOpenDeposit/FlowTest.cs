using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Resalat.RejectRequestOpenDeposit
{
   public class FlowTest : MediatorInitializer<Mediator.Hamyari.RejectRequestOpenDeposit.Mediator>
    {

        [Fact]
        public async Task Mediator_ValidData_Success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                            ""comment"": ""test"",
                            ""requestVersion"": ""310073"",
                            ""serialNumber"": ""2008/25785""}");
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"";
            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_InvalidData_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                            ""comment"": ""test"",
                            ""requestVersion"": ""310073"",
                            ""serialNumber"": ""2008/25785""}");
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{
                ""ErrorCode"":26001,
                ""Message"":""امکان تغییر وضعیت درخواست مورد نظر به وضعیت جدید مشخص شده وجود ندارد.""}";
            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.InternalServerError;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("تغییر وضعیت درخواست مورد نظر به وضعیت جدید", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
