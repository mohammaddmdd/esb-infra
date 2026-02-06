using Mediator.Dgt.Pod.CorePlatform.DepositPodSignList.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.DepositPodSignList.Models.ResultModels
{
    public class ResultDepositPodSignList
    {

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string NewAccountState { get; set; }

        public long? UserId { get; set; }

        public string Iban { get; set; }

        public string DepositNumber { get; set; }

        public string DepositNumberName { get; set; }

        public decimal? Amount { get; set; }

        public string Date { get; set; }

        public List<ResultPodDepositSign> PodDepositSigns { get; set; }

        public static ResultDepositPodSignList Create(ResponseDepositPodSignList response)
        {
            if (response == null)
                return null;

            return new ResultDepositPodSignList()
            {
                FirstName = response.FirstName,
                LastName = response.LastName,
                NewAccountState = response.NewAccountState,
                UserId = response.UserId,
                Iban = response.Sheba,
                DepositNumber = response.DepositNumber,
                DepositNumberName = response.DepositNumberName,
                Amount = response.Amount,
                Date = response.Date,
                PodDepositSigns = response.PodDepositSignServerList?.Select(ResultPodDepositSign.Create).ToList()
            };
        }


    }
}
