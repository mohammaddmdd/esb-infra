using Mediator.In.Insurance.IntroductionLetterIssue.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Insurance.IntroductionLetterIssue
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Insurance.IntroductionLetterIssue.Mediator>
        {
            [Theory]
            [MemberData(nameof(DataGenerator.ExceptionInFlowData), MemberType = typeof(DataGenerator))]
            public async Task Mediator_InvalidData_ESBThrowException(object inputReq)
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputReq.ToJson());
                await Assert.ThrowsAsync<MediatorException>(async () =>
                {
                    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                });
            }
             
        }

        public class OutflowTest : MediatorInitializer<Mediator.In.Insurance.IntroductionLetterIssue.Mediator>
        {

            [Fact]
            public async Task Mediator_WhenDataIsValid_RerurnSuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateSuccessResponse();
                DispatcherMessage.ApiOptions.Add("InsuranceSessionIdExpireDate", "90");
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);

                Assert.NotNull(result);
                Assert.True(result.IsSuccess);
                Assert.Equal(1, result.RsCode);
            }

            [Fact]
            public async Task Mediator_WhenDataIsInvalid_ReturnUnsuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessResponse();
                DispatcherMessage.ApiOptions.Add("InsuranceSessionIdExpireDate", "90");
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);

                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
            }

            #region
            private string GenerateSuccessResponse()
            {
                return @"{
                            ""success"": true,
                            ""hasError"": false,
                            ""validations"": [],
                            ""request"": {
                                ""success"": false,
                                ""hasError"": false,
                                ""validations"": null,
                                ""markazPezeshkiID"": 588,
                                ""bimehShodehID"": 70373,
                                ""enferadiGoroohi"": 1,
                                ""khedmatPezeshkiID"": 64,
                                ""tarikhBastari"": 1640809800000,
                                ""tarikhHazineh"": 1640690670007,
                                ""mablaghTaahod"": 100000.0,
                                ""naamPezeshk"": null,
                                ""sharh"": ""بستری تست"",
                                ""noeTakhasosID"": null,
                                ""ellatEslahID"": null,
                                ""refID"": ""97f0b21f-387c-4590-bfe0-29b941d771d4"",
                                ""username"": ""majazi"",
                                ""karbarWeb"": "" \tلیلا اسدزاده - 2296225144""
                            },
                            ""shomarehMoarefinameh"": ""1510/2/0/100/100/0/200"",
                            ""moarefinamehID"": 1491,
                            ""noeKhesarat"": 0,
                            ""darsadFerashiz"": null,
                            ""tarikhEtebar"": 1643142600000,
                            ""taahodDarmani"": ""بستري عمومي"",
                            ""naamBimehShodeh"": ""غزاله"",
                            ""naamKhanevadegiBimehShodeh"": ""ضييغم فرد"",
                            ""jensiat"": 1,
                            ""tarikhTavaload"": 321481800000,
                            ""codeMelli"": ""0081703661""
                        }";
            }
            private string GenerateUnSuccessResponse()
            {
                return @"{
                          ""success"": false,
                          ""hasError"": true,
                          ""validations"": [
                            {
                                            ""name"": ""با شناسه درخواست ارسالی تراکنش موفقی ثبت شده است"",
                              ""errMsgKey"": ""sodoorMoarefinamehController_validateRefIDTekrari"",
                              ""parameters"": [],
                              ""warning"": false
                            }
                          ],
                          ""request"": {
                                            ""success"": false,
                            ""hasError"": false,
                            ""validations"": null,
                            ""markazPezeshkiID"": 588,
                            ""bimehShodehID"": 70373,
                            ""enferadiGoroohi"": 1,
                            ""khedmatPezeshkiID"": 64,
                            ""tarikhBastari"": 1640809800000,
                            ""tarikhHazineh"": 1640690670007,
                            ""mablaghTaahod"": 100000,
                            ""naamPezeshk"": null,
                            ""sharh"": ""بستری تست"",
                            ""noeTakhasosID"": null,
                            ""ellatEslahID"": null,
                            ""refID"": ""97f0b21f-387c-4590-bfe0-29b941d771d3"",
                            ""username"": ""majazi"",
                            ""karbarWeb"": "" \tلیلا اسدزاده - 2296225144""
                          },
                          ""shomarehMoarefinameh"": null,
                          ""moarefinamehID"": null,
                          ""noeKhesarat"": null,
                          ""darsadFerashiz"": null,
                          ""tarikhEtebar"": null,
                          ""taahodDarmani"": null,
                          ""naamBimehShodeh"": null,
                          ""naamKhanevadegiBimehShodeh"": null,
                          ""jensiat"": null,
                          ""tarikhTavaload"": null,
                          ""codeMelli"": null
                        }";
            }
            #endregion
        }
    }
}
