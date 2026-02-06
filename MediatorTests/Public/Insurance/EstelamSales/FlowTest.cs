using Mediator.In.Insurance.EstelamSales.Models;
using Newtonsoft.Json;
using System.Net;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Insurance.EstelamSales
{
    public class FlowTest
    {
        public class OutflowTest : MediatorInitializer<Mediator.In.Insurance.EstelamSales.Mediator>
        {
            public OutflowTest()
            {
                DispatcherMessage.ApiOptions.Add("InsuranceSessionIdExpireDate", "90");
                
            }
            [Fact]
            public async Task Mediator_WhenDataIsValid_RerurnSuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateSuccessResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);

                Assert.NotNull(result);
                Assert.True(result.IsSuccess);
                Assert.Equal(1, result.RsCode);
            }
          
            [Fact]
            public async Task Mediator_WhenSuccessIsFalseInResponse_ReturnUnsuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessResponse();
                DispatcherMessage.StatusCode = HttpStatusCode.OK;

                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(1651, result.RsCode);
            }
            [Fact]
            public async Task Mediator_WhenHttpStatusCodeIsBadRequest_ReturnUnsuccess()
            {
                DispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);

                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(804, result.RsCode);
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
                                        ""tarikhShoroo"": 1638770400000,
                                        ""tarikhPayan"": 1670306400000,
                                        ""noeBimehID"": 43,
                                        ""movafeghatNamehID"": null,
                                        ""tarhSodoorIDList"": [
                                            10644621
                                        ],
                                        ""tipID"": 1219,
                                        ""moredEstefadehID"": 31,
                                        ""otaghBarID"": 46,
                                        ""noePelakID"": 2,
                                        ""saleSakht"": 1383,
                                        ""taghvimSaleSakht"": 0,
                                        ""sefrKiloometr"": 1,
                                        ""tarikhKharidKhodro"": null,
                                        ""tarikhTahvilKhodro"": null,
                                        ""taahodJaani"": 6.4E9,
                                        ""taahodMaali"": 1.6E8,
                                        ""taahodSarneshin"": 4.8E9,
                                        ""tarikhSarresidGhabli"": 1638770400000,
                                        ""mashmoolTakhfif"": 0,
                                        ""vaziatKhesaratSalesBGID"": 1,
                                        ""vaziatKhesaratHavadesBGID"": 107,
                                        ""darsadTakhfifSalesBG"": 5.0,
                                        ""darsadTakhfifHavadesBG"": 5.0,
                                        ""tedaadSaalSalesBG"": 1,
                                        ""tedaadSaalHavadesBG"": 1,
                                        ""darsadTakhfifSales"": 10.0,
                                        ""tedaadSaalSales"": 2,
                                        ""darsadTakhfifHavades"": 10.0,
                                        ""tedaadSaalHavades"": 2,
                                        ""template"": false
                                    },
                                    ""haghbimehKhales"": 2.829632E7,
                                    ""maaliat"": 1414816.0,
                                    ""avarez"": 1131853.0,
                                    ""haghbimeh"": 3.0843E7,
                                    ""vahedPooli"": ""ريال"",
                                    ""haghBimehDetailList"": [
                                        {
                                            ""success"": true,
                                            ""hasError"": false,
                                            ""validations"": [],
                                            ""haghBimeh"": 0.0,
                                            ""haghBimehGheyrNesbi"": 0.0,
                                            ""haghBimehNesbi"": 0.0,
                                            ""haghBimehEzafiBargashti"": 0.0,
                                            ""naam"": ""سهم صندوق موضوع بند ب ماده 24"",
                                            ""code"": ""jarimeh_dirkard"",
                                            ""baModdat"": 1,
                                            ""olaviat"": 15
                                        },
                                        {
                                            ""success"": true,
                                            ""hasError"": false,
                                            ""validations"": [],
                                            ""haghBimeh"": 3.0231112E7,
                                            ""haghBimehGheyrNesbi"": 3.0231112E7,
                                            ""haghBimehNesbi"": 0.0,
                                            ""haghBimehEzafiBargashti"": 0.0,
                                            ""naam"": ""حق بيمه پايه ثالث"",
                                            ""code"": ""haghe_bimeh_payeh"",
                                            ""baModdat"": 0,
                                            ""olaviat"": 1
                                        },
                                        {
                                            ""success"": true,
                                            ""hasError"": false,
                                            ""validations"": [],
                                            ""haghBimeh"": 1209244.0,
                                            ""haghBimehGheyrNesbi"": 1209244.0,
                                            ""haghBimehNesbi"": 0.0,
                                            ""haghBimehEzafiBargashti"": 0.0,
                                            ""naam"": ""سال ساخت ثالث"",
                                            ""code"": ""haghe_bimeh_saal_sakht"",
                                            ""baModdat"": 0,
                                            ""olaviat"": 2
                                        },
                                        {
                                            ""success"": true,
                                            ""hasError"": false,
                                            ""validations"": [],
                                            ""haghBimeh"": -3144036.0,
                                            ""haghBimehGheyrNesbi"": -3144036.0,
                                            ""haghBimehNesbi"": 0.0,
                                            ""haghBimehEzafiBargashti"": 0.0,
                                            ""naam"": ""تخفيف عدم خسارت پايه"",
                                            ""code"": ""takhfif_adam_khesarat"",
                                            ""baModdat"": 0,
                                            ""olaviat"": 7
                                        }
                                    ],
                                    ""tarhSodoorIDList"": []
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
                                   ""name"": ""وسیله نقلیه : وارد کردن اتاق بار     الزامی است. "",
                                   ""errMsgKey"": ""validation_msg_is_requiered"",
                                   ""parameters"": [
                                       ""vasilehNaghliyeh_otaghBar""
                                   ],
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
