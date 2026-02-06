using Test.Unit.Mediators.Cbi.Wallet.AccountBalanceCalculate.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Wallet.AccountBalanceCalculate.Models
{
    public class InputRequestTest
    {
        public string HostKey { get; set; }
        public string NationalCode { get; set; }
    }
    public class CoreInputRequestTest
    {
        public ResultDataTest ResultData { get; set; }
        public bool IsSuccess { get; set; }
    }
}
