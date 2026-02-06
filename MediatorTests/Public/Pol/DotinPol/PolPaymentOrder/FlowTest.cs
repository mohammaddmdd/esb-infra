using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Pol.DotinPol.PolPaymentOrder
{
    public class FlowTest : MediatorInitializer<Mediator.Pol.PolPaymentOrder.Mediator>
    {
        public static IEnumerable<object[]> TestData;

        static FlowTest()
        {
            TestData = new List<object[]>
            {
                //Description
                new object[]{GenerateDataModel("C5163-E73d1de625f53472a83cb6e02bf9b1ca4-20210523171047023-3481", "Identifier","1","123123","2000", "IR160190000001853497200009","1", "Description", "19", "false", "FullName", "123", "1400/02/31-20:50:20") },

                //TerminalType
                new object[]{GenerateDataModel("C5163-E73d1de625f53472a83cb6e02bf9b1ca4-20210523171047023-3481", "Identifier","1","123123","2000", "IR160190000001853497200009","", "Description", "19", "false", "FullName", "123", "1400/02/31-20:50:20") },
                new object[]{GenerateDataModel("C5163-E73d1de625f53472a83cb6e02bf9b1ca4-20210523171047023-3481", "Identifier","1","123123","2000", "IR160190000001853497200009","6", "Description", "19", "false", "FullName", "123", "1400/02/31-20:50:20") },

                //DestIBAN
                new object[]{GenerateDataModel("C5163-E73d1de625f53472a83cb6e02bf9b1ca4-20210523171047023-3481", "Identifier","1","123123","2000", "","1", "Description", "19", "false", "FullName", "123", "1400/02/31-20:50:20") },

                //Amount
                new object[]{GenerateDataModel("C5163-E73d1de625f53472a83cb6e02bf9b1ca4-20210523171047023-3481", "Identifier","1","123123","", "IR160190000001853497200009","1", "Description", "19", "false", "FullName", "123", "1400/02/31-20:50:20") },
                new object[]{GenerateDataModel("C5163-E73d1de625f53472a83cb6e02bf9b1ca4-20210523171047023-3481", "Identifier","1","123123","0", "IR160190000001853497200009","1", "Description", "19", "false", "FullName", "123", "1400/02/31-20:50:20") },
                new object[]{GenerateDataModel("C5163-E73d1de625f53472a83cb6e02bf9b1ca4-20210523171047023-3481", "Identifier","1","123123","-1", "IR160190000001853497200009","1", "Description", "19", "false", "FullName", "123", "1400/02/31-20:50:20") },

                //CustomerNumber
                new object[]{GenerateDataModel("C5163-E73d1de625f53472a83cb6e02bf9b1ca4-20210523171047023-3481", "Identifier","1","","2000", "IR160190000001853497200009","1", "Description", "19", "false", "FullName", "123", "1400/02/31-20:50:20") },

                //IdentifierType
                new object[]{GenerateDataModel("C5163-E73d1de625f53472a83cb6e02bf9b1ca4-20210523171047023-3481", "Identifier","","123123","2000", "IR160190000001853497200009","1", "Description", "19", "false", "FullName", "123", "1400/02/31-20:50:20") },
                new object[]{GenerateDataModel("C5163-E73d1de625f53472a83cb6e02bf9b1ca4-20210523171047023-3481", "Identifier","4","123123","2000", "IR160190000001853497200009","1", "Description", "19", "false", "FullName", "123", "1400/02/31-20:50:20") },

                //Identifier
                new object[]{GenerateDataModel("C5163-E73d1de625f53472a83cb6e02bf9b1ca4-20210523171047023-3481", "","1","123123","2000", "IR160190000001853497200009","1", "Description", "19", "false", "FullName", "123", "1400/02/31-20:50:20") },

                //TransactionId
                new object[]{GenerateDataModel("", "Identifier","1","123123","2000", "IR160190000001853497200009","1", "Description", "19", "false", "FullName", "123", "1400/02/31-20:50:20") },

                //PurposeCode
                new object[]{GenerateDataModel("C5163-E73d1de625f53472a83cb6e02bf9b1ca4-20210523171047023-3481", "Identifier","1","123123","2000", "IR160190000001853497200009","1", "Description", "", "false", "FullName", "123", "1400/02/31-20:50:20") },

                 //WithOutInquiry
                new object[]{GenerateDataModel("C5163-E73d1de625f53472a83cb6e02bf9b1ca4-20210523171047023-3481", "Identifier","1","123123","2000", "IR160190000001853497200009","1", "Description", "19", "", "FullName", "123", "1400/02/31-20:50:20") },
                new object[]{GenerateDataModel("C5163-E73d1de625f53472a83cb6e02bf9b1ca4-20210523171047023-3481", "Identifier","1","123123","2000", "IR160190000001853497200009","1", "Description", "19", "Invalid", "FullName", "123", "1400/02/31-20:50:20") },

                 //EffectiveDate
                new object[]{GenerateDataModel("C5163-E73d1de625f53472a83cb6e02bf9b1ca4-20210523171047023-3481", "Identifier","1","123123","2000", "IR160190000001853497200009","1", "Description", "19", "false", "FullName", "123", "1400-02-31-20:50:20") },
                new object[]{GenerateDataModel("C5163-E73d1de625f53472a83cb6e02bf9b1ca4-20210523171047023-3481", "Identifier","1","123123","2000", "IR160190000001853497200009","1", "Description", "19", "false", "FullName", "123", "1400/15/31-20:50:20") },

            };
        }

        private static string GenerateDataModel(params string[] parameters)
        {
            return $@"{{
                        ""TransactionId"":""{parameters[0]}"",
                        ""Identifier"":""{parameters[1]}"",
                        ""IdentifierType"":{parameters[2]},
                        ""CustomerNumber"":""{parameters[3]}"",
                        ""Amount"":{parameters[4]},
                        ""DestIBAN"":""{parameters[5]}"",
                        ""TerminalType"":{parameters[6]},
                        ""Description"":""{parameters[7]}"",
                        ""PurposeCode"":{parameters[8]},
                        ""WithOutInquiry"":{parameters[9]},
                        ""CreditorFullName"":""{parameters[10]}"",
                        ""PaymentId"":""{parameters[11]}"",
                        ""EffectiveDate"":""{parameters[12]}""
                      }}";
        }


        [Theory]
        [MemberData(nameof(TestData))]
        public async Task Mediator_InvalidData(string data)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(data);

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_Success()
        {
            var testData = GenerateDataModel(new string[] { "C5163-E73d1de625f53472a83cb6e02bf9b1ca4-20210523171047023-3481", "Identifier", "1", "123123", "2000", "IR160190000001853497200009", "1", "Description", "19", "false", "FullName", "123", "1400/02/31-20:50:20" });
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(testData);
            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.pol.valueobjects.service.response.transaction.PolPaymentOrderResponseVO>
                                                      <rsCode>Success</rsCode>
                                                      <inputData>General</inputData>
                                                      <message>عمليات با موفقيت انجام شد</message>                                                       
                                                      <referenceNumber>123</referenceNumber>
                                                    </com.fanap.pol.valueobjects.service.response.transaction.PolPaymentOrderResponseVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"RsCode:1", response);
            Assert.Contains(@"IsSuccess:true", response);
        }

        [Fact]
        public async Task Mediator_FailedService()
        {
            var testData = GenerateDataModel(new string[] { "C5163-E73d1de625f53472a83cb6e02bf9b1ca4-20210523171047023-3481", "Identifier", "1", "123123", "2000", "IR160190000001853497200009", "1", "Description", "19", "false", "FullName", "123", "1400/02/31-20:50:20" });
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(testData);
            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.pol.valueobjects.service.response.transaction.PolPaymentOrderResponseVO>
                                                      <rsCode>InvalidInputData</rsCode>
                                                      <inputData>Amount</inputData>
                                                      <message>خطا</message>                                                                                                            
                                                    </com.fanap.pol.valueobjects.service.response.transaction.PolPaymentOrderResponseVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"RsCode:1685", response);
            Assert.Contains(@"IsSuccess:false", response);
        }
    }
}
