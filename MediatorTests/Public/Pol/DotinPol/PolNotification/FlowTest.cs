using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Models;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Pol.DotinPol.PolNotification
{
    public class FlowTest : MediatorInitializer<Mediator.Pol.PolNotification.Mediator>
    {
        [Fact]
        public async Task InvalidData_notificationCode_return_error400()
        {
            DispatcherMessage.SetExtraValue("RequestEntranceDateTime", DateTime.Now);
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>
            {
                {"x-tx-id",new string[]{ "CT-1400-01-31-0000000445" } },
                {"x-creditor-bic",new string[]{ "BBBBIRTHXXX" } },
                {"x-debtor-bic",new string[]{ "AAAAIRTHXXX" } },
                {"x-ip-date-time-gregorian",new string[]{ "2021-04-20T13:56:30" } },
                {"x-ip-date-time-solar",new string[]{ "1400-01-31T13:56:30" } },
            };
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""NotificationCode"": """",
                                                                    ""NotificationDescription"": ""Business Date has changes and Reg file is ready in FTP""
                                                                }");
            DispatcherMessage.EndPointModel = new EndPointModel();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("StatusCode :400", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("x-ip-date-time-gregorian", (IDictionary<string, string[]>)DispatcherMessage.ResponseHeaders);
            Assert.Contains("x-ip-date-time-solar", (IDictionary<string, string[]>)DispatcherMessage.ResponseHeaders);


        }

        [Fact]
        public async Task InvalidData_notificationDescription_return_error400()
        {
            DispatcherMessage.SetExtraValue("RequestEntranceDateTime", DateTime.Now);
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>
            {
                {"x-tx-id",new string[]{ "CT-1400-01-31-0000000445" } },
                {"x-creditor-bic",new string[]{ "BBBBIRTHXXX" } },
                {"x-debtor-bic",new string[]{ "AAAAIRTHXXX" } },
                {"x-ip-date-time-gregorian",new string[]{ "2021-04-20T13:56:30" } },
                {"x-ip-date-time-solar",new string[]{ "1400-01-31T13:56:30" } },
            };
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""NotificationCode"": ""N01"",
                                                                    ""NotificationDescription"": """"
                                                                }");
            DispatcherMessage.EndPointModel = new EndPointModel();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("StatusCode :400", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("x-ip-date-time-gregorian", (IDictionary<string, string[]>)DispatcherMessage.ResponseHeaders);
            Assert.Contains("x-ip-date-time-solar", (IDictionary<string, string[]>)DispatcherMessage.ResponseHeaders);


        }

        [Fact]
        public async Task ValidData_success_return_error200()
        {
            DispatcherMessage.SetExtraValue("RequestEntranceDateTime", DateTime.Now);
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>
            {
                {"x-tx-id",new string[]{ "CT-1400-01-31-0000000445" } },
                {"x-creditor-bic",new string[]{ "BBBBIRTHXXX" } },
                {"x-debtor-bic",new string[]{ "AAAAIRTHXXX" } },
                {"x-ip-date-time-gregorian",new string[]{ "2021-04-20T13:56:30" } },
                {"x-ip-date-time-solar",new string[]{ "1400-01-31T13:56:30" } },
            };
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""NotificationCode"": ""N01"",
                                                                    ""NotificationDescription"": ""Business Date has changes and Reg file is ready in FTP""
                                                                }");
            DispatcherMessage.EndPointModel = new EndPointModel();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.ResponseVO>
                                                      <rsCode>Success</rsCode>
                                                      <inputData>General</inputData>
                                                      <message>عمليات با موفقيت انجام شد</message>
                                                      <coreRSCode></coreRSCode>
                                                    </com.fanap.cms.service.valueobjects.ResponseVO>";
            DispatcherMessage.IsSuccessStatusCode = true; 
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("StatusCode :200", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("x-ip-date-time-gregorian", (IDictionary<string, string[]>)DispatcherMessage.ResponseHeaders);
            Assert.Contains("x-ip-date-time-solar", (IDictionary<string, string[]>)DispatcherMessage.ResponseHeaders);


        }

        [Fact]
        public async Task ValidData_unsuccess_return_error400_from_pol()
        {
            DispatcherMessage.SetExtraValue("RequestEntranceDateTime", DateTime.Now);
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>
            {
                {"x-tx-id",new string[]{ "CT-1400-01-31-0000000445" } },
                {"x-creditor-bic",new string[]{ "BBBBIRTHXXX" } },
                {"x-debtor-bic",new string[]{ "AAAAIRTHXXX" } },
                {"x-ip-date-time-gregorian",new string[]{ "2021-04-20T13:56:30" } },
                {"x-ip-date-time-solar",new string[]{ "1400-01-31T13:56:30" } },
            };
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""NotificationCode"": ""N01"",
                                                                    ""NotificationDescription"": ""Business Date has changes and Reg file is ready in FTP""
                                                                }");
            DispatcherMessage.EndPointModel = new EndPointModel();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.ResponseVO>
                                                      <rsCode>InvalidInputData</rsCode>
                                                      <inputData>General</inputData>
                                                      <message>اطلاعات ورودي صحيح نیست</message>
                                                      <coreRSCode></coreRSCode>
                                                    </com.fanap.cms.service.valueobjects.ResponseVO>";
            DispatcherMessage.IsSuccessStatusCode = false;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("StatusCode :400", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("x-ip-date-time-gregorian", (IDictionary<string, string[]>)DispatcherMessage.ResponseHeaders);
            Assert.Contains("x-ip-date-time-solar", (IDictionary<string, string[]>)DispatcherMessage.ResponseHeaders);


        }
    }
}
