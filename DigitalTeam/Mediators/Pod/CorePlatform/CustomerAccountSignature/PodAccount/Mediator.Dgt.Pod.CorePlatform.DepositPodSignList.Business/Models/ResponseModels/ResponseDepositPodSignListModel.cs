namespace Mediator.Dgt.Pod.CorePlatform.DepositPodSignList.Business.Models.ResponseModels
{
    public class ResponseDepositPodSignList
    {

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public long? UserId { get; set; }

        public string Iban { get; set; }

        public string DepositNumber { get; set; }

        public string DepositNumberName { get; set; }

        public string Date { get; set; }

        public List<ResponsePodDepositSign> PodDepositSigns { get; set; }
    }
}
