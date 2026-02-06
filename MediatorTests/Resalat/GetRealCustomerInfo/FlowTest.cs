using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Resalat.GetRealCustomerInfo
{
   public class FlowTest : MediatorInitializer<Mediator.Hamyari.GetRealCustomerInfo.Mediator>
    {
        [Fact]
        public async Task Mediator_ValidData_Success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""SerialNumber"":""2007 / 25693""}");
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{""faName"": ""عسل"",
                                ""faLastName"": ""سعادت"",
                                ""enName"": ""asal"",
                                ""enLastName"": ""saadat"",
                                ""fatherName"": ""امیر"",
                                ""shomarehShenasnameh"": ""4444"",
                                ""birthPlace"": ""تهران"",
                                ""birthDate"": ""1395/05/14"",
                                ""nationalCode"": ""0759488010"",
                                ""sodoorShenasnameh"": ""تهران"",
                                ""serialShenasnameh"": ""1 712345"",
                                ""hozehShenasnameh"": ""تهران"",
                                ""nationality"": ""ايران"",
                                ""religion"": ""Shye"",
                                ""serialNationalCard"": ""222222"",
                                ""occupation"": ""فرهنگي"",
                                ""isWoman"": true,
                                ""isMarried"": false,
                                ""isMoghim"": false,
                                ""education"": ""کارشناسي"",
                                ""mobile"": ""09123526326"",
                                ""email"": ""dfsd@sdgfvg.com"",
                                ""referenceNumber"": 13965,
                                ""customerNumber"": ""295731"",
                                ""sepordeh"": null,
                                ""branchCode"": ""2"",
                                ""noeShenasnameh"": ""AlmosannaGhadim"",
                                ""homeAddressModel"": {
                                    ""province"": {
                                        ""id"": 8,
                                        ""name"": ""تهران""
                                    },
                                    ""city"": {
                                        ""id"": 16,
                                        ""name"": ""شهريار"",
                                        ""provinceId"": 8
                                    },
                                    ""street"": ""آبی"",
                                    ""alley"": ""سی"",
                                    ""number"": ""6"",
                                    ""floor"": ""2"",
                                    ""unit"": ""3"",
                                    ""postalCode"": ""1234569870"",
                                    ""phone1"": ""33333333"",
                                    ""phone2"": null,
                                    ""fax"": ""777""
                                },
                                ""workAddressModel"": {
                                    ""province"": {
                                        ""id"": 8,
                                        ""name"": ""تهران""
                                    },
                                    ""city"": {
                                        ""id"": 16,
                                        ""name"": ""شهريار"",
                                        ""provinceId"": 8
                                    },
                                    ""street"": ""سیب"",
                                    ""alley"": ""2"",
                                    ""number"": ""2222222"",
                                    ""floor"": ""22"",
                                    ""unit"": ""سی"",
                                    ""postalCode"": ""1234567890"",
                                    ""phone1"": ""222222222"",
                                    ""phone2"": null,
                                    ""fax"": null
                                },
                                ""state"": 2,
                                ""createTime"": ""1399/04/31 - 16:37:13"",
                                ""stateTime"": ""1399/04/31 - 16:44:59"",
                                ""comment"": ""تست تایید"",
                                ""agentBranchCode"": ""2"",
                                ""serialNumber"": ""2007/25693"",
                                ""creatorPanelType"": ""EsbPanel"",
                                ""approverSupervisor"": {
                                    ""status"": 0,
                                    ""name"": ""امانی"",
                                    ""code"": ""022""
                                },
                                ""project"": null,
                                ""banker"": {
                                    ""status"": 0,
                                    ""name"": ""نعمت اله کلانتري"",
                                    ""code"": ""300""
                                },
                                ""creatorKanon"": {
                                    ""status"": 1,
                                    ""name"": ""همیار1"",
                                    ""code"": ""55""
                                },
                                ""creatorHamyar"": {
                                    ""status"": 1,
                                    ""name"": ""عماد"",
                                    ""code"": ""55""
                                },
                                ""referenceKanon"": {
                                    ""status"": 1,
                                    ""name"": ""همیار1"",
                                    ""code"": ""55""
                                },
                                ""referenceHamyar"": {
                                    ""status"": 1,
                                    ""name"": ""عماد"",
                                    ""code"": ""55""
                                },
                                ""requestVersion"": 309670
                            }";
            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK; 
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' ')); 
        }

        [Fact]
        public async Task Mediator_InvalidData_Error()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""SerialNumber"":""2007 / 25693""}");
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{""ErrorCode"":0,""Message"":""درخواست مورد نظر وجود ندارد، یا شما به آن دسترسی ندارید""}";
            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.InternalServerError;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

    }
}
