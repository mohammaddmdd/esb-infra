using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.MrIos.GetLink
{
    public class FlowTest : MediatorInitializer<Mediator.MrIos.GetLink.Mediator>
    {
        public Mediator.MrIos.GetToken.Mediator TokenMediator =>
            (Mediator.MrIos.GetToken.Mediator) Activator.CreateInstance(typeof(Mediator.MrIos.GetToken.Mediator));

        [Fact]
        public async Task mediator_HasNotToken_success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                ""TransactionId"":""C5163-E2e4f04f0afa54f5fb6ca6016f1292154-2571"",
	                ""AppGroupName"":""hamrahbank""}");

            DispatcherMessage.MediatorNamespaces.Add("Mediator.MrIos.GetToken");
            DispatcherMessage.MediatorNamespaces.Add("Mediator.MrIos.GetLink");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{
	                ""status"":""101"",
	                ""link"":""-1""}";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.True(DispatcherMessage.MediatorIndex == 0);
        }
        [Fact]
        public async Task mediator_GetToken_success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                ""TransactionId"":""C5163-E2e4f04f0afa54f5fb6ca6016f1292154-2571"",
	                ""AppGroupName"":""hamrahbank""}");

            DispatcherMessage.MediatorNamespaces.Add("Mediator.MrIos.GetToken");
            DispatcherMessage.MediatorNamespaces.Add("Mediator.MrIos.GetLink");


            await TokenMediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{
                 ""status"":""ok"",
                 ""token"":""QHGI193BVAWK1ilaT8YC3NYREENY7NTLS1YNJUUHXH0T37LTR57L""}";

            await TokenMediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var tokenInRedis = await CacheService.GetKey<string>("mrIosToken");
            Assert.Contains("QHGI193BVAWK1ilaT8YC3NYREENY7NTLS1YNJUUHXH0T37LTR57L",tokenInRedis);


        }

        [Fact]
        public async Task mediator_GetLink_unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                ""TransactionId"":""C5163-E2e4f04f0afa54f5fb6ca6016f1292154-2571"",
	                ""AppGroupName"":""hamrahbank""}");

            DispatcherMessage.MediatorNamespaces.Add("Mediator.MrIos.GetToken");
            DispatcherMessage.MediatorNamespaces.Add("Mediator.MrIos.GetLink");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{
	                ""status"":""200"",
	                ""link"":""-1""}";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1038",DispatcherMessage.EndPointResponse.Replace('"',' '));
        }

    }
}
