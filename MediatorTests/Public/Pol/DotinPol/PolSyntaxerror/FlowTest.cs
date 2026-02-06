using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Pol.DotinPol.PolSyntaxerror
{
    public class FlowTest : MediatorInitializer<Mediator.Pol.PolSyntaxError.Mediator>
    {
        [Fact]
        public async Task Mediator_Success()
        {
            DispatcherMessage.SetExtraValue("RequestEntranceDateTime", DateTime.Now);
            DispatcherMessage.SetExtraValue("CbiGregorianDateTime", "2021-04-14T13:56:30");
            DispatcherMessage.SetExtraValue("CbiSolarDateTime", "1400-01-25T13:56:30");
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>
            {
                {"x-tx-id",new string[]{ "CT-1398-07-29-000000041" } },
                {"x-creditor-bic",new string[]{ "BBBBIRTHXXX" } },
                {"x-debtor-bic",new string[]{ "AAAAIRTHXXX" } },
                {"x-ip-date-time-gregorian",new string[]{ "2021-04-14T13:56:30" } },
                {"x-ip-date-time-solar",new string[]{ "1400-01-25T13:56:30" } },
            };
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                        ""messageStatus"": ""RJCT"",
                                                                        ""rejectDescription"": ""Your request has been rejected. For more information contact with our system administrators."",
                                                                        ""originalMessageType"": ""pacs.002"",
                                                                        ""originalMessage"": ""<?xml version=\""1.0\"" encoding=\""UTF-8\""?><Document></Document>"",
                                                                        ""transactionId"": ""MELI14000914232319735398560"",
                                                                        ""traceId"": ""22f37b3f-5605-11ec-9c89-0242ac110002""
                                                                    }");
            DispatcherMessage.EndPointModel = new EndPointModel();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.ResponseVO>
                                                      <rsCode>Success</rsCode>
                                                      <inputData>General</inputData>
                                                      <message>عمليات با موفقيت انجام شد</message>
                                                      <coreRSCode></coreRSCode>
                                                    </com.fanap.cms.service.valueobjects.ResponseVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("StatusCode :200", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("x-ip-date-time-gregorian", (IDictionary<string, string[]>)DispatcherMessage.ResponseHeaders);
            Assert.Contains("x-ip-date-time-solar", (IDictionary<string, string[]>)DispatcherMessage.ResponseHeaders);
        }

        [Fact]
        public async Task Mediator_Unsuccess()
        {
            DispatcherMessage.SetExtraValue("RequestEntranceDateTime", DateTime.Now);
            DispatcherMessage.SetExtraValue("CbiGregorianDateTime", "2021-04-14T13:56:30");
            DispatcherMessage.SetExtraValue("CbiSolarDateTime", "1400-01-25T13:56:30");
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>
            {
                {"x-tx-id",new string[]{ "CT-1398-07-29-000000041" } },
                {"x-creditor-bic",new string[]{ "BBBBIRTHXXX" } },
                {"x-debtor-bic",new string[]{ "AAAAIRTHXXX" } },
                {"x-ip-date-time-gregorian",new string[]{ "2021-04-14T13:56:30" } },
                {"x-ip-date-time-solar",new string[]{ "1400-01-25T13:56:30" } },
            };
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                        ""messageStatus"": ""RJCT"",
                                                                        ""rejectDescription"": ""Your request has been rejected. For more information contact with our system administrators."",
                                                                        ""originalMessageType"": ""pacs.002"",
                                                                        ""originalMessage"": ""<?xml version=\""1.0\"" encoding=\""UTF-8\""?><Document></Document>"",
                                                                        ""transactionId"": ""MELI14000914232319735398560"",
                                                                        ""traceId"": ""22f37b3f-5605-11ec-9c89-0242ac110002""
                                                                    }");
            DispatcherMessage.EndPointModel = new EndPointModel();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.ResponseVO>
                                                      <rsCode>InvalidInputData</rsCode>
                                                      <inputData>TransactionIdentification</inputData>
                                                      <message>اطلاعات ورودي صحيح نیست</message>
                                                      <coreRSCode></coreRSCode>
                                                    </com.fanap.cms.service.valueobjects.ResponseVO>";
            DispatcherMessage.IsSuccessStatusCode = false;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("StatusCode :400", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("x-ip-date-time-gregorian", (IDictionary<string, string[]>)DispatcherMessage.ResponseHeaders);
            Assert.Contains("x-ip-date-time-solar", (IDictionary<string, string[]>)DispatcherMessage.ResponseHeaders);
        }

        [Theory]
        [InlineData(@"{""errorMsg"": ""aaa"",""orgnlMsg"": ""bbb""}")]
        public async Task Mediator_InvalidRequestModel(string requestBody)
        {
            DispatcherMessage.SetExtraValue("RequestEntranceDateTime", DateTime.Now);
            DispatcherMessage.SetExtraValue("CbiGregorianDateTime", "2021-04-14T13:56:30");
            DispatcherMessage.SetExtraValue("CbiSolarDateTime", "1400-01-25T13:56:30");
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>
            {
                {"x-tx-id",new string[]{ "CT-1398-07-29-000000041" } },
                {"x-creditor-bic",new string[]{ "BBBBIRTHXXX" } },
                {"x-debtor-bic",new string[]{ "AAAAIRTHXXX" } },
                {"x-ip-date-time-gregorian",new string[]{ "2021-04-14T13:56:30" } },
                {"x-ip-date-time-solar",new string[]{ "1400-01-25T13:56:30" } },
            };
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(requestBody);
            DispatcherMessage.EndPointModel = new EndPointModel();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("StatusCode :400", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("x-ip-date-time-gregorian", (IDictionary<string, string[]>)DispatcherMessage.ResponseHeaders);
            Assert.Contains("x-ip-date-time-solar", (IDictionary<string, string[]>)DispatcherMessage.ResponseHeaders);
        }

        [Theory]
        [InlineData("", "BBBBIRTHXXX", "AAAAIRTHXXX")]
        public async Task Mediator_InvalidRequestHeaders(string xTid, string creditorBic, string debtorBic)
        {
            DispatcherMessage.SetExtraValue("RequestEntranceDateTime", DateTime.Now);
            DispatcherMessage.SetExtraValue("CbiGregorianDateTime", "2021-04-14T13:56:30");
            DispatcherMessage.SetExtraValue("CbiSolarDateTime", "1400-01-25T13:56:30");
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>
            {
                {"x-tx-id",new string[]{ xTid } },
                {"x-creditor-bic",new string[]{ creditorBic } },
                {"x-debtor-bic",new string[]{ debtorBic } },
                {"x-ip-date-time-gregorian",new string[]{ "2021-04-14T13:56:30" } },
                {"x-ip-date-time-solar",new string[]{ "1400-01-25T13:56:30" } },
            };
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                        ""messageStatus"": ""RJCT"",
                                                                        ""rejectDescription"": ""Your request has been rejected. For more information contact with our system administrators."",
                                                                        ""originalMessageType"": ""pacs.002"",
                                                                        ""originalMessage"": ""<?xml version=\""1.0\"" encoding=\""UTF-8\""?><Document></Document>"",
                                                                        ""transactionId"": ""MELI14000914232319735398560"",
                                                                        ""traceId"": ""22f37b3f-5605-11ec-9c89-0242ac110002""
                                                                    }");
            DispatcherMessage.EndPointModel = new EndPointModel();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("StatusCode :400", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("x-ip-date-time-gregorian", (IDictionary<string, string[]>)DispatcherMessage.ResponseHeaders);
            Assert.Contains("x-ip-date-time-solar", (IDictionary<string, string[]>)DispatcherMessage.ResponseHeaders);
        }
    }
}
