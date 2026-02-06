using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Cbi.Wallet.PersonalWalletChargePrepareResult.Models
{
    public class ResponseTest
    {
        public SubModels.ResultDataTest ResultData { get; set; }
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
    }
}
