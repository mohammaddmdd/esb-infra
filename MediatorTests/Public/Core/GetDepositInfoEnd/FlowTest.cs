using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;
using Mediator.In.Cor.GetDepositInfo.End.Models;

namespace MediatorTests.Public.Core.GetDepositInfoEnd
{
    public class FlowTest
    {
        public class inflowTest : MediatorInitializer<Mediator.In.Cor.GetDepositInfo.End.Mediator>
        {
            [Fact]
            public async Task Mediator_WhenDataIsValidForPod_RerurnSuccess()
            {
                DispatcherMessage.SetExtraValue("IsPod", true);
                DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.EX.POD.INQUIRYPODACCOUNT", GeneratePodSuccessResponse());

                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);

                Assert.NotNull(result);
                Assert.True(result.IsSuccess);
                Assert.Equal(1, result.RsCode);
            }
            [Fact]
            public async Task Mediator_WhenDataIsInValidForPod_RerurnUnSuccess()
            {
                DispatcherMessage.SetExtraValue("IsPod", true);
                DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.EX.POD.INQUIRYPODACCOUNT", GeneratePodUnSuccessResponse());

                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);

                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(2111, result.RsCode);
            }
            [Fact]
            public async Task Mediator_WhenDataIsInValidForCore_RerurnSuccess()
            {
                DispatcherMessage.SetExtraValue("AccountInfoResponse", GenerateCoreSuccessResponse());

                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);

                Assert.NotNull(result);
                Assert.True(result.IsSuccess);
                Assert.Equal(1, result.RsCode);
            }
            [Fact]
            public async Task Mediator_WhenDataIsInValidForCore_RerurnUnSuccess()
            {
                DispatcherMessage.SetExtraValue("AccountInfoResponse", GenerateCoreUnSuccessResponse());

                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);

                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(1079, result.RsCode);
            }
            #region
            private string GeneratePodSuccessResponse()
            {
                return @"{""RsCode"":1,""IsSuccess"":true,""Message"":""عمليات با موفقيت انجام شد"",""ErrorList"":null,""ResultData"":{""ReferenceNumber"":""3013739599"",""Count"":0,""Ott"":""2b1fd33385081aa3"",""PodAccount"":{""FirstName"":""محمودرضا"",""LastName"":""فرهادی"",""UserId"":""2037953"",""Sheba"":""IR900570077700000002085001"",""DepositNumber"":""2037953.1846789"",""CardNumber"":"""",""CellphoneNumber"":""09121962924"",""NationalCode"":""4591316815""}}}";
            }
            private string GeneratePodUnSuccessResponse()
            {
                return @"{""RsCode"":2111,""IsSuccess"":false,""Message"":""شماره شبا معتبر نمیباشد."",""ErrorList"":null,""ResultData"":{""ReferenceNumber"":""3013921593"",""Count"":0,""Ott"":""75f4f5a78170d01"",""PodAccount"":null}}";
            }
            private string GenerateCoreSuccessResponse()
            {
                return @"{""IsSuccess"":true,""Message"":""عملیات با موفقیت انجام شد."",""RsCode"":1,""ResultData"":{""CurrencyName"":""ريال"",""CurrencyISOCode"":""364"",""CurrencySwiftCode"":""IRR"",""DepositName"":""سپرده حقيقي سرمايه گذاري كوتاه مدت-1051 ريالی حميده اردستاني"",""DepositNumber"":""1.1051.13542.7"",""DepositTypeNum"":""1051"",""DepositTypeTitle"":""سرمايه گذاري كوتاه مدت-تست شيما-1051"",""DepositTypeKind"":""4"",""IsSpecial"":false,""WithdrawRight"":true,""DepositRight"":true,""CanOverWithdraw"":false,""HasSupporter"":false,""CanOpenDeposit"":true,""IsExternal"":false,""ParentNumber"":"""",""CustomerName"":""حميده اردستاني"",""CustomerNumber"":""13542"",""Portion"":""100"",""CustomerType"":""صاحب سپرده و امضاء"",""TypeCode"":""depositOwnerAndSignerRelationType"",""SignType"":""ثابت"",""DepositOpeningDate"":""1399/02/13"",""DepositIsReal"":""true"",""DepositSerialNumber"":""7"",""DepositBranchCode"":""1"",""Iban"":""IR580570000110500013542207"",""MainCustomerNumber"":""13542"",""FullHolderCustomerNumber"":""13542""}}";
            }
            private string GenerateCoreUnSuccessResponse()
            {
                return @"{""IsSuccess"":false,""Message"":""سپرده یافت نشد"",""RsCode"":1079}";
            }
            #endregion
        }
    }
}
