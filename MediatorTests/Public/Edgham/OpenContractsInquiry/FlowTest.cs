using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace Test.UnitTest.Mediators.Edgham.OpenContractsInquiry
{
    public class FlowTest : MediatorInitializer<Mediator.In.Edgham.OpenContractsInquiry.Mediator>
    {
        public static IEnumerable<object[]> invalidData = new List<object[]>()
        {
            new object[] {@"{""NationalCode"":"""",""customerType"":""REAL"",""BankName"":""KOWSAR""}"},
            new object[] {@"{""NationalCode"":""008243021"",""customerType"":"""",""BankName"":""KOWSAR""}"},
            new object[] {@"{""NationalCode"":""008243021"",""customerType"":""REAL"",""BankName"":""""}"},
            new object[] {@"{""NationalCode"":""008243021"",""customerType"":""REAL"",""BankName"":""TEST""}"},
        };
        [Theory]
        [MemberData(nameof(invalidData))]
        public async Task Mediator_InvalidData_ThrowException(string input)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });

        }
        [Fact]
        public async Task Mediator_ValidDataWhenServiceError_IsNotSuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                         ""NationalCode"":""008243021"",""customerType"":""REAL"",""BankName"":""KOWSAR""
                                                                      }");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"{
                                                        ""uid"":""3b2597d0-c9c9-3290-9fea-2e4d66b2168b"",
                                                        ""description"":"""",
                                                        ""statusCode"":""SERVICE_ERROR"",
                                                        ""bankExclusiveStatusCode"":null,
                                                        ""bankExclusiveStatusName"":null,
                                                        ""time"":""2021-07-07T13:55:10.305+0000"",
                                                        ""data"": null
                                                    }";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1197", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_ValidData_IsSuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                         ""NationalCode"":""008243021"",""customerType"":""REAL"",""BankName"":""KOWSAR""
                                                                      }");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"{
                                                    ""uid"":""3b2597d0-c9c9-3290-9fea-2e4d66b2168a"",""description"":""عملیات با موفقیت انجام شد"",""statusCode"":""SUCCESSFUL"",""bankExclusiveStatusCode"":null,""bankExclusiveStatusName"":null,""time"":""2021-07-07"",""data"":[{""fullName"":""null"",""contractNumber"":""null"",""facilitiesProductType"":""null"",""originalValueOfLoan"":2.5,""rate"":2.5,""interest"":2.5,""branchName"":""null"",""branchCode"":""null"",""receiveDate"":""2021-07-07"",""finishDate"":""2021-07-07"",""installmentAmount"":2.5,""installmentsCount"":2,""installmentsGap"":2,""firstInstallmentDate"":""2021-07-07"",""accountNumber"":""null"",""debtBalance"":2.5}] }";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
