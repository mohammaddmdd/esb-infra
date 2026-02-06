using Mediator.Dgt.Pod.CorePlatform.GetCustomerSignature.Business.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.GetCustomerSignature.Business.Models
{
    public class ResultData
    {
        public List<string> Sign { get; set; }

        public string DepositNumber { get; set; }

        public string Iban { get; set; }

        public string AccountTypeName { get; set; }

        public decimal? WithdrawableAmount { get; set; }

        public decimal? TotalAmount { get; set; }

        public string AccountState { get; set; }

        public string DepositType { get; set; }


    }
}
