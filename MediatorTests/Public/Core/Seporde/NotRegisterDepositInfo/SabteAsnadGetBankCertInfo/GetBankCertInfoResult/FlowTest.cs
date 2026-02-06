using Xunit;
using Newtonsoft.Json;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Mediator.Ex.Core.GetBankCertInfo.SabteAsnad.Result;
using Mediator.Ex.Core.GetBankCertInfo.SabteAsnad.Result.Models;
using Mediator.Ex.Core.GetBankCertInfo.SabteAsnad.Result.Shared;

namespace MediatorTests.Public.Core.Seporde.NotRegisterDepositInfo.SabteAsnadGetBankCertInfo.GetBankCertInfoResult
{
    public class FlowTest : MediatorInitializer<Mediator.Ex.Core.GetBankCertInfo.SabteAsnad.Result.Mediator>
    {

        [Fact]
        public async Task Mediator_ValidData_SuccessInFlow()
        {
            var sucessResult = GetSuccessResponse();
            DispatcherMessage.SetExtraValue(BankCertInfoConsts.BankCertInfoResult, sucessResult);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);

            Assert.NotNull(result);
            Assert.Empty(result.message);
            Assert.Equal((int)RespCodeType.OK, result.respCode);

        }


        [Fact]
        public async Task Mediator_InValidData_UnsuccessInFlow()
        {
            DispatcherMessage.SetExtraValue(BankCertInfoConsts.BankCertInfoResult, GetUnsuccessResponse());

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);

            Assert.NotNull(result);
            Assert.NotEmpty(result.message);
            Assert.Equal((int)RespCodeType.Exception, result.respCode);
        }

        #region Private methods

        private string GetSuccessResponse()
        {
            return @"{""ResultData"":{""DepositNumber"":""3001004301189"",""CertificationId"":""001510010184"",""AccessNumber"":""546565266565"",""BankID"":""15"",""BankName"":""سپه"",""BranchCode"":""201"",""BranchName"":""آفريقا"",""Amount"":3322222,""PersianDate"":""1400/06/06"",""Company"":""نقره سرام كوير"",""ShebaID"":""IR130150000003001004301189""},""RsCode"":1,""Message"":""عملیات با موفقیت انجام شد."",""IsSuccess"":true}";
        }


        private string GetUnsuccessResponse()
        {
            return @"{""RsCode"":0,""Message"":""گواهی پرداختی با این کد گواهی یافت نشد."",""IsSuccess"":false}";
        }

        #endregion

    }
}
