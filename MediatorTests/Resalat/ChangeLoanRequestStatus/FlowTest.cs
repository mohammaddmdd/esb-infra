using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Resalat.ChangeLoanRequestStatus
{
    public class FlowTest : MediatorInitializer<Mediator.Hamyari.ChangeLoanRequestStatus.Mediator>
    {
        public FlowTest()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

        }
        [Fact]
        public async Task Mediator_WithValidData_ReturnSuccessfullResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""SerialNumber"": ""2101/118327"",
                                                                    ""PanelType"":""InternetBankPanel"",
                                                                    ""RequestVersion"":475008,
                                                                    ""Comment"":""test"",
                                                                    ""Status"":1,
                                                                    ""CustomerNumber"":""401078"",
                                                                    }");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK;
            DispatcherMessage.EndPointResponse = "";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_WithEmptyPanelType_ReturnUnSuccessfullResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""SerialNumber"": ""2101/118327"",
                                                                    ""PanelType"":"""",
                                                                    ""RequestVersion"":475008,
                                                                    ""Comment"":""test"",
                                                                    ""Status"":1,
                                                                    ""CustomerNumber"":""401078"",
                                                                    }");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_WithEmptyCustomerNumber_ReturnUnSuccessfullResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""SerialNumber"": ""2101/118327"",
                                                                    ""PanelType"":""InternetBankPanel"",
                                                                    ""RequestVersion"":475008,
                                                                    ""Comment"":""test"",
                                                                    ""Status"":1,
                                                                    ""CustomerNumber"":"""",
                                                                    }");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_WithEmptyStatus_ReturnUnSuccessfullResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""SerialNumber"": ""2101/118327"",
                                                                    ""PanelType"":""InternetBankPanel"",
                                                                    ""RequestVersion"":475008,
                                                                    ""Comment"":""test"",
                                                                    ""CustomerNumber"":""401078"",
                                                                    }");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_WithEmptyRequestVersion_ReturnUnSuccessfullResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""SerialNumber"": ""2101/118327"",
                                                                    ""PanelType"":""InternetBankPanel"",
                                                                    ""Comment"":""test"",
                                                                    ""Status"":1,
                                                                    ""CustomerNumber"":""401078"",
                                                                    }");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_WithEmptySerialNumber_ReturnUnSuccessfullResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""SerialNumber"": """",
                                                                    ""PanelType"":""InternetBankPanel"",
                                                                    ""RequestVersion"":475008,
                                                                    ""Comment"":""test"",
                                                                    ""Status"":1,
                                                                    ""CustomerNumber"":""401078"",
                                                                    }");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_WithInvalidStatus_ReturnUnSuccessfullResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""SerialNumber"": ""2101/118327"",
                                                                    ""PanelType"":""InternetBankPanel"",
                                                                    ""RequestVersion"":475008,
                                                                    ""Comment"":""test"",
                                                                    ""Status"":4,
                                                                    ""CustomerNumber"":""401078"",
                                                                    }");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_WithInvalidPanelType_ReturnUnSuccessfullResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""SerialNumber"": ""2101/118327"",
                                                                    ""PanelType"":""test"",
                                                                    ""RequestVersion"":475008,
                                                                    ""Comment"":""test"",
                                                                    ""Status"":1,
                                                                    ""CustomerNumber"":""401078"",
                                                                    }");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_WithInvalidData_ReturnUnSuccessfullResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""SerialNumber"": ""2101/118327"",
                                                                    ""PanelType"":""InternetBankPanel"",
                                                                    ""RequestVersion"":475008,
                                                                    ""Comment"":""test"",
                                                                    ""Status"":1,
                                                                    ""CustomerNumber"":""401078"",
                                                                    }");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
            DispatcherMessage.EndPointResponse = @"{
    ""ModelStateErrors"": null,
    ""ErrorCode"": 26001,
    ""Message"": ""امکان تغییر وضعیت درخواست مورد نظر به وضعیت جدید مشخص شده وجود ندارد.""
}";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
