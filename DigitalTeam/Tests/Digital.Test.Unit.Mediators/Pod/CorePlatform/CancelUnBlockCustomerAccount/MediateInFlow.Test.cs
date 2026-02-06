using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Xunit;
using Digital.Test.Unit.Mediators.Pod.CorePlatform.CancelUnBlockCustomerAccount.Builders;
using Mediator.Dgt.Pod.CorePlatform.CancelUnBlockCustomerAccount.Models;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.CancelUnBlockCustomerAccount
{
    public class MediateInFlow : MediatorInitializer<Mediator.Dgt.Pod.CorePlatform.CancelUnBlockCustomerAccount.Mediator>
    {
        [Theory]
        [MemberData(nameof(Iban.InvalidModel), MemberType = typeof(Iban))]
        public async Task MediateInFlow_GenerateIban_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetApiValues();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<InputRequest>(inputTest.RequestBody);
            Regex regex = new Regex("[i-i r-r I-I R-R]");

            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["sheba"], regex.Replace(actual.Iban, ""));
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessfulModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetApiValues();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await DispatcherMessage.GetTransactionIdVer02(BaseRequestModelBuilder.ValidModel.TransactionId);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["sheba"], BaseRequestModelBuilder.ValidModel.Iban.Replace("IR", ""));
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["blockLetterNumber"], BaseRequestModelBuilder.ValidModel.BlockLetterNumber);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["blockId"], BaseRequestModelBuilder.ValidModel.BlockId);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["letterOrganization"], BaseRequestModelBuilder.ValidModel.Organization.ToSafeString());
            Assert.Equal("text/plain", DispatcherMessage.ContentType);
            Assert.Contains("_token_issuer_", DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains("_token_", DispatcherMessage.RequestHeaders.Keys);
        }
        #region Private methods

        private void SetApiValues()
        {
            DispatcherMessage.ApiOptions["Dgt-Siagh-Token"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["Dgt-PodCorePlatformCancelUnBlockCustomerAccount-TokenIssuer"] = RandomGenerator.StringMaker.Get();
        }

        #endregion
    }
}
