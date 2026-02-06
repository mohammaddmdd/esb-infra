using Mediator.Dgt.Pod.CorePlatform.DepositPodSignList.Business.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.DepositPodSignList.Business.Models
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
   

        public static ResultData Create(ResultData response, List<ResponsePodDepositSign> data)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                AccountTypeName = response.AccountTypeName,
                AccountState = response.AccountState,
                Iban = response.Iban,
                DepositNumber = response.DepositNumber,
                DepositType = "POD_ACCOUNT",
                TotalAmount = response.TotalAmount,
                WithdrawableAmount = response.WithdrawableAmount,
                Sign = data.Select(x => x.Sign).ToList()

            };
        }

    }
}
