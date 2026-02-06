using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Test.Unit.Mediators.Cbi.Wallet.PersonalWalletCreateForBankCustomerResult.Models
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
