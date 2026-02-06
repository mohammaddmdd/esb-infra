using Mediator.In.Insurance.EstelamBadaneh.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Insurance.EstelamBadaneh
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Insurance.EstelamBadaneh.Mediator>
        {
            [Theory]
            [MemberData(nameof(DataGenerator.ExceptionInFlowData), MemberType = typeof(DataGenerator))]
            public async Task Mediator_InvalidData_ESBThrowException(object inputReq)
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
                DispatcherMessage.SetExtraValue("Cookie","test");
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputReq.ToJson());
                await Assert.ThrowsAsync<MediatorException>(async () =>
                {
                    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                });
            }
             
        }

        public class OutflowTest : MediatorInitializer<Mediator.In.Insurance.EstelamBadaneh.Mediator>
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
    ""haghBimehList"": [
        {
                    ""success"": true,
            ""hasError"": false,
            ""validations"": [],
            ""parameter"": {
                ""success"": true,
                ""hasError"": false,
                ""validations"": [],
                ""noeSystem"": 1,
                ""tarikhShoroo"": 1641760261000,
                ""tarikhPayan"": 1673296261000,
                ""noeBimehID"": 44,
                ""movafeghatNamehID"": null,
                ""tarhSodoorIDList"": [
                    10644586
                ],
                ""tipID"": 158,
                ""moredEstefadehID"": 24,
                ""otaghBarID"": null,
                ""noePelakID"": 1,
                ""saleSakht"": 1400,
                ""taghvimSaleSakht"": 0,
                ""sefrKiloometr"": 25,
                ""tarikhKharidKhodro"": 1641760261000,
                ""tarikhTahvilKhodro"": 1641760261000,
                ""arzeshVasileh"": 3.0E9,
                ""arzeshYadak"": 0.0,
                ""feranshizID"": 1,
                ""takhfifAdamKhesID"": 49935,
                ""poosheshAsliID"": 1,
                ""vasilehEzafiList"": [
                    {
                            ""success"": true,
                        ""hasError"": false,
                        ""validations"": [],
                        ""vasilehID"": 16,
                        ""arzesh"": 1.0E7,
                        ""isFabric"": null
                    },
                    {
                            ""success"": true,
                        ""hasError"": false,
                        ""validations"": [],
                        ""vasilehID"": 6,
                        ""arzesh"": 1.0E7,
                        ""isFabric"": 1
                    }
                ],
                ""poosheshTakmiliList"": [
                    {
                            ""success"": true,
                        ""hasError"": false,
                        ""validations"": [],
                        ""poosheshID"": 32,
                        ""mashmoolTakhfif"": null,
                        ""takhfifAdamKhesID"": 49935
                    },
                    {
                            ""success"": true,
                        ""hasError"": false,
                        ""validations"": [],
                        ""poosheshID"": 47898,
                        ""mashmoolTakhfif"": null,
                        ""takhfifAdamKhesID"": 49935
                    },
                    {
                            ""success"": true,
                        ""hasError"": false,
                        ""validations"": [],
                        ""poosheshID"": 36,
                        ""mashmoolTakhfif"": null,
                        ""takhfifAdamKhesID"": 49935
                    }
                ],
                ""template"": false
            },
            ""haghbimehKhales"": 5.8656528E7,
            ""maaliat"": 3519392.0,
            ""avarez"": 1759696.0,
            ""haghbimeh"": 6.3936E7,
            ""vahedPooli"": ""ريال"",
            ""haghBimehDetailList"": [],
            ""tarhSodoorIDList"": [
                10644634
            ]
        }
    ]
}";
            }
            private string GenerateUnSuccessResponse()
            {
                return @"{
                            ""success"": false,
                            ""hasError"": true,
                            ""validations"": [
                                {
                                    ""name"": ""وارد کردن نوع بیمه نامه الزامی است"",
                                    ""errMsgKey"": ""estelamHaghBimehParameterDTO_noeBimehID_req"",
                                    ""parameters"": [],
                                    ""warning"": false
                                }
                            ],
                            ""haghBimehList"": []
                        }";
            }
            #endregion
        }
    }
}
